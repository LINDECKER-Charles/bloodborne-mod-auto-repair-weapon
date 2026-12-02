<#
.SYNOPSIS
    Builds the ready-to-use archive of a released version: the mod built by that release's own tool, with its default
    settings, from the maintainer's dump of Bloodborne 1.09 alone, zipped as
    artifacts/bb-repair-tool-<version>-ready-1.09.zip.

.DESCRIPTION
    Runs on the maintainer's PC once CI has published the GitHub release v<version>: CI has no game files, by design.
    The tool is the release asset, checked against its build provenance attestation; the game is only read.

    Every file the mod replaces must come from the dump whose SHA-256 release/ready/sources-1.09.json lists: another
    patch, or a file already modded, is refused. The build uses the release's own settings, as shipped: the default
    bullet cost and the Repair Powder icon beside them.

    The archive carries modified FromSoftware files, never in git. It goes to the GitHub release v<version> beside the
    tool (-Upload), and from there, byte for byte the same, to the Nexus Mods page, whose only file it is ("ready" in
    release/nexus.json), since Nexus Mods takes no executable: -Upload starts the workflow nexus.yml, which sends it.
    It is not attested itself: its SHA-256 goes with it. It holds the mod folder as bbport loads it, its manifest (so
    that the tool can later replace or remove it) and an English and French README.

.PARAMETER Version
    A version already published on GitHub (tag v<version>).

.PARAMETER Game
    The dumped game folder, holding dvdroot_ps4: CUSA03173 at patch 1.09.

.PARAMETER Upload
    Adds the archive and its SHA-256 to the GitHub release v<version>, then starts the workflow nexus.yml on main, which
    sends them to Nexus Mods. A published asset is never replaced: when the release already carries the archive, the
    script stops before building anything.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $Version,
    [Parameter(Mandatory)] [string] $Game,
    [switch] $Upload
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'archive.ps1')

$modFolder = 'RepairTool'
$manifestName = 'repair-tool.json'
$defaultCost = 6
$defaultIcon = 'repair-powder.png'

if ($Version -notmatch '^(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(-[0-9A-Za-z.-]+)?$') {
    throw "Version attendue sous la forme X.Y.Z : $Version."
}
$Game = (Resolve-Path -LiteralPath $Game).Path

$root = Split-Path -Parent $PSScriptRoot
$sources = (Get-Content -LiteralPath (Join-Path $PSScriptRoot 'ready/sources-1.09.json') -Raw | ConvertFrom-Json).sources
$expected = @{}
foreach ($source in $sources.PSObject.Properties) { $expected[$source.Name] = $source.Value }
$toolArchive = Get-ToolArchiveName -Version $Version
$readyArchive = Get-ReadyArchiveName -Version $Version
$artifacts = Join-Path $root 'artifacts'
$work = Join-Path $artifacts 'ready'
$zip = Join-Path $artifacts $readyArchive

$repo = (& gh repo view --json nameWithOwner --jq .nameWithOwner | Out-String).Trim()
if ($LASTEXITCODE -ne 0 -or -not $repo) { throw 'Dépôt GitHub introuvable (gh repo view).' }
if ($Upload) {
    $assets = @(& gh release view "v$Version" --repo $repo --json assets --jq '.assets[].name')
    if ($LASTEXITCODE -ne 0) { throw "Release v$Version introuvable : la CI l'a-t-elle publiée ?" }
    if ($assets -contains $readyArchive) {
        throw "La release v$Version porte déjà $readyArchive : un fichier publié n'est jamais remplacé."
    }
}

if (Test-Path -LiteralPath $work) { Remove-Item -LiteralPath $work -Recurse -Force }
New-Item -ItemType Directory -Path $work | Out-Null
& gh release download "v$Version" --repo $repo --pattern $toolArchive --dir $work
if ($LASTEXITCODE -ne 0) { throw "$toolArchive introuvable dans la release v$Version : la CI l'a-t-elle publiée ?" }
$downloaded = Join-Path $work $toolArchive
& gh attestation verify $downloaded --repo $repo
if ($LASTEXITCODE -ne 0) { throw "Attestation de $toolArchive refusée." }

Expand-Archive -LiteralPath $downloaded -DestinationPath (Join-Path $work 'tool')
$tool = Join-Path $work 'tool/bb-repair-tool'
# The release's settings as shipped: the default cost, and the Repair Powder image beside them.
$config = Join-Path $tool 'config/repair-tool.json'
$released = Get-Content -LiteralPath $config -Raw
if ($released -notmatch "`"bulletCost`"\s*:\s*$defaultCost\b" -or $released -notmatch "`"icon`"\s*:\s*`"$([regex]::Escape($defaultIcon))`"" -or
    -not (Test-Path -LiteralPath (Join-Path $tool "config/$defaultIcon"))) {
    throw "Les réglages de la release v$Version ne sont plus $defaultCost balles et $defaultIcon : mettre à jour ready.ps1 et README.txt."
}
$build = Join-Path $work 'build'
Push-Location -LiteralPath $tool
try {
    & (Join-Path $tool 'bb-repair-tool.exe') build --game $Game --config $config --out $build
    if ($LASTEXITCODE -ne 0) { throw "bb-repair-tool build a échoué (code $LASTEXITCODE)." }
}
finally {
    Pop-Location
}

$stage = Join-Path $build $modFolder
$manifest = Get-Content -LiteralPath (Join-Path $stage $manifestName) -Raw | ConvertFrom-Json
$entries = @($manifest.Files)
$built = @($entries | ForEach-Object { $_.GamePath } | Sort-Object)
$listed = @($expected.Keys | Sort-Object)
if (Compare-Object $built $listed) {
    throw "Le mod construit ne remplace pas les fichiers de sources-1.09.json. Construits : $($built -join ', ')."
}
foreach ($entry in $entries) {
    if ($entry.BaseLayer -ne 'game' -or $entry.BaseSha256 -ne $expected[$entry.GamePath]) {
        throw "Source refusée : $($entry.GamePath) n'est pas le fichier 1.09 attendu (couche $($entry.BaseLayer), SHA-256 $($entry.BaseSha256))."
    }
    $data = Join-Path $stage "dvdroot_ps4/$($entry.GamePath)"
    if ((Get-FileHash -LiteralPath $data -Algorithm SHA256).Hash.ToLowerInvariant() -ne $entry.Sha256) {
        throw "$data ne correspond pas à son manifeste."
    }
}

Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'ready/README.txt') -Destination $stage
$content = @($built | ForEach-Object { "dvdroot_ps4/$_" }) + $manifestName, 'README.txt'
$archive = New-ReleaseArchive -Stage $stage -Zip $zip -Expected $content
Remove-Item -LiteralPath $work -Recurse -Force
Write-Output "Archive prête : $archive"
if ($Upload) {
    & gh release upload "v$Version" $archive "$archive.sha256" --repo $repo
    if ($LASTEXITCODE -ne 0) { throw "Envoi de $readyArchive sur la release v$Version refusé (code $LASTEXITCODE)." }
    Write-Output "Release GitHub v$Version : $readyArchive et son SHA-256 ajoutés."
    & gh workflow run nexus.yml --repo $repo --ref main -f "version=$Version"
    if ($LASTEXITCODE -ne 0) { throw "Envoi sur Nexus Mods non lancé : gh workflow run nexus.yml --ref main -f version=$Version." }
    Write-Output "Nexus Mods : envoi lancé (gh run list --repo $repo --workflow nexus.yml)."
}
else {
    Write-Output "Release GitHub : gh release upload v$Version `"$archive`" `"$archive.sha256`" --repo $repo"
    Write-Output "Nexus Mods : une fois l'archive sur la release, gh workflow run nexus.yml --repo $repo --ref main -f version=$Version"
}
