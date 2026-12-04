<#
.SYNOPSIS
    Writes the notes of a version's GitHub release to a file: its CHANGELOG.md section (the body, without the
    heading), then what each of the release's archives is.

.DESCRIPTION
    Fails when CHANGELOG.md has no section for the version, or an empty one: no version is published without notes.
    CI runs it on every build, so a pull request that sets a new <Version> without its section fails before main.

.PARAMETER Version
    The version, as in Directory.Build.props.

.PARAMETER Path
    The file to write.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $Version,
    [Parameter(Mandatory)] [string] $Path
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'archive.ps1')

# CI publishes the tool with these notes; the maintainer adds the ready-to-use archives (ready.ps1 -Upload).
$downloads = @'
### Downloads

| File | What it is |
|---|---|
{ready}
| `{tool}` | The tool (Windows x64): builds the mod from your own dump, on top of your other mods, with your own settings. |

Each archive comes with its SHA-256 (`.sha256`); the tool's also has a signed build provenance attestation
([verify a release](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/blob/v{version}/SECURITY.md#verify-a-release)).
How to install each: [README](https://github.com/LINDECKER-Charles/bloodborne-mod-auto-repair-weapon/blob/v{version}/README.md#install).
'@

$changelog = Get-Content -LiteralPath (Join-Path (Split-Path -Parent $PSScriptRoot) 'CHANGELOG.md') -Raw
$section = [regex]::Match($changelog, "(?ms)^## \[$([regex]::Escape($Version))\][^\n]*\n(.*?)(?=^## |\z)")
$notes = if ($section.Success) { $section.Groups[1].Value.Trim() } else { '' }
if (-not $notes) {
    throw "CHANGELOG.md n'a pas de section [$Version] : l'ajouter avant de publier cette version."
}

$ready = (Get-ReadyVariants | ForEach-Object {
    $main = if ($_.File -eq 'ready') { ' The main version.' } else { ' Install it instead of the main version, never both.' }
    "| ``$(Get-ReadyArchiveName -Version $Version -File $_.File)`` | The mod already built for patch 1.09, with the default " +
        "settings: one use repairs $($_.RepairsEn). A plain archive, no executable.$main |"
}) -join "`n"
$downloads = $downloads.Replace('{ready}', $ready).
    Replace('{tool}', (Get-ToolArchiveName -Version $Version)).Replace('{version}', $Version)
Set-Content -LiteralPath $Path -Value "$notes`n`n$($downloads.Trim())" -Encoding utf8
Write-Output $Path
