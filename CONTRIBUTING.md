# Contributing

Issues and pull requests are welcome: bug reports, in-game test results, and ideas for the item (cost, effect,
where it is sold).

## Ground rules

- **No game files, ever.** Do not commit, attach or paste `.dcx`, `.bnd`, `.param`, `.fmg`, `.emevd`, `.tpf` files or
  the tool's output (`out/`). The repository and the tool's archive contain code and one icon image (the Repair Powder's,
  made for this mod, `assets/repair-powder.png`); the mod is built on each player's machine from their own files. The one
  exception is the ready-to-use files (no executable), built by the maintainer outside the repository
  (`release/ready.ps1`) and published on the GitHub release and on Nexus Mods (the only files of its page).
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

The Nexus Mods publisher (`release/nexus`, run by the `Nexus Mods` workflow; every build runs its offline `check`)
needs Python 3.13 and nothing else:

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

CI cannot build the file Nexus Mods offers (it has no game files, and the tool is distributed on GitHub only); it runs
`python -m release.nexus check --version <version>` offline on every build. Then:

3. the maintainer builds the mod ready to use for patch 1.09 from that release, on their PC, and adds it to it with
   `release/ready.ps1 -Upload` ([build](docs/nexus/README.md#construire)): the release then has the tool and the two
   ready-to-use files (the weapon in hand, and both right-hand weapons), and its notes say which is which;
4. `ready.ps1 -Upload` starts the `Nexus Mods` workflow (`.github/workflows/nexus.yml`) on `main`, which sends that
   release asset, byte for byte, to the Nexus Mods file of `release/nexus.json`, with the CHANGELOG lines as its
   changelog ([upload](docs/nexus/README.md#versions-suivantes)). `CI` also calls it after every push to `main`: a
   release without its ready-to-use file yet sends nothing, and a version already on Nexus is never sent again.
