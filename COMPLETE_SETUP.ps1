# ============================================================================
# AgroVR Final Setup - Copy Documentation and Complete Project
# ============================================================================

Write-Host ""
Write-Host "============================================" -ForegroundColor Cyan
Write-Host "  AgroVR Final Setup Script" -ForegroundColor Cyan
Write-Host "============================================" -ForegroundColor Cyan
Write-Host ""

$oldProject = "C:\Users\manoj\OneDrive\Documents\ProjectNurture"
$newProject = "C:\Users\manoj\OneDrive\Documents\AgroVR"

# Step 1: Copy Documentation
Write-Host "Step 1: Copying Documentation..." -ForegroundColor Yellow

$docFiles = @(
    "AGROVR_SETUP_GUIDE.md",
    "QUICK_REFERENCE.md",
    "IMPLEMENTATION_COMPLETE.md",
    "LICENSE",
    "CONTRIBUTING.md",
    "CODE_OF_CONDUCT.md",
    "CHANGELOG.md",
    "SECURITY.md",
    "CITATION.cff"
)

foreach ($file in $docFiles) {
    if (Test-Path "$oldProject\$file") {
        Copy-Item "$oldProject\$file" -Destination "$newProject\" -Force
        Write-Host "  ✓ Copied $file" -ForegroundColor Green
    }
}

# Step 2: Copy GitHub Templates
Write-Host ""
Write-Host "Step 2: Copying GitHub Templates..." -ForegroundColor Yellow

if (Test-Path "$oldProject\.github") {
    Copy-Item "$oldProject\.github\*" -Destination "$newProject\.github\" -Recurse -Force
    Write-Host "  ✓ Copied GitHub templates" -ForegroundColor Green
}

# Step 3: Create Documentation folder files
Write-Host ""
Write-Host "Step 3: Setting up Documentation folder..." -ForegroundColor Yellow

# Copy setup guide to Documentation
if (Test-Path "$oldProject\AGROVR_SETUP_GUIDE.md") {
    Copy-Item "$oldProject\AGROVR_SETUP_GUIDE.md" `
              -Destination "$newProject\Documentation\SETUP_GUIDE.md" -Force
    Write-Host "  ✓ Created Documentation/SETUP_GUIDE.md" -ForegroundColor Green
}

# Copy quick reference to Documentation
if (Test-Path "$oldProject\QUICK_REFERENCE.md") {
    Copy-Item "$oldProject\QUICK_REFERENCE.md" `
              -Destination "$newProject\Documentation\QUICK_REFERENCE.md" -Force
    Write-Host "  ✓ Created Documentation/QUICK_REFERENCE.md" -ForegroundColor Green
}

# Step 4: Verify Structure
Write-Host ""
Write-Host "Step 4: Verifying Project Structure..." -ForegroundColor Yellow

$requiredFiles = @(
    "README.md",
    "LICENSE",
    ".gitignore",
    "Assets\ComputeShaders\CropGrowthSimulation.compute",
    "Assets\ComputeShaders\SoilMoistureSimulation.compute",
    "Assets\ComputeShaders\WeatherParticleSystem.compute",
    "Packages\manifest.json"
)

$allPresent = $true
foreach ($file in $requiredFiles) {
    if (Test-Path "$newProject\$file") {
        Write-Host "  ✓ $file" -ForegroundColor Green
    } else {
        Write-Host "  ✗ $file MISSING" -ForegroundColor Red
        $allPresent = $false
    }
}

# Final Status
Write-Host ""
Write-Host "============================================" -ForegroundColor Cyan
if ($allPresent) {
    Write-Host "  ✅ PROJECT COMPLETE!" -ForegroundColor Green
} else {
    Write-Host "  ⚠ Some files missing - check above" -ForegroundColor Yellow
}
Write-Host "============================================" -ForegroundColor Cyan
Write-Host ""

# Next Steps
Write-Host "📋 NEXT STEPS:" -ForegroundColor Yellow
Write-Host ""
Write-Host "1. REVIEW PROJECT" -ForegroundColor White
Write-Host "   Location: $newProject" -ForegroundColor Gray
Write-Host "   Files: README.md, START_HERE.md" -ForegroundColor Gray
Write-Host ""
Write-Host "2. PUSH TO GITHUB" -ForegroundColor White
Write-Host "   cd `"$newProject`"" -ForegroundColor Gray
Write-Host "   git init" -ForegroundColor Gray
Write-Host "   git add ." -ForegroundColor Gray
Write-Host "   git commit -m `"Initial commit - AgroVR Project`"" -ForegroundColor Gray
Write-Host "   git remote add origin https://github.com/Manoj-Kumar-BV/AgroVR.git" -ForegroundColor Gray
Write-Host "   git push -u origin main" -ForegroundColor Gray
Write-Host ""
Write-Host "3. OPEN IN UNITY (Optional)" -ForegroundColor White
Write-Host "   Open Unity Hub → Add → Select AgroVR folder" -ForegroundColor Gray
Write-Host ""
Write-Host "✨ Your project is ready!" -ForegroundColor Green
Write-Host ""
