[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$PackageDirectory,

    [Parameter(Mandatory = $true)]
    [string]$Destination,

    [Parameter(Mandatory = $true)]
    [string]$Version
)

$ErrorActionPreference = "Stop"

if ($Version -notmatch "^\d+(\.\d+)+$") {
    throw "Version must be a numeric dotted version, for example 0.2.6.1.42."
}

function Write-TextFile {
    param(
        [string]$Path,
        [string]$Content
    )

    [System.IO.File]::WriteAllText($Path, $Content, [System.Text.UTF8Encoding]::new($false))
}

function Get-PackageItem {
    param([System.IO.FileInfo]$File)

    $base = [System.IO.Path]::GetFileNameWithoutExtension($File.Name)
    $index = $base.IndexOf("-")
    if ($index -le 0 -or $index -ge $base.Length - 1) {
        throw "File '$($File.Name)' does not use the name-version convention."
    }

    return @{
        Name = $base.Substring(0, $index)
        Version = $base.Substring($index + 1)
    }
}

function Copy-VersionedFiles {
    param(
        [string]$SourceDirectory,
        [string]$DestinationDirectory,
        [string]$SourceExtension,
        [string]$DestinationExtension,
        [string]$ManifestKey
    )

    $items = [System.Collections.Generic.List[object]]::new()

    foreach ($file in Get-ChildItem $SourceDirectory -Filter "*$SourceExtension" -File) {
        if ($file.Name -eq "$ManifestKey.json") {
            continue
        }

        $item = Get-PackageItem $file
        Copy-Item $file.FullName (Join-Path $DestinationDirectory "$($item.Name)$DestinationExtension") -Force
        $items.Add([ordered]@{
            name = $item.Name
            v = $item.Version
            jest = "true"
            mod = "false"
        })
    }

    $manifest = [ordered]@{}
    $manifest[$ManifestKey] = $items
    Write-TextFile (Join-Path $DestinationDirectory "$ManifestKey.json") ($manifest | ConvertTo-Json -Depth 4)
}

$packagePath = Resolve-Path $PackageDirectory
$destinationPath = [System.IO.Path]::GetFullPath($Destination)

New-Item -ItemType Directory -Path $destinationPath -Force | Out-Null

$aresDirectory = Join-Path $destinationPath "Ares"
$modulesDirectory = Join-Path $destinationPath "Modules"
$languagesDirectory = Join-Path $destinationPath "lang"
$templatesDirectory = Join-Path $destinationPath "szablony"

foreach ($directory in @($aresDirectory, $modulesDirectory, $languagesDirectory, $templatesDirectory)) {
    New-Item -ItemType Directory -Path $directory -Force | Out-Null
}

$libraryPath = Join-Path $packagePath "Ares_lib.dll"
if (!(Test-Path $libraryPath)) {
    throw "Ares_lib.dll was not found in $packagePath."
}
Copy-Item $libraryPath (Join-Path $aresDirectory "Ares_lib.dll") -Force

$launcherPath = Join-Path $packagePath "Ares_Launcher.exe"
if (Test-Path $launcherPath) {
    Copy-Item $launcherPath $destinationPath -Force
}

$rootFiles = @()
foreach ($file in @("license.html", "logo.ico", "logo64.ico")) {
    $source = Join-Path $packagePath $file
    if (Test-Path $source) {
        Copy-Item $source $aresDirectory -Force
        $rootFiles += $file
    }
}

foreach ($dependency in Get-ChildItem $packagePath -Filter "*.dll" -File) {
    if ($dependency.Name -eq "Ares_lib.dll") {
        continue
    }
    Copy-Item $dependency.FullName $aresDirectory -Force
    $rootFiles += $dependency.Name
}

foreach ($dependency in Get-ChildItem (Join-Path $packagePath "modules") -Filter "*.dll" -File) {
    if ($rootFiles -contains $dependency.Name) {
        continue
    }
    Copy-Item $dependency.FullName $aresDirectory -Force
    $rootFiles += $dependency.Name
}

Write-TextFile (Join-Path $aresDirectory "v.txt") $Version
Write-TextFile (Join-Path $aresDirectory "files.txt") ($rootFiles -join "`n")
Write-TextFile (Join-Path $aresDirectory "baned.txt") ""

Copy-VersionedFiles `
    -SourceDirectory (Join-Path $packagePath "modules") `
    -DestinationDirectory $modulesDirectory `
    -SourceExtension ".ares" `
    -DestinationExtension ".dll" `
    -ManifestKey "modules"

Copy-VersionedFiles `
    -SourceDirectory (Join-Path $packagePath "lang") `
    -DestinationDirectory $languagesDirectory `
    -SourceExtension ".json" `
    -DestinationExtension ".json" `
    -ManifestKey "lang"

Copy-VersionedFiles `
    -SourceDirectory (Join-Path $packagePath "szablony") `
    -DestinationDirectory $templatesDirectory `
    -SourceExtension ".js" `
    -DestinationExtension ".js" `
    -ManifestKey "szablony"

Write-Host "Created update feed at $destinationPath (version $Version)"
