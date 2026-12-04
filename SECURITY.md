# Security policy

## Reporting a vulnerability

Report it privately through GitHub:
**[Report a vulnerability](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/security/advisories/new)**
(Security tab of the repository). Do not open a public issue, pull request or Nexus Mods post.

Include the tool version (`bb-repair-tool --version`), the command you ran, what happened and how to reproduce it.
**Never attach game files** or files the tool generated (`*.dcx`): they contain FromSoftware data. Describe them
instead (file path, size, SHA-256), or the change that triggers the issue.

You will get an answer within 7 days. Please keep the issue private until a fixed release is published, or for 90
days after that answer, whichever comes first. You will be credited in the advisory unless you prefer otherwise.

## Scope

In scope:

- `bb-repair-tool` and the libraries it is built from (`src/`): for instance a file written outside the
  `mods\RepairTool` folder it manages (bbport) or outside the files it records in `<game>-mods` (shadPS4), a folder
  removed that the tool did not create (no manifest), a file removed or replaced in `<game>-mods` that the tool did not
  write, or a crash, hang or runaway allocation on a crafted game file, bbport log, shadPS4 settings file, settings
  file or PNG icon.
- The release archives and the pipeline that builds them (`.github/workflows/`, `release/`): anything that could ship
  a tampered executable or a tampered ready-to-use file.

Out of scope: the game itself, bbport, shadPS4 and other mods (report to their authors), and the absence of code
signing (see below).

## Supported versions

Only the [latest release](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/releases/latest) gets
fixes. There are no backports.

## Verify a release

The executable is not code-signed. Each release archive comes with its SHA-256 (`*.zip.sha256`) and a signed
[build provenance attestation](https://docs.github.com/actions/security-for-github-actions/using-artifact-attestations)
proving it was built by this repository's `CI` workflow from the tagged commit. With the
[GitHub CLI](https://cli.github.com/):

```sh
gh attestation verify bb-repair-tool-<version>-win-x64.zip --repo LINDECKER-Charles/bloodborne-mod-auto-repair-weapon
```

The attestation is for the tool's archive on the GitHub release, and works on any byte-identical copy of it. The
ready-to-use files (`bb-repair-tool-<version>-ready-1.09.zip` and `bb-repair-tool-<version>-ready-both-1.09.zip`, on the
GitHub release and on Nexus Mods) have no attestation of their own, so `gh attestation verify` does not apply to them:
the maintainer builds them from patch 1.09 with the attested tool of the same release and uploads them with their
SHA-256; they contain no executable.

## How the repository protects itself

- **Dependencies**: Dependabot alerts and security updates, and weekly version updates for NuGet packages and GitHub
  Actions (`.github/dependabot.yml`). The build fails on any NuGet package with a known vulnerability, direct or
  transitive (NuGet audit, warnings as errors). Packages come from nuget.org only (`nuget.config`).
- **Code**: CodeQL analyses the C# code, the Nexus Mods publisher (Python) and the workflows on every push and pull
  request, and weekly.
- **Pipeline**: actions pinned by commit SHA, read-only tokens by default, no credentials left in the checkout. The
  release is built with a read-only token; only the publishing job, which runs none of the repository's code, can
  write and sign. The `Nexus Mods` workflow sends the ready-to-use file of the GitHub release, checked against its
  published SHA-256, with a read-only token and the Python standard library only.
- **Secrets**: the tool needs none and the repository holds none. The Nexus Mods API key is a secret of the
  `nexus-mods` environment, which only `main` can deploy to: pull requests never see it. Secret scanning with push
  protection is on.
