# AgroVR Project Complete Setup Script
# This script copies all necessary files from ProjectNurture to create a clean AgroVR project

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  AgroVR Project Setup Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$source = "C:\Users\manoj\OneDrive\Documents\ProjectNurture"
$dest = "C:\Users\manoj\OneDrive\Documents\AgroVR"

# Copy C# Scripts
Write-Host "Copying C# Scripts..." -ForegroundColor Yellow
if (Test-Path "$source\ProjectNurture\Assets\Scripts\AgroVR") {
    Copy-Item "$source\ProjectNurture\Assets\Scripts\AgroVR\*" -Destination "$dest\Assets\Scripts\Core\" -Force
    Write-Host "✓ Scripts copied" -ForegroundColor Green
}

# Copy Shaders
Write-Host "Copying Shaders..." -ForegroundColor Yellow
if (Test-Path "$source\ProjectNurture\Assets\Shaders") {
    Copy-Item "$source\ProjectNurture\Assets\Shaders\*" -Destination "$dest\Assets\Shaders\" -Force
    Write-Host "✓ Shaders copied" -ForegroundColor Green
}

# Copy Project Settings (minimal required)
Write-Host "Setting up Project Settings..." -ForegroundColor Yellow
if (Test-Path "$source\ProjectSettings") {
    $settingsFiles = @(
        "ProjectVersion.txt",
        "ProjectSettings.asset",
        "QualitySettings.asset",
        "TagManager.asset",
        "TimeManager.asset"
    )
    
    foreach ($file in $settingsFiles) {
        if (Test-Path "$source\ProjectSettings\$file") {
            Copy-Item "$source\ProjectSettings\$file" -Destination "$dest\ProjectSettings\" -Force
        }
    }
    Write-Host "✓ Project settings configured" -ForegroundColor Green
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Setup Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "1. Open Unity Hub" -ForegroundColor White
Write-Host "2. Click 'Open' and select: $dest" -ForegroundColor White
Write-Host "3. Unity will import packages (5-10 minutes)" -ForegroundColor White
Write-Host "4. See Documentation/SETUP_GUIDE.md for configuration" -ForegroundColor White
Write-Host ""
