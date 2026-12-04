<#
.SYNOPSIS
    New-ReleaseArchive: zips a staged folder, once it holds exactly the expected files, and writes its SHA-256 next to
    the zip. Get-ToolArchiveName and Get-ReadyArchiveName: the names of the assets of a GitHub release, the tool (built
    by CI) and each mod ready to use (built by ready.ps1, each a file of release/nexus.json). Get-ReadyVariants: the
    ready-to-use archives, main one first. Dot-sourced by package.ps1, ready.ps1 and notes.ps1.
#>

function Get-ToolArchiveName {
    param([Parameter(Mandatory)] [string] $Version)
    "bb-repair-tool-$Version-win-x64.zip"
}

<#
    One ready-to-use archive per file of release/nexus.json, built with its "repair" setting (config/repair-tool.json),
    with what one use repairs, in English and French, for its README and the release notes.
#>
function Get-ReadyVariants {
    $variants = @(
        [pscustomobject]@{
            File = 'ready'; Repair = 'held'
            RepairsEn = 'the right-hand weapon in your hand'; RepairsFr = "l'arme de main droite tenue en main"
        }
        [pscustomobject]@{
            File = 'ready-both'; Repair = 'both'
            RepairsEn = 'both your right-hand weapons'; RepairsFr = 'les deux armes de main droite'
        }
    )
    $declared = @((Get-Content -LiteralPath (Join-Path $PSScriptRoot 'nexus.json') -Raw | ConvertFrom-Json).files.PSObject.Properties.Name)
    if (Compare-Object $declared @($variants.File)) {
        throw "release/nexus.json déclare $($declared -join ', ') : une variante prête à l'emploi par fichier est attendue."
    }
    $variants
}

function Get-ReadyArchiveName {
    param([Parameter(Mandatory)] [string] $Version, [string] $File = 'ready')
    $entry = (Get-Content -LiteralPath (Join-Path $PSScriptRoot 'nexus.json') -Raw | ConvertFrom-Json).files.PSObject.Properties[$File]
    if (-not $entry) { throw "release/nexus.json ne déclare pas le fichier $File." }
    $entry.Value.archiveName.Replace('{version}', $Version)
}

function New-ReleaseArchive {
    [CmdletBinding()]
    param(
        # Full path of the staged folder: it becomes the archive's top folder.
        [Parameter(Mandatory)] [string] $Stage,
        [Parameter(Mandatory)] [string] $Zip,
        # Every file the archive must hold, relative to the stage, with '/' separators.
        [Parameter(Mandatory)] [string[]] $Expected
    )

    $actual = Get-ChildItem -LiteralPath $Stage -Recurse -File |
        ForEach-Object { $_.FullName.Substring($Stage.Length + 1).Replace('\', '/') } |
        Sort-Object
    $unexpected = @($actual | Where-Object { $Expected -notcontains $_ })
    $missing = @($Expected | Where-Object { $actual -notcontains $_ })
    if ($unexpected.Count -gt 0 -or $missing.Count -gt 0) {
        throw "Contenu de release inattendu. En trop : $($unexpected -join ', '). Manquant : $($missing -join ', ')."
    }

    if (Test-Path -LiteralPath $Zip) { Remove-Item -LiteralPath $Zip -Force }
    # Entries named by hand, with '/': under Windows PowerShell 5.1 (.NET Framework), Compress-Archive and
    # ZipFile.CreateFromDirectory write '\' separators, which other unzippers mishandle and Nexus Mods cannot preview.
    Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
    $top = Split-Path -Leaf $Stage
    $archive = [System.IO.Compression.ZipFile]::Open($Zip, [System.IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach ($relative in $actual) {
            [void][System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile(
                $archive, (Join-Path $Stage $relative), "$top/$relative", [System.IO.Compression.CompressionLevel]::Optimal)
        }
    }
    finally {
        $archive.Dispose()
    }

    $hash = (Get-FileHash -LiteralPath $Zip -Algorithm SHA256).Hash.ToLowerInvariant()
    # LF, as sha256sum writes it: with Set-Content's CRLF, `sha256sum -c` looks for a file name ending in CR.
    [System.IO.File]::WriteAllText("$Zip.sha256", "$hash  $(Split-Path -Leaf $Zip)`n", [System.Text.Encoding]::ASCII)
    $Zip
}
