[CmdletBinding()]
param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",

    [string]$Runtime = "win-x64",

    [string]$Version = "nightly",

    [string]$BuildVersion = "",

    [string]$OutputDirectory = "dist"
)

$ErrorActionPreference = "Stop"
$ProgressPreference = "SilentlyContinue"

$repoRoot = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
Set-Location $repoRoot

$Version = ($Version -replace "[^A-Za-z0-9._-]", "-").Trim("-")
if ([string]::IsNullOrWhiteSpace($Version)) {
    $Version = "nightly"
}

if (![string]::IsNullOrWhiteSpace($BuildVersion) -and $BuildVersion -notmatch "^\d+(\.\d+)+$") {
    throw "BuildVersion must be a numeric dotted version, for example 0.2.6.1.42."
}

$output = Join-Path $repoRoot $OutputDirectory
$workOutput = Join-Path $output ".build"
$libraryOutput = Join-Path $workOutput "library"
$packageName = "Project_Ares-$Version-$Runtime"
$packageDirectory = Join-Path $output $packageName
$archivePath = Join-Path $output "$packageName.zip"

Write-Host "Building Project Ares $Version ($Configuration, $Runtime)"

if (Test-Path $output) {
    Remove-Item $output -Recurse -Force
}
New-Item -ItemType Directory -Path $output -Force | Out-Null
New-Item -ItemType Directory -Path $workOutput -Force | Out-Null
New-Item -ItemType Directory -Path $packageDirectory -Force | Out-Null

dotnet restore Ares.sln
if ($LASTEXITCODE -ne 0) { throw "Restore failed." }

dotnet build Ares.sln -c $Configuration --no-restore
if ($LASTEXITCODE -ne 0) { throw "Solution build failed." }

dotnet publish Ares_Launcher/Ares_Launcher.csproj -c $Configuration -r $Runtime --self-contained false `
    -p:PublishSingleFile=true `
    -o $packageDirectory
if ($LASTEXITCODE -ne 0) { throw "Launcher publish failed." }

Get-ChildItem $packageDirectory -Filter "*.pdb" -File | Remove-Item -Force

$libraryBuild = @(
    "build",
    "Ares/Ares.csproj",
    "-c", $Configuration,
    "-p:AresLib=true",
    "-p:CopyLocalLockFileAssemblies=true",
    "-o", $libraryOutput
)

if (![string]::IsNullOrWhiteSpace($BuildVersion)) {
    $libraryBuild += "-p:InformationalVersion=$BuildVersion"
}

dotnet @libraryBuild
if ($LASTEXITCODE -ne 0) { throw "Library build failed." }

$libraryPath = Join-Path $libraryOutput "Ares_lib.dll"
if (!(Test-Path $libraryPath)) {
    throw "Ares_lib.dll was not produced at $libraryPath."
}

Get-ChildItem $libraryOutput -Filter "*.dll" -File | Copy-Item -Destination $packageDirectory -Force
Remove-Item $workOutput -Recurse -Force

$dataFiles = @(
    "config.json",
    "instaled.txt",
    "meta.txt",
    "Ares.vbs",
    "license.html",
    "logo.ico",
    "logo64.ico"
)

foreach ($file in $dataFiles) {
    $source = Join-Path "Ares" $file
    if (Test-Path $source) {
        Copy-Item $source $packageDirectory -Force
    }
}

foreach ($directory in @("lang", "logo", "szablony", "js")) {
    $source = Join-Path "Ares" $directory
    if (Test-Path $source) {
        Copy-Item $source $packageDirectory -Recurse -Force
    }
}

$currentLanguage = Join-Path $packageDirectory "lang\cur_lang.txt"
if (Test-Path $currentLanguage) {
    Remove-Item $currentLanguage -Force
}

$developerMarker = Join-Path $packageDirectory "mod.txt"
if (Test-Path $developerMarker) {
    Remove-Item $developerMarker -Force
}

$launcherPath = Join-Path $packageDirectory "Ares_Launcher.exe"
if (!(Test-Path $launcherPath)) {
    throw "Ares_Launcher.exe was not produced at $launcherPath."
}

$modulesDirectory = Join-Path $packageDirectory "modules"
New-Item -ItemType Directory -Path $modulesDirectory -Force | Out-Null

$modules = @(
    @{ Name = "AMowi"; Path = "modules/AMowi/bin/$Configuration/net8.0-windows/win-x64/AMowi.dll" },
    @{ Name = "av"; Path = "modules/av/bin/$Configuration/net8.0-windows/win-x64/av.dll" },
    @{ Name = "kalkulator"; Path = "modules/kalkulator/bin/$Configuration/net8.0-windows/kalkulator.dll" },
    @{ Name = "kd"; Path = "modules/kd/bin/$Configuration/net8.0-windows/kd.dll" },
    @{ Name = "sysLiczbowe"; Path = "modules/sysLiczbowe/bin/$Configuration/net8.0-windows/sysLiczbowe.dll" },
    @{ Name = "parot"; Path = "modules/parot/bin/$Configuration/net8.0-windows/parot.dll" },
    @{ Name = "update"; Path = "modules/update/bin/$Configuration/net8.0-windows/update.dll" }
)

foreach ($module in $modules) {
    if (!(Test-Path $module.Path)) {
        throw "Module $($module.Name) was not produced at $($module.Path)."
    }

    Copy-Item $module.Path (Join-Path $modulesDirectory "$($module.Name)-0.3.0.ares") -Force
}

$moduleDependencies = @(
    "modules/AMowi/bin/$Configuration/net8.0-windows/win-x64/System.Speech.dll",
    "modules/av/bin/$Configuration/net8.0-windows/win-x64/System.Management.dll"
)

foreach ($dependency in $moduleDependencies) {
    if (Test-Path $dependency) {
        Copy-Item $dependency $modulesDirectory -Force
    }
}

Compress-Archive -Path (Join-Path $packageDirectory "*") -DestinationPath $archivePath -Force

Write-Host "Created $archivePath"
