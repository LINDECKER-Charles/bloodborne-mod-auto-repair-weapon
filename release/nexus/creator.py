"""Creates on Nexus Mods, once, a declared file that has no `fileId` yet, with the archive of a version.

The API creates a file without looking for an existing one: the files of the mod are listed first, and one whose name
follows the declared template, whatever its version, stops the creation before anything is sent. The API returns two
identifiers for the file created (`id`, `game_scoped_id`); either is tried to read its version back. Neither is the
*File ID* of the file's Advanced tab, the one `/mod-files/{id}/versions` takes: when neither reads back, as on the
first creation (2026-12-04, HTTP 404 for both), that File ID is reported in `release/nexus.json` by hand. Installation
through mod managers follows the latest version of the main file. Past the creation, any failure says so: running
`create` again would be refused by the listing anyway."""

import re
import time

from .declaration import MAIN_CATEGORY
from .publisher import confirmed_in, mod_manager_download, previous_version, publish_changelog, report_scan
from .upload import upload_archive

ID_FIELDS = ("id", "game_scoped_id")
PRINTABLE_ID = re.compile(r"[A-Za-z0-9-]{1,64}")


def create(api, plan, file, main, report, wait=time.sleep):
    """Creates the file `file` of `plan`; `main` is the declaration of the page's main file."""
    declaration, version = plan.declaration, plan.version
    existing = matching_files(api.mod_files(declaration.mod_id), declaration)
    if existing:
        raise ValueError(f"Nexus Mods porte déjà le fichier « {file} » (identifiant(s) : {', '.join(existing)}) : "
                         "reporter le sien dans son fileId de release/nexus.json, sans le recréer.")
    main_versions = api.versions(main.file_id) if main.file_id is not None else []
    upload = upload_archive(api, plan.archive, wait)
    created = api.create_file(file_request(plan, main_versions, upload))
    report(f"::notice::Fichier « {file} » créé sur Nexus Mods ({declaration.page}) : "
           + ", ".join(f"{field} {shown(created.get(field))}" for field in ID_FIELDS) + ".")
    try:
        file_id, published = read_back(api, plan, created, report)
        report(f'::notice::Reporter "fileId": "{file_id}" dans release/nexus.json, fichier « {file} ».')
        publish_changelog(api, plan, previous_version(main_versions, version), report)
        report_scan(published, version, report)
    except ValueError as error:
        raise ValueError(f"{error} Le fichier « {file} » existe pourtant sur Nexus Mods : ne pas relancer create, "
                         "reporter dans release/nexus.json le File ID de son onglet Advanced (Manage, Files, "
                         "Advanced), que l'API de création ne renvoie pas.") from None


def matching_files(files, declaration):
    """The identifiers of the listed files named as the declaration names any version."""
    pattern = declaration.display_name_pattern()
    return [shown(entry.get("id")) for entry in files
            if isinstance(entry.get("name"), str) and pattern.fullmatch(entry["name"])]


def file_request(plan, main_versions, upload):
    declaration, version = plan.declaration, plan.version
    request = {"upload_id": upload, "mod_id": declaration.mod_id, "name": declaration.display_name_of(version),
               "version": version, "description": declaration.description, "file_category": declaration.category,
               "update_mod_version": declaration.category == MAIN_CATEGORY}
    return request | mod_manager_download(main_versions)


def read_back(api, plan, created, report):
    """The identifier that reads the created version back, with the weight of the archive: `id`, else
    `game_scoped_id`, and that version."""
    failures, tried = [], []
    for field in ID_FIELDS:
        file_id = created.get(field)
        if file_id in tried:
            continue
        tried.append(file_id)
        try:
            published = confirmed_in(api.versions(file_id), plan)
        except ValueError as error:
            failures.append(f"{field} {shown(file_id)} : {error}")
            continue
        report(f"Version {plan.version} relue sur Nexus Mods par {field} ({file_id}).")
        return file_id, published
    raise ValueError(f"La version {plan.version} créée ne se relit par aucun identifiant ({' ; '.join(failures)}).")


def shown(value):
    """An identifier as the API returned it, on a single line."""
    return value if isinstance(value, str) and PRINTABLE_ID.fullmatch(value) else repr(value)
