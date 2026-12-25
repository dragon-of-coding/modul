param(
    [switch]$SkipWindows,
    [switch]$SkipAndroid
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$failures = New-Object System.Collections.Generic.List[string]

$dotnet = 'dotnet'
$dotnet9 = 'C:\Temp\gigatool\dotnet9\dotnet.exe'
if (Test-Path $dotnet9) { $dotnet = $dotnet9 }

$variants = Get-ChildItem -LiteralPath (Join-Path $root 'variants') -Directory | Sort-Object Name

if (-not $SkipWindows) {
    Write-Host '=== Windows builds ==='
    foreach ($variant in $variants) {
        $project = Get-ChildItem -LiteralPath $variant.FullName -Filter '*.csproj' | Select-Object -First 1
        if (-not $project) { continue }
        & $dotnet build $project.FullName -f net9.0-windows10.0.19041.0 --nologo -v:minimal
        if ($LASTEXITCODE -ne 0) { $failures.Add('windows: ' + $variant.Name) }
    }
}

if (-not $SkipAndroid) {
    Write-Host '=== Android builds ==='
    foreach ($variant in $variants) {
        $project = Get-ChildItem -LiteralPath $variant.FullName -Filter '*.csproj' | Select-Object -First 1
        if (-not $project) { continue }
        & $dotnet build $project.FullName -f net9.0-android --nologo -v:minimal
        if ($LASTEXITCODE -ne 0) { $failures.Add('android: ' + $variant.Name) }
    }
}

if ($failures.Count -gt 0) {
    Write-Host '=== FAILURES ==='
    $failures | ForEach-Object { Write-Host $_ }
    exit 1
}

Write-Host 'All builds passed.'
