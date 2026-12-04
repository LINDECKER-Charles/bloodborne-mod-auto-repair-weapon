"""A version only goes to Nexus Mods once, with the archive of its release, a file is only created once, and the API key
never leaves the API for the storage."""

import contextlib
import dataclasses
import io
import tempfile
import unittest
import urllib.error
from email.message import Message
from pathlib import Path
from unittest import mock

from release.nexus.__main__ import main
from release.nexus.api import NexusApi, completion_document
from release.nexus.changelog import parse_changelog
from release.nexus.creator import create
from release.nexus.declaration import NexusDeclaration, read_declaration, read_declarations
from release.nexus.publisher import NexusPlan, publish
from release.nexus.transport import NexusApiError, Session, Storage

UPLOAD = "0b8f2c4e-1d2a-4c3b-9e8f-7a6b5c4d3e2f"
STORAGE = "https://storage.example.test/part"
SECRET = "nexus-key-123"
PAGE = "https://www.nexusmods.com/bloodborne/mods/1"
DECLARATION = NexusDeclaration(PAGE, "11", "22", "main",
                               "Repair Tool {version} (game 1.09)", "bb-repair-tool-{version}-ready-1.09.zip",
                               "Mod already built for Bloodborne PS4 patch 1.09.")
BOTH = dataclasses.replace(DECLARATION, file_id=None, category="optional",
                           display_name="Repair Tool {version} - both weapons (game 1.09)",
                           archive_name="bb-repair-tool-{version}-ready-both-1.09.zip")
CHANGES = parse_changelog("## [1.2.0]\n\n- runes\n- items\n\n## [1.1.0]\n\n- panel\n\n## [1.0.0]\n\n- first\n")


def published(version, position, **fields):
    return {"version": version, "position": position, "size_in_bytes": 1, "security_scan_status": "cleared",
            "supports_mod_managers": False, **fields}


class FakeApi:
    def __init__(self, versions, changelogs=(), states=("created", "available"), part_size=4):
        self.listed, self.changelog_entries = list(versions), list(changelogs)
        self.states, self.part_size = list(states), part_size
        self.calls, self.parts, self.scan = [], [], "quarantined"

    def versions(self, file_id):
        self.calls.append(f"versions {file_id}")
        return list(self.listed)

    def changelogs(self, mod_id):
        self.calls.append(f"changelogs {mod_id}")
        return self.changelog_entries

    def start_upload(self, filename, size):
        self.calls.append(f"start {filename}")
        count = -(-size // self.part_size)
        self.size = size
        return {"id": UPLOAD, "state": "created", "part_size_bytes": self.part_size,
                "part_presigned_urls": [f"{STORAGE}/{n}" for n in range(count)],
                "complete_presigned_url": f"{STORAGE}/complete"}

    def put_part(self, url, data):
        self.parts.append(data)
        return f"etag-{len(self.parts)}"

    def complete_upload(self, url, etags):
        self.calls.append(f"complete {len(etags)}")

    def finalise(self, upload):
        self.calls.append(f"finalise {upload}")

    def upload_state(self, upload):
        return self.states.pop(0) if self.states else "created"

    def create_version(self, file_id, request):
        self.calls.append(f"create {file_id}")
        self.request = request
        self.listed.append(published(request["version"], "3", size_in_bytes=self.size,
                                     security_scan_status=self.scan))
        return {"file": {}, "version": {"id": "9", "position": "3"}}

    def add_changelog(self, mod_id, version, changelog):
        self.calls.append(f"changelog {mod_id} {version}")
        self.changelog = changelog


class PublishTests(unittest.TestCase):
    def setUp(self):
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.archive = Path(temporary.name) / "bb-repair-tool-1.2.0-ready-1.09.zip"
        self.archive.write_bytes(b"0123456789")
        self.reports, self.waits = [], []

    def publish(self, api):
        publish(api, NexusPlan(DECLARATION, "1.2.0", self.archive, CHANGES), self.reports.append, self.waits.append)

    def test_sends_the_archive_in_parts_then_adds_the_version_and_its_changelog(self):
        api = FakeApi([published("1.0.0", "1"), published("1.1.0", "2", supports_mod_managers=True)])
        self.publish(api)
        self.assertEqual(api.calls, [
            "versions 22", f"start {self.archive.name}", "complete 3", f"finalise {UPLOAD}", "create 22",
            "versions 22", "changelogs 11", "changelog 11 1.2.0"])
        self.assertEqual(api.parts, [b"0123", b"4567", b"89"])
        self.assertEqual(self.waits, [5])
        self.assertEqual(api.request, {
            "upload_id": UPLOAD, "name": "Repair Tool 1.2.0 (game 1.09)",
            "description": "Mod already built for Bloodborne PS4 patch 1.09.", "version": "1.2.0",
            "file_category": "main",
            "archive_existing_file": True, "update_mod_version": True, "allow_mod_manager_download": True})
        self.assertEqual(api.changelog, "runes\nitems")
        self.assertTrue(self.reports[-1].startswith("::warning::"))

    def test_an_optional_file_keeps_its_category_and_leaves_the_version_of_the_mod(self):
        api = FakeApi([published("1.1.0", "2")], changelogs=[{"version": "1.2.0", "entries": ["runes"]}])
        publish(api, NexusPlan(dataclasses.replace(BOTH, file_id="33"), "1.2.0", self.archive, CHANGES),
                self.reports.append, self.waits.append)
        self.assertEqual((api.request["file_category"], api.request["update_mod_version"]), ("optional", False))
        self.assertEqual(api.calls[-1], "changelogs 11")
        self.assertIn("déjà", self.reports[-2])

    def test_a_version_already_on_the_file_is_never_sent_again(self):
        api = FakeApi([published("1.1.0", "2"), published("1.2.0", "3")],
                      changelogs=[{"version": "1.2.0", "entries": ["runes"]}])
        self.publish(api)
        self.assertEqual(api.calls, ["versions 22", "changelogs 11"])
        self.assertIn("déjà", self.reports[0])

    def test_a_rerun_adds_the_missing_changelog_since_the_previous_version(self):
        api = FakeApi([published("1.0.0", "1"), published("1.2.0", "2")])
        self.publish(api)
        self.assertEqual(api.changelog, "runes\nitems\npanel")

    def test_refuses_a_created_version_that_does_not_carry_the_archive(self):
        api = FakeApi([])
        api.create_version = lambda file_id, request: api.listed.append(published(request["version"], "1"))
        with self.assertRaises(ValueError):
            self.publish(api)

    def test_gives_up_when_the_upload_never_becomes_available(self):
        api = FakeApi([], states=())
        with self.assertRaises(ValueError):
            self.publish(api)
        self.assertNotIn("create 22", api.calls)

    def test_refuses_a_session_whose_parts_do_not_cover_the_archive(self):
        api = FakeApi([])
        start = api.start_upload
        api.start_upload = lambda name, size: {**start(name, size), "part_presigned_urls": []}
        with self.assertRaises(ValueError):
            self.publish(api)


class FakeResponse:
    def __init__(self, body=b"{}", headers=None):
        self.body, self.headers = body, Message()
        for key, value in (headers or {}).items():
            self.headers[key] = value

    def __enter__(self):
        return self

    def __exit__(self, *_):
        return False

    def read(self):
        return self.body


class FakeOpener:
    def __init__(self, *responses):
        self.responses, self.requests = list(responses), []

    def open(self, request, timeout):
        self.requests.append(request)
        response = self.responses.pop(0)
        if isinstance(response, Exception):
            raise response
        return response


class TransportTests(unittest.TestCase):
    def test_the_api_key_goes_to_the_api_only(self):
        api_opener = FakeOpener(FakeResponse(b'{"data": {"versions": []}}'))
        storage_opener = FakeOpener(FakeResponse(headers={"ETag": '"abc"'}),
                                    FakeResponse(b"<CompleteMultipartUploadResult/>"))
        api = NexusApi(Session(SECRET, api_opener), Storage(storage_opener))
        self.assertEqual(api.versions("22"), [])
        self.assertEqual(api.put_part(f"{STORAGE}/1", b"data"), "abc")
        api.complete_upload(f"{STORAGE}/complete", ["abc"])
        request = api_opener.requests[0]
        self.assertEqual(request.full_url, "https://api.nexusmods.com/v3/mod-files/22/versions")
        self.assertEqual(request.get_header("Apikey"), SECRET)
        for sent in storage_opener.requests:
            self.assertNotIn(SECRET, str(sent.header_items()))
        self.assertNotIn(SECRET, repr(api._session))

    def test_lists_the_files_of_the_mod_and_creates_one(self):
        opener = FakeOpener(FakeResponse(b'{"data": {"mod_files": [{"id": "22", "name": "Main"}]}}'),
                            FakeResponse(b'{"data": {"id": "41", "game_scoped_id": "42"}}'),
                            FakeResponse(b'{"data": {"files": []}}'))
        api = NexusApi(Session(SECRET, opener), Storage(FakeOpener()))
        self.assertEqual(api.mod_files("11"), [{"id": "22", "name": "Main"}])
        self.assertEqual(api.create_file({"name": "x"}), {"id": "41", "game_scoped_id": "42"})
        with self.assertRaises(ValueError):
            api.mod_files("11")
        with self.assertRaises(ValueError):
            api.mod_files("../11")
        self.assertEqual([(r.get_method(), r.full_url) for r in opener.requests[:2]], [
            ("GET", "https://api.nexusmods.com/v3/mods/11/files"), ("POST", "https://api.nexusmods.com/v3/mod-files")])

    def test_refuses_a_storage_address_that_is_not_https_and_a_failed_assembly(self):
        storage = Storage(FakeOpener(FakeResponse(b"<Error><Code>InvalidPart</Code></Error>")))
        with self.assertRaises(ValueError):
            storage.put_part("http://storage.example.test/part", b"data")
        with self.assertRaises(ValueError):
            storage.complete(f"{STORAGE}/complete", completion_document(["a"]))

    def test_a_refusal_carries_its_problem_detail(self):
        body = io.BytesIO(b'{"title": "Unprocessable", "detail": "invalid",'
                          b' "errors": [{"pointer": "/version", "detail": "taken"}]}')
        refusal = urllib.error.HTTPError("https://api", 422, "Unprocessable", Message(), body)
        session = Session(SECRET, FakeOpener(refusal))
        with self.assertRaises(NexusApiError) as raised:
            session.call("GET", "/mod-files/1/versions")
        self.assertEqual(raised.exception.status, 422)
        self.assertIn("/version : taken", str(raised.exception))

    def test_the_completion_document_numbers_the_parts_in_order(self):
        self.assertEqual(completion_document(["a", "b&"]),
                         "<CompleteMultipartUpload><Part><PartNumber>1</PartNumber><ETag>a</ETag></Part>"
                         "<Part><PartNumber>2</PartNumber><ETag>b&amp;</ETag></Part></CompleteMultipartUpload>")


class FakeCreationApi(FakeApi):
    """The main file `22` lists `versions`; the file created answers to the identifiers in `readable`."""

    def __init__(self, versions, mod_files=(), readable=("41",), **options):
        super().__init__(versions, **options)
        self.mod_files_listed, self.readable, self.created = list(mod_files), set(readable), []

    def mod_files(self, mod_id):
        self.calls.append(f"files {mod_id}")
        return list(self.mod_files_listed)

    def versions(self, file_id):
        self.calls.append(f"versions {file_id}")
        if file_id == "22":
            return list(self.listed)
        if file_id not in self.readable:
            raise NexusApiError(404, "Not Found")
        return list(self.created)

    def create_file(self, request):
        self.calls.append("create file")
        self.request = request
        self.created.append(published(request["version"], "1", size_in_bytes=self.size))
        return {"id": "41", "game_scoped_id": "42", "name": request["name"], "file_category": request["file_category"]}


class CreateTests(unittest.TestCase):
    def setUp(self):
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.archive = Path(temporary.name) / "bb-repair-tool-1.2.0-ready-both-1.09.zip"
        self.archive.write_bytes(b"0123456789")
        self.reports = []

    def create(self, api, main=DECLARATION):
        create(api, NexusPlan(BOTH, "1.2.0", self.archive, CHANGES), "ready-both", main, self.reports.append,
               lambda seconds: None)

    def test_lists_the_files_then_uploads_creates_reads_back_and_adds_the_changelog(self):
        api = FakeCreationApi([published("1.0.0", "1"), published("1.1.0", "2")],
                              mod_files=[{"id": "22", "name": "Repair Tool 1.1.0 - held weapon (game 1.09)"}])
        self.create(api)
        self.assertEqual(api.calls, [
            "files 11", "versions 22", f"start {self.archive.name}", "complete 3", f"finalise {UPLOAD}",
            "create file", "versions 41", "changelogs 11", "changelog 11 1.2.0"])
        self.assertEqual(api.request, {
            "upload_id": UPLOAD, "mod_id": "11", "name": "Repair Tool 1.2.0 - both weapons (game 1.09)",
            "version": "1.2.0", "description": "Mod already built for Bloodborne PS4 patch 1.09.",
            "file_category": "optional", "update_mod_version": False, "allow_mod_manager_download": False})
        self.assertEqual(api.changelog, "runes\nitems")
        self.assertIn("id 41, game_scoped_id 42", self.reports[0])
        self.assertIn("par id (41)", self.reports[1])
        self.assertIn('"fileId": "41"', self.reports[2])
        self.assertEqual(self.reports[-1], "Analyse antivirus de Nexus Mods : version 1.2.0 validée.")

    def test_refuses_a_file_already_on_the_page_whatever_its_version_before_any_upload(self):
        api = FakeCreationApi([], mod_files=[{"id": "22", "name": "Repair Tool 1.2.0 - held weapon (game 1.09)"},
                                             {"id": "41", "name": "Repair Tool 1.1 - both weapons (game 1.09)"}])
        with self.assertRaises(ValueError) as raised:
            self.create(api)
        self.assertIn("41", str(raised.exception))
        self.assertNotIn("22", str(raised.exception))
        self.assertEqual(api.calls, ["files 11"])

    def test_reads_the_created_version_back_with_its_game_scoped_id_when_its_id_fails(self):
        api = FakeCreationApi([published("1.1.0", "2")], readable=("42",))
        self.create(api)
        self.assertEqual(api.calls[6:8], ["versions 41", "versions 42"])
        self.assertIn("par game_scoped_id (42)", self.reports[1])
        self.assertIn('"fileId": "42"', self.reports[2])

    def test_says_the_file_exists_when_no_identifier_reads_it_back(self):
        api = FakeCreationApi([published("1.1.0", "2")], readable=())
        with self.assertRaises(ValueError) as raised:
            self.create(api)
        self.assertIn("ne pas relancer create", str(raised.exception))
        self.assertIn("id 41, game_scoped_id 42", self.reports[0])
        self.assertNotIn("changelogs 11", api.calls)

    def test_mirrors_the_mod_manager_download_of_the_main_file_latest_version_only(self):
        api = FakeCreationApi([published("1.0.0", "1"), published("1.1.0", "2", supports_mod_managers=True)])
        self.create(api)
        self.assertIs(api.request["allow_mod_manager_download"], True)
        self.assertNotIn("primary_mod_manager_download", api.request)
        api = FakeCreationApi([])
        self.create(api, main=dataclasses.replace(DECLARATION, file_id=None))
        self.assertNotIn("allow_mod_manager_download", api.request)
        self.assertNotIn("versions 22", api.calls)


class CommandTests(unittest.TestCase):
    """The shipped declaration and CHANGELOG.md, with the version 1.0.0 they always describe."""

    def run_main(self, command, version="1.0.0", environ=None, archive_name=None, file="ready", connect=Session):
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        archive = Path(temporary.name) / (archive_name or read_declaration(file or "ready").archive_name_of(version))
        archive.write_bytes(b"zip")
        connected = []
        argv = [command, "--version", version] + (["--file", file] if file else [])
        if command != "check":
            argv += ["--archive", str(archive)]
        output, errors = io.StringIO(), io.StringIO()
        with contextlib.redirect_stdout(output), contextlib.redirect_stderr(errors):
            status = main(argv, environ or {}, connect=lambda key: connected.append(key) or connect(key))
        return status, output.getvalue(), errors.getvalue(), connected

    def declared(self, **changes):
        """The shipped declaration once the page exists, `ready` uploaded as `22` and the other files not created yet,
        then `changes` applied to every file."""
        declarations = {key: dataclasses.replace(shipped, **{
            "page": shipped.page or PAGE, "mod_id": shipped.mod_id or "11",
            "file_id": "22" if key == "ready" else None, **changes}) for key, shipped in read_declarations().items()}
        return mock.patch("release.nexus.__main__.read_declarations", return_value=declarations)

    def test_check_describes_every_declared_file_without_any_key_nor_network(self):
        with self.declared():
            status, output, _, connected = self.run_main("check", file=None)
        self.assertEqual(status, 0)
        ready, both = output.splitlines()
        self.assertIn("Repair Tool 1.0.0 - held weapon (game 1.09)", ready)
        self.assertIn("bb-repair-tool-1.0.0-ready-1.09.zip", ready)
        self.assertIn("fichier 22", ready)
        self.assertIn("Repair Tool 1.0.0 - both weapons (game 1.09)", both)
        self.assertIn("bb-repair-tool-1.0.0-ready-both-1.09.zip", both)
        self.assertIn("commande create", both)
        self.assertEqual(connected, [])

    def test_check_describes_only_the_file_it_names(self):
        status, output, _, _ = self.run_main("check", file="ready-both")
        self.assertEqual(status, 0)
        self.assertEqual(len(output.splitlines()), 1)
        self.assertIn("ready-both", output)

    def test_publish_refuses_while_the_mod_page_does_not_exist(self):
        with self.declared(page=None, mod_id=None, file_id=None):
            checked, output, _, _ = self.run_main("check")
            status, _, errors, connected = self.run_main("publish", environ={"NEXUS_API_KEY": SECRET})
        self.assertEqual(checked, 0)
        self.assertIn("la page à créer", output)
        self.assertEqual(status, 1)
        self.assertIn("modId", errors)
        self.assertEqual(connected, [])

    def test_publish_refuses_to_start_without_its_key(self):
        with self.declared():
            status, _, errors, _ = self.run_main("publish")
        self.assertEqual(status, 1)
        self.assertIn("NEXUS_API_KEY", errors)

    def test_publish_refuses_an_archive_of_another_name_before_any_call(self):
        with self.declared():
            status, _, errors, connected = self.run_main("publish", environ={"NEXUS_API_KEY": SECRET},
                                                         archive_name="bb-repair-tool-1.0.0-win-x64.zip")
        self.assertEqual(status, 1)
        self.assertIn("bb-repair-tool-1.0.0-ready-1.09.zip", errors)
        self.assertNotIn(SECRET, errors)
        self.assertEqual(connected, [])

    def test_the_tool_is_not_a_nexus_file(self):
        status, _, errors, _ = self.run_main("check", file="tool", archive_name="bb-repair-tool-1.0.0-win-x64.zip")
        self.assertEqual(status, 1)
        self.assertIn("tool", errors)

    def test_a_file_not_created_yet_is_checked_but_never_published(self):
        with self.declared():
            checked, output, _, _ = self.run_main("check", file="ready-both")
            status, _, errors, connected = self.run_main("publish", environ={"NEXUS_API_KEY": SECRET},
                                                         file="ready-both")
        self.assertEqual(checked, 0)
        self.assertIn("fichier à créer avec la commande create", output)
        self.assertEqual(status, 1)
        self.assertIn("-f create=ready-both", errors)
        self.assertEqual(connected, [])

    def test_create_refuses_a_file_that_already_has_its_file_id_before_any_call(self):
        with self.declared():
            status, _, errors, connected = self.run_main("create", environ={"NEXUS_API_KEY": SECRET})
        self.assertEqual(status, 1)
        self.assertIn("fileId 22", errors)
        self.assertEqual(connected, [])

    def test_create_refuses_an_archive_of_another_name_before_any_call(self):
        with self.declared():
            status, _, errors, connected = self.run_main("create", environ={"NEXUS_API_KEY": SECRET},
                                                         file="ready-both",
                                                         archive_name="bb-repair-tool-1.0.0-ready-1.09.zip")
        self.assertEqual(status, 1)
        self.assertIn("bb-repair-tool-1.0.0-ready-both-1.09.zip", errors)
        self.assertEqual(connected, [])

    def test_create_makes_the_file_and_never_prints_the_key(self):
        api = FakeCreationApi([published("1.0.0", "1")], states=("available",))
        with self.declared():
            status, output, errors, connected = self.run_main("create", environ={"NEXUS_API_KEY": SECRET},
                                                              file="ready-both", connect=lambda key: api)
        self.assertEqual((status, errors), (0, ""))
        self.assertEqual(connected, [SECRET])
        self.assertIn('"fileId": "41"', output)
        self.assertEqual(api.request["name"], "Repair Tool 1.0.0 - both weapons (game 1.09)")
        self.assertNotIn(SECRET, output)

    def test_refuses_an_unknown_file(self):
        status, _, errors, _ = self.run_main("check", archive_name="any.zip", file="other")
        self.assertEqual(status, 1)
        self.assertIn("other", errors)

    def test_refuses_a_version_that_changelog_does_not_describe(self):
        status, _, errors, _ = self.run_main("check", version="9.9.9")
        self.assertEqual(status, 1)
        self.assertIn("9.9.9", errors)


if __name__ == "__main__":
    unittest.main()
