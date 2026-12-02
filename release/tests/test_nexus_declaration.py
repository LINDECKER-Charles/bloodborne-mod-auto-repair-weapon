"""The declared Nexus files name the archives of a release and only carry what the API accepts."""

import copy
import json
import tempfile
import unittest
from pathlib import Path

from release.nexus.declaration import DECLARATION, ROOT, read_declaration


def published(data):
    """The shipped declaration once its page exists and its files are uploaded: sample identifiers where it has none."""
    data = copy.deepcopy(data)
    data["page"] = data["page"] or "https://www.nexusmods.com/bloodborne/mods/1"
    data["modId"] = data["modId"] or "11"
    for number, entry in enumerate(data["files"].values(), start=22):
        entry["fileId"] = entry["fileId"] or str(number)
    return data


class DeclarationTests(unittest.TestCase):
    def setUp(self):
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.folder = Path(temporary.name)
        self.shipped = published(json.loads(DECLARATION.read_text(encoding="utf-8")))
        for entry in self.shipped["files"].values():
            copied = self.folder / entry["description"]
            copied.parent.mkdir(parents=True, exist_ok=True)
            copied.write_text((ROOT / entry["description"]).read_text(encoding="utf-8"), encoding="utf-8")

    def declare(self, data, file="tool"):
        path = self.folder / "nexus.json"
        path.write_text(json.dumps(data), encoding="utf-8")
        return read_declaration(file, path, self.folder)

    def changed(self, file="tool", **changes):
        data = copy.deepcopy(self.shipped)
        data["files"][file].update(changes)
        return data

    def test_the_shipped_declaration_names_the_archives_of_package_ps1_and_ready_ps1(self):
        tool, ready = read_declaration(), read_declaration("ready")
        self.assertEqual(tool.archive_name_of("1.2.0"), "bb-repair-tool-1.2.0-win-x64.zip")
        self.assertEqual(tool.display_name_of("1.2.0"), "bb-repair-tool 1.2.0 (Windows)")
        self.assertEqual(tool.description, (ROOT / "docs/nexus/file-description.txt").read_text(encoding="utf-8").strip())
        self.assertEqual(ready.archive_name_of("1.2.0"), "bb-repair-tool-1.2.0-ready-1.09.zip")
        self.assertEqual(ready.display_name_of("1.2.0"), "Ready to use 1.2.0 (game 1.09)")
        self.assertEqual(ready.description,
                         (ROOT / "docs/nexus/ready-description.txt").read_text(encoding="utf-8").strip())

    def test_refuses_what_nexus_would_refuse_once_the_archive_is_sent(self):
        description = self.folder / self.shipped["files"]["tool"]["description"]
        for text in ("", "x" * 256):
            description.write_text(text, encoding="utf-8")
            with self.assertRaises(ValueError):
                self.declare(self.shipped)
        with self.assertRaises(ValueError):
            self.declare(self.changed(displayName="x" * 51))

    def test_names_a_file_as_the_upload_form_of_nexus_allows(self):
        for name in ("Repair tool {version} — ready", "bb-repair-tool {version}: Windows"):
            with self.assertRaises(ValueError):
                self.declare(self.changed(displayName=name))
        tool = self.declare(self.changed(displayName="x" * 40 + " {version}"))
        self.assertEqual(tool.display_name_of("1.0.0"), "x" * 40 + " 1.0.0")
        with self.assertRaises(ValueError):
            tool.display_name_of("1.0.0-beta.10")

    def test_refuses_a_page_or_identifiers_that_are_not_nexus_ones(self):
        for data in ({**self.shipped, "page": "https://example.test/mods/1"}, {**self.shipped, "modId": "0"},
                     {**self.shipped, "modId": 11}, self.changed(fileId="12a"), self.changed(fileId=22)):
            with self.assertRaises(ValueError):
                self.declare(data)

    def test_refuses_unknown_fields_and_templates(self):
        for data in ({**self.shipped, "extra": "x"}, self.changed(extra="x"),
                     self.changed(archiveName="../{version}.zip"),
                     *(self.changed(displayName=template) for template in ("{build}", "{0}", "{"))):
            with self.assertRaises(ValueError):
                self.declare(data)

    def test_a_file_not_uploaded_yet_has_no_file_id_and_is_still_checked(self):
        self.assertIsNone(self.declare(self.changed("ready", fileId=None), "ready").file_id)
        with self.assertRaises(ValueError):
            self.declare(self.changed("ready", displayName="{build}"), "tool")

    def test_refuses_a_description_outside_the_repository(self):
        outside = self.folder.parent / f"{self.folder.name}-outside.txt"
        outside.write_text("outside", encoding="utf-8")
        self.addCleanup(outside.unlink)
        for path in (f"../{outside.name}", str(outside), "docs/nexus/missing.txt"):
            with self.assertRaises(ValueError):
                self.declare(self.changed(description=path))

    def test_refuses_two_files_on_the_same_nexus_file_or_archive(self):
        tool = self.shipped["files"]["tool"]
        for changes in ({"fileId": tool["fileId"]}, {"archiveName": tool["archiveName"]}):
            with self.assertRaises(ValueError):
                self.declare(self.changed("ready", **changes))

    def test_a_mod_without_page_yet_is_checked_without_page_nor_file_ids(self):
        unpublished = copy.deepcopy(self.shipped)
        unpublished.update(page=None, modId=None)
        for entry in unpublished["files"].values():
            entry["fileId"] = None
        tool = self.declare(unpublished)
        self.assertEqual((tool.page, tool.mod_id, tool.file_id), (None, None, None))
        for changes in ({"modId": "11"}, {"page": self.shipped["page"]}):
            with self.assertRaises(ValueError):
                self.declare({**unpublished, **changes})
        uploaded = copy.deepcopy(unpublished)
        uploaded["files"]["tool"]["fileId"] = "22"
        with self.assertRaises(ValueError):
            self.declare(uploaded)

    def test_refuses_an_unknown_file_and_a_declaration_without_the_tool(self):
        with self.assertRaises(ValueError):
            self.declare(self.shipped, "other")
        without_tool = copy.deepcopy(self.shipped)
        without_tool["files"] = {"ready": without_tool["files"]["ready"]}
        with self.assertRaises(ValueError):
            self.declare(without_tool, "ready")


if __name__ == "__main__":
    unittest.main()
