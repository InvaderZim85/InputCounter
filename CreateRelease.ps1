$ErrorActionPreference = "Stop"

function Test-FileExists {
    param(
        [Parameter(Mandatory)]
        [string] $FilePath
    )

    if ([string]::IsNullOrWhiteSpace($FilePath)) {
        return $false
    }

    return Test-Path -Path $FilePath -PathType Leaf
}

function Get-VersionNumber {
    param(
        [Parameter(Mandatory)]
        [string] $FilePath
    )

    if (-not (Test-FileExists $FilePath)) {
        Write-Warning "Can't determine current version number. Fallback to 1.0.0.0"
        return [Version]"1.0.0.0"
    }

    [xml]$doc = Get-Content -Path $FilePath
    $element = $doc.SelectSingleNode("//AssemblyVersion")

    if ($null -eq $element -or [string]::IsNullOrWhiteSpace($element.InnerText)) {
        Write-Warning "Can't determine current version number. Fallback to 1.0.0.0"
        return [Version]"1.0.0.0"
    }

    return [Version]$element.InnerText
}

function New-VersionNumber {
    param(
        [Version] $OldVersion
    )

    if ($null -eq $OldVersion) {
        $OldVersion = [Version]"1.0.0.0"
    }

    $year = [int](Get-Date -Format "yy")
    $dayOfYear = [int](Get-Date).DayOfYear
    $build = 0
    $minutesSinceMidnight = [int][System.Math]::Round((Get-Date).ToUniversalTime().TimeOfDay.TotalMinutes)

    Write-Host "Compare old and new version"

    if ($year -eq $OldVersion.Major -and $dayOfYear -eq $OldVersion.Minor) {
        $build = $OldVersion.Build + 1
    }

    return [Version]::new($year, $dayOfYear, $build, $minutesSinceMidnight)
}

# ===========================
# Main entry point
# ===========================

$projectFile = "src\InputCounter\InputCounter.csproj"
$solutionFile = "src\InputCounter.sln"
$dotnet = "C:\Program Files\dotnet\dotnet.exe"

$publishOutput = Join-Path $PSScriptRoot "artifacts\publish\InputCounter"

Write-Host "Start release build."
Write-Host " - Project file: $projectFile"
Write-Host " - Publish output: $publishOutput"

try {
    if (-not (Test-FileExists $projectFile)) {
        throw "The project file is not valid: $projectFile"
    }

    if (-not (Test-FileExists $dotnet)) {
        throw "dotnet executable was not found: $dotnet"
    }

    $resolvedProjectFile = (Resolve-Path -Path $projectFile).Path

    $oldVersion = Get-VersionNumber $resolvedProjectFile
    $newVersion = New-VersionNumber $oldVersion

    Write-Host "Use version $newVersion"

    if (Test-Path $publishOutput) {
        Write-Host "Clear output directory $publishOutput"
        Remove-Item -Path (Join-Path $publishOutput "*") -Recurse -Force -ErrorAction SilentlyContinue
    }
    else {
        New-Item -Path $publishOutput -ItemType Directory -Force | Out-Null
    }

    & $dotnet publish $resolvedProjectFile `
        --configuration Release `
        --framework net11.0-windows7.0 `
        --runtime win-x64 `
        --self-contained false `
        -p:PublishDir="$publishOutput" `
        -p:AssemblyVersion="$newVersion" `
        -p:FileVersion="$newVersion" `
        -p:Version="$newVersion" `
        -p:PublishSingleFile=true `
        -p:IncludeNativeLibrariesForSelfExtract=true `
        -p:DebugType=none `
        -p:DebugSymbols=false

    if ($LASTEXITCODE -ne 0) {
        throw "dotnet publish failed with exit code $LASTEXITCODE"
    }

    Write-Host "Release build completed successfully."
    exit 0
}
catch {
    Write-Error "An error has occurred during the process. Error: $_"
    exit 1
}
