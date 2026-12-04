<#
.SYNOPSIS
    Builds the ready-to-use archives of a released version: the mod built by that release's own tool, with its default
    settings, from the maintainer's dump of Bloodborne 1.09 alone, once per variant: artifacts/bb-repair-tool-<version>-
    ready-1.09.zip (one use repairs the weapon in hand: the main one) and artifacts/bb-repair-tool-<version>-ready-both-
    1.09.zip (both right-hand weapons).

.DESCRIPTION
    Runs on the maintainer's PC once CI has published the GitHub release v<version>: CI has no game files, by design.
    The tool is the release asset, checked against its build provenance attestation; the game is only read.

    Every file the mod replaces must come from the dump whose SHA-256 release/ready/sources-1.09.json lists: another
    patch, or a file already modded, is refused. The build uses the release's own settings, as shipped: the default
    bullet cost and the Repair Powder icon beside them; only "repair" differs between the variants (Get-ReadyVariants).

    Each archive carries modified FromSoftware files, never in git. It goes to the GitHub release v<version> beside the
    tool (-Upload), and from there, byte for byte the same, to its Nexus Mods file (release/nexus.json), since Nexus
    Mods takes no executable: -Upload starts the workflow nexus.yml, which sends them. They are not attested
    themselves: each SHA-256 goes with its archive. Each holds the mod folder as bbport loads it, its manifest (so that
    the tool can later replace or remove it) and an English and French README.

.PARAMETER Version
    A version already published on GitHub (tag v<version>).

.PARAMETER Game
    The dumped game folder, holding dvdroot_ps4: CUSA03173 at patch 1.09.

.PARAMETER Upload
    Adds the archives and their SHA-256 to the GitHub release v<version>, then starts the workflow nexus.yml on main,
    which sends them to Nexus Mods. A published asset is never replaced: an archive the release already carries is not
    built again, and the script stops when it carries them all.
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
$defaultRepair = 'held'

if ($Version -notmatch '^(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(-[0-9A-Za-z.-]+)?$') {
    throw "Version attendue sous la forme X.Y.Z : $Version."
}
$Game = (Resolve-Path -LiteralPath $Game).Path

$root = Split-Path -Parent $PSScriptRoot
$sources = (Get-Content -LiteralPath (Join-Path $PSScriptRoot 'ready/sources-1.09.json') -Raw | ConvertFrom-Json).sources
$expected = @{}
foreach ($source in $sources.PSObject.Properties) { $expected[$source.Name] = $source.Value }
# UTF-8 without BOM: Windows PowerShell 5.1 would read it as ANSI.
$readme = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'ready/README.txt') -Raw -Encoding UTF8
$toolArchive = Get-ToolArchiveName -Version $Version
$artifacts = Join-Path $root 'artifacts'
$work = Join-Path $artifacts 'ready'

$repo = (& gh repo view --json nameWithOwner --jq .nameWithOwner | Out-String).Trim()
if ($LASTEXITCODE -ne 0 -or -not $repo) { throw 'Dépôt GitHub introuvable (gh repo view).' }
$variants = @(Get-ReadyVariants)
if ($Upload) {
    $assets = @(& gh release view "v$Version" --repo $repo --json assets --jq '.assets[].name')
    if ($LASTEXITCODE -ne 0) { throw "Release v$Version introuvable : la CI l'a-t-elle publiée ?" }
    $published = @($variants | Where-Object { $assets -contains (Get-ReadyArchiveName -Version $Version -File $_.File) })
    foreach ($variant in $published) {
        Write-Output "La release v$Version porte déjà $(Get-ReadyArchiveName -Version $Version -File $variant.File) : un fichier publié n'est jamais remplacé."
    }
    $variants = @($variants | Where-Object { $published -notcontains $_ })
    if ($variants.Count -eq 0) { throw "La release v$Version porte déjà toutes ses archives prêtes à l'emploi." }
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
# The release's settings as shipped: the default cost and repair, and the Repair Powder image beside them.
$config = Join-Path $tool 'config/repair-tool.json'
$released = Get-Content -LiteralPath $config -Raw -Encoding UTF8
$repairSetting = "`"repair`"\s*:\s*`"$defaultRepair`""
if ($released -notmatch "`"bulletCost`"\s*:\s*$defaultCost\b" -or $released -notmatch "`"icon`"\s*:\s*`"$([regex]::Escape($defaultIcon))`"" -or
    $released -notmatch $repairSetting -or -not (Test-Path -LiteralPath (Join-Path $tool "config/$defaultIcon"))) {
    throw "Les réglages de la release v$Version ne sont plus $defaultCost balles, repair $defaultRepair et $defaultIcon : mettre à jour ready.ps1 et README.txt."
}

$archives = foreach ($variant in $variants) {
    # Beside the shipped settings, so that the icon they name resolves the same way.
    $variantConfig = Join-Path $tool "config/repair-tool-$($variant.File).json"
    [System.IO.File]::WriteAllText($variantConfig, ($released -replace $repairSetting, "`"repair`": `"$($variant.Repair)`""))
    $build = Join-Path $work "build-$($variant.File)"
    Push-Location -LiteralPath $tool
    try {
        & (Join-Path $tool 'bb-repair-tool.exe') build --game $Game --config $variantConfig --out $build | Out-Host
        if ($LASTEXITCODE -ne 0) { throw "bb-repair-tool build ($($variant.File)) a échoué (code $LASTEXITCODE)." }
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
        throw "Le mod construit ($($variant.File)) ne remplace pas les fichiers de sources-1.09.json. Construits : $($built -join ', ')."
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

    $text = $readme.Replace('{REPAIRS_EN}', $variant.RepairsEn).Replace('{REPAIRS_FR}', $variant.RepairsFr).
        Replace('{MAIN_ARCHIVE}', (Get-ReadyArchiveName -Version $Version -File 'ready')).
        Replace('{BOTH_ARCHIVE}', (Get-ReadyArchiveName -Version $Version -File 'ready-both')).
        Replace('{THIS_ARCHIVE}', (Get-ReadyArchiveName -Version $Version -File $variant.File))
    if ($text -match '\{[A-Z_]+\}') { throw "README.txt garde un champ non rempli : $($Matches[0])." }
    [System.IO.File]::WriteAllText((Join-Path $stage 'README.txt'), $text, [System.Text.UTF8Encoding]::new($false))
    $content = @($built | ForEach-Object { "dvdroot_ps4/$_" }) + $manifestName, 'README.txt'
    New-ReleaseArchive -Stage $stage -Zip (Join-Path $artifacts (Get-ReadyArchiveName -Version $Version -File $variant.File)) -Expected $content
}
Remove-Item -LiteralPath $work -Recurse -Force
$archives | ForEach-Object { Write-Output "Archive prête : $_" }
if ($Upload) {
    foreach ($archive in $archives) {
        & gh release upload "v$Version" $archive "$archive.sha256" --repo $repo
        if ($LASTEXITCODE -ne 0) { throw "Envoi de $(Split-Path -Leaf $archive) sur la release v$Version refusé (code $LASTEXITCODE)." }
        Write-Output "Release GitHub v$Version : $(Split-Path -Leaf $archive) et son SHA-256 ajoutés."
    }
    & gh workflow run nexus.yml --repo $repo --ref main -f "version=$Version"
    if ($LASTEXITCODE -ne 0) { throw "Envoi sur Nexus Mods non lancé : gh workflow run nexus.yml --ref main -f version=$Version." }
    Write-Output "Nexus Mods : envoi lancé (gh run list --repo $repo --workflow nexus.yml)."
}
else {
    $listed = ($archives | ForEach-Object { "`"$_`" `"$_.sha256`"" }) -join ' '
    Write-Output "Release GitHub : gh release upload v$Version $listed --repo $repo"
    Write-Output "Nexus Mods : une fois les archives sur la release, gh workflow run nexus.yml --repo $repo --ref main -f version=$Version"
}
