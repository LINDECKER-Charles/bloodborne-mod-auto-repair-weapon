<#
.SYNOPSIS
    Builds the release archive: bb-repair-tool as a self-contained Windows executable, its settings file and the
    double-click scripts, zipped as artifacts/bb-repair-tool-<version>-win-x64.zip.

.DESCRIPTION
    The archive holds the tool only. It refuses to package any game file, and the tool's optional icon image (an asset
    of another game, kept out of the repository): the mod is generated on the player's machine, from their own dump.
#>
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'archive.ps1')

$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'src/RepairTool/RepairTool.csproj'
$runtime = 'win-x64'

$version = (& dotnet msbuild $project -getProperty:Version -nologo | Out-String).Trim()
if ($LASTEXITCODE -ne 0 -or -not $version) { throw "Version introuvable dans $project." }

$artifacts = Join-Path $root 'artifacts'
$stage = Join-Path $artifacts 'bb-repair-tool'
$zip = Join-Path $artifacts (Get-ToolArchiveName -Version $version)
foreach ($path in $stage, $zip) {
    if (Test-Path $path) { Remove-Item -LiteralPath $path -Recurse -Force }
}

& dotnet publish $project -c Release -r $runtime --self-contained -nologo `
    -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -p:DebugType=none -o $stage
if ($LASTEXITCODE -ne 0) { throw "dotnet publish a échoué (code $LASTEXITCODE)." }

# The project copies a local icon next to the settings when one exists on this machine: it never ships.
Remove-Item -LiteralPath (Join-Path $stage 'config/repair-powder.png') -ErrorAction SilentlyContinue
Copy-Item -LiteralPath (Join-Path $root 'local.settings.example.json'), (Join-Path $root 'LICENSE') -Destination $stage
Copy-Item -Path (Join-Path $PSScriptRoot 'files/*') -Destination $stage

$expected = @(
    'bb-repair-tool.exe', 'config/repair-tool.json', 'local.settings.example.json', 'LICENSE', 'README.txt',
    'install-bbport.cmd', 'uninstall-bbport.cmd', 'plan-bbport.cmd',
    'install-shadps4.cmd', 'uninstall-shadps4.cmd', 'plan-shadps4.cmd'
)
New-ReleaseArchive -Stage $stage -Zip $zip -Expected $expected
