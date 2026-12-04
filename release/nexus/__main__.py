"""Checks, then adds the archive of a release to one of its Nexus Mods files, or creates that file once.

`check` reads the declaration (`release/nexus.json`) and the changes of a version, offline: CI runs it on every build,
so a version that Nexus would refuse fails on its pull request. It checks every declared file, or the one named by
`--file`. `publish` adds an archive to the declared file named by `--file`, by default `ready`: the mod built by
`release/ready.ps1` on the maintainer's machine, which has the game, and added to the GitHub release; the workflow
`nexus.yml` sends that release asset. `create` makes on Nexus, once, the declared file named by `--file` that has no
`fileId` yet, with the archive of a version; its identifier is then reported in the declaration by hand. The API key
only comes from the environment (`NEXUS_API_KEY`): never as an argument, never written, never printed."""

import argparse
import os
import sys
import time
from pathlib import Path

from .api import NexusApi
from .changelog import changes_of, read_changelog
from .creator import create
from .declaration import MAIN, declared_file, read_declarations
from .publisher import NexusPlan, publish
from .transport import Session, Storage
from .versions import release_version

API_KEY_VARIABLE = "NEXUS_API_KEY"
CREATION = "gh workflow run nexus.yml --ref main -f version={version} -f create={file}"


def parse_arguments(argv):
    parser = argparse.ArgumentParser(prog="python -m release.nexus",
                                     description="Publication d'une release sur Nexus Mods.")
    commands = parser.add_subparsers(dest="command", required=True)
    check = commands.add_parser("check", help="vérifie la fiche Nexus et les nouveautés d'une version, sans réseau")
    send = commands.add_parser("publish", help="ajoute l'archive d'une version à un fichier Nexus Mods")
    make = commands.add_parser("create", help="crée sur Nexus Mods, une fois, un fichier déclaré sans fileId")
    for command in (check, send, make):
        command.add_argument("--version", required=True, help="version de Directory.Build.props")
    check.add_argument("--file", help="fichier de release/nexus.json (défaut : tous)")
    send.add_argument("--file", default=MAIN, help=f"fichier de release/nexus.json (défaut : {MAIN})")
    make.add_argument("--file", required=True, help="fichier de release/nexus.json, sans fileId")
    for command in (send, make):
        command.add_argument("--archive", required=True, type=Path, help="archive de cette version pour ce fichier")
    return parser.parse_args(argv)


def plans_of(options, declarations):
    """The plan of each file the command names; with an archive, only once nothing forbids sending it."""
    version, changes = release_version(options.version), read_changelog()
    changes_of(changes, version)
    files = [options.file] if options.file else list(declarations)
    plans = {file: NexusPlan(declared_file(declarations, file), version, None, changes) for file in files}
    if options.command == "check":
        return plans
    file, plan = options.file, plans[options.file]
    if plan.declaration.mod_id is None:
        raise ValueError("La page Nexus Mods du mod n'existe pas encore : la créer (docs/nexus/README.md), puis "
                         "reporter page, modId et fileId dans release/nexus.json.")
    if options.command == "publish" and plan.declaration.file_id is None:
        raise ValueError(f"Le fichier « {file} » n'a pas encore de fileId : le créer une fois sur Nexus Mods avec la "
                         f"commande create ({CREATION.format(version=version, file=file)}), puis reporter son "
                         "identifiant dans release/nexus.json.")
    if options.command == "create" and plan.declaration.file_id is not None:
        raise ValueError(f"Le fichier « {file} » existe déjà sur Nexus Mods (fileId {plan.declaration.file_id}) : "
                         "publish lui ajoute ses versions.")
    archive = verified_archive(options.archive, plan.declaration.archive_name_of(version))
    return {file: NexusPlan(plan.declaration, version, archive, changes)}


def verified_archive(path, expected_name):
    if path.is_symlink() or not path.is_file() or path.stat().st_size == 0:
        raise ValueError(f"L'archive {path} n'est pas un fichier ordinaire non vide.")
    if path.name != expected_name:
        raise ValueError(f"L'archive de cette version s'appelle {expected_name}, pas {path.name}.")
    return path


def describe(file, plan):
    declaration, version = plan.declaration, plan.version
    target = f"fichier {declaration.file_id}" if declaration.file_id else "fichier à créer avec la commande create"
    return (f"Nexus Mods, {file} : « {declaration.display_name_of(version)} » ({declaration.archive_name_of(version)}), "
            f"{declaration.category}, {len(changes_of(plan.changes, version))} changement(s), {target} de "
            f"{declaration.page or 'la page à créer'}.")


def connect_to_nexus(api_key):
    return NexusApi(Session(api_key), Storage())


def main(argv=None, environ=os.environ, connect=connect_to_nexus, wait=time.sleep):
    options = parse_arguments(argv)
    try:
        declarations = read_declarations()
        plans = plans_of(options, declarations)
        api = connect(environ.get(API_KEY_VARIABLE, "")) if options.command != "check" else None
        for file, plan in plans.items():
            print(describe(file, plan))
        if options.command == "publish":
            publish(api, plans[options.file], print, wait)
        elif options.command == "create":
            create(api, plans[options.file], options.file, declarations[MAIN], print, wait)
    except (OSError, ValueError, TypeError, KeyError) as error:
        print(f"Publication Nexus Mods refusée : {error}", file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
