<#
.SYNOPSIS
    Build and deploy FightingTogetherRelationship to the Bannerlord Modules folder.
.DESCRIPTION
    Builds the project and copies the module descriptor, ModuleData files, and built DLLs.
.PARAMETER GameFolder
    Path to the Bannerlord installation.
.PARAMETER Configuration
    Build configuration. Default: Release.
#>
param(
    [string]$GameFolder = "C:\Games\steamapps\common\Mount & Blade II Bannerlord",
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"

$ModuleName = "FightingTogetherRelationship"
$ProjectPath = "src\FightingTogetherRelationship\FightingTogetherRelationship.csproj"
$BuildOutput = "src\FightingTogetherRelationship\bin\$Configuration\net472"
$TargetModuleDir = Join-Path $GameFolder "Modules\$ModuleName"
$TargetBinDir = Join-Path $TargetModuleDir "bin\Win64_Shipping_Client"
$TargetModuleDataDir = Join-Path $TargetModuleDir "ModuleData"

Write-Host "=== Building $ModuleName ===" -ForegroundColor Cyan

dotnet build $ProjectPath -c $Configuration -p:GameFolder="$GameFolder"

if ($LASTEXITCODE -ne 0) {
    Write-Error "Build failed."
    exit 1
}

Write-Host "=== Deploying to $TargetModuleDir ===" -ForegroundColor Cyan

New-Item -ItemType Directory -Path $TargetBinDir -Force | Out-Null
New-Item -ItemType Directory -Path $TargetModuleDataDir -Force | Out-Null

Copy-Item "Module\SubModule.xml" -Destination $TargetModuleDir -Force
Copy-Item "Module\ModuleData\*" -Destination $TargetModuleDataDir -Recurse -Force

Get-ChildItem "$BuildOutput\*.dll" | ForEach-Object {
    Copy-Item $_.FullName -Destination $TargetBinDir -Force
}

Write-Host "=== Done! ===" -ForegroundColor Green
Write-Host "Module deployed to: $TargetModuleDir"
