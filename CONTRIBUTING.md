# Contributing

Issues and pull requests are welcome: bug reports, in-game test results, and ideas for the item (cost, effect,
where it is sold).

## Ground rules

- **No game files, ever.** Do not commit, attach or paste `.dcx`, `.bnd`, `.param`, `.fmg`, `.emevd`, `.tpf` files or
  the tool's output (`out/`). The repository and its GitHub releases contain only code; the mod is built on each
  player's machine from their own files. The one exception is the ready-to-use file on Nexus Mods, built by the
  maintainer outside the repository (`release/ready.ps1`).
- Tests that need the game read it from `BB_GAME_DIR` and are skipped without it, so CI never needs game files.
- **Security issues are reported privately**, never in a public issue: see [SECURITY.md](SECURITY.md).

## Build and test

Requires the .NET 10 SDK or newer. The game formats library is a git submodule (`lib/bloodborne-formats`, repository
[bloodborne-formats](https://github.com/LINDECKER-Charles/bloodborne-formats)): clone with `--recurse-submodules`, or
run `git submodule update --init` in an existing clone.

```sh
dotnet build BloodborneRepairTool.slnx   # warnings are errors
dotnet test BloodborneRepairTool.slnx
```

To run the tests against your own dump: `BB_GAME_DIR=<game folder> dotnet test BloodborneRepairTool.slnx`.

The Nexus Mods publisher (`release/nexus`) needs Python 3.13 and nothing else:

```sh
python -m unittest discover --start-directory release/tests --top-level-directory .
python -m release.nexus check --version <version>   # offline
```

## Commits

[Conventional Commits](https://www.conventionalcommits.org/): `type(scope): description`, one coherent change per
commit. The history is written in French; English is fine too. The scope names the area touched: `patch`
(`src/RepairTool/Patching`, `ModIds.cs`), `deploy` (`src/RepairTool/Layering`,
`src/RepairTool/Deployment`), `cli` (rest of `src/RepairTool`), `docs`. Tests take the scope of the code they test; CI
and build files take none, and moving the `lib/bloodborne-formats` submodule is `build(deps)`. Changes to the formats
themselves go to the bloodborne-formats repository, with their byte-exact test on the game's files.

## Releases

Declaring a version publishes it: no tag to push by hand.

1. Set `<Version>` in `Directory.Build.props` and add its `## [<version>] - <date>` section to `CHANGELOG.md`, in the
   same change. CI fails a version without its section (`release/notes.ps1`).
2. Merge to `main`. Once the `CI` workflow has built, tested and packaged that commit, its `release` job tags
   `v<version>` on it and publishes the GitHub release: the zip that run tested, its SHA-256, a signed build provenance
   attestation ([SECURITY.md](SECURITY.md#verify-a-release)) and the CHANGELOG section as notes. A version already
   tagged is skipped, so every other push to `main` publishes nothing.
3. Its `nexus` job then adds that same zip, byte for byte, as a new version of the Nexus Mods file declared in
   `release/nexus.json` (`tool`), with the CHANGELOG bullets as its changelog. A version already on Nexus is not sent
   again. Until the Nexus page exists and its identifiers are in `release/nexus.json`, `python -m release.nexus check`
   verifies the rest and `publish` refuses. See [docs/nexus/README.md](docs/nexus/README.md#publication-automatique).
4. The maintainer then builds the mod ready to use for patch 1.09 from that release (`release/ready.ps1`) and adds it
   to the Nexus file `ready`: CI has no game files. See
   [docs/nexus/README.md](docs/nexus/README.md#fichier-prêt-à-lemploi).
