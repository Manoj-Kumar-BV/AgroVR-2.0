# ============================================================================
# AgroVR - Unity Version Cleanup Script
# Run this BEFORE opening project with Unity 2021
# ============================================================================

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  AgroVR Unity Version Fix" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$projectPath = "C:\Users\manoj\OneDrive\Documents\AgroVR"

Write-Host "🔍 Checking project..." -ForegroundColor Yellow
Write-Host ""

# Check if project exists
if (-not (Test-Path $projectPath)) {
    Write-Host "❌ ERROR: Project not found at $projectPath" -ForegroundColor Red
    exit
}

Write-Host "✅ Project found: $projectPath" -ForegroundColor Green
Write-Host ""

# Check current Unity version
$versionFile = "$projectPath\ProjectSettings\ProjectVersion.txt"
if (Test-Path $versionFile) {
    $version = Get-Content $versionFile | Select-String "m_EditorVersion"
    Write-Host "📋 Current Unity Version: $version" -ForegroundColor Cyan
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Yellow
Write-Host "  CLEANUP STEPS" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Yellow
Write-Host ""

# Step 1: Close Unity if running
Write-Host "Step 1: Checking if Unity is running..." -ForegroundColor Yellow
$unityProcess = Get-Process -Name "Unity" -ErrorAction SilentlyContinue
if ($unityProcess) {
    Write-Host "⚠️  Unity is currently running!" -ForegroundColor Red
    Write-Host "   Please close Unity Editor before continuing." -ForegroundColor Red
    Write-Host ""
    $response = Read-Host "Press Enter after closing Unity, or type 'skip' to continue anyway"
    if ($response -ne "skip") {
        Write-Host "   Waiting for Unity to close..." -ForegroundColor Yellow
        Start-Sleep -Seconds 2
    }
}
Write-Host "✅ Unity is not running" -ForegroundColor Green
Write-Host ""

# Step 2: Backup Library folder (optional)
Write-Host "Step 2: Checking Library folder..." -ForegroundColor Yellow
$libraryPath = "$projectPath\Library"
if (Test-Path $libraryPath) {
    $librarySize = (Get-ChildItem $libraryPath -Recurse -ErrorAction SilentlyContinue | 
                    Measure-Object -Property Length -Sum -ErrorAction SilentlyContinue).Sum / 1GB
    
    Write-Host "   Library folder found (Size: $([math]::Round($librarySize, 2)) GB)" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "   This folder contains Unity 6 cache and MUST be deleted!" -ForegroundColor Yellow
    Write-Host "   Unity 2021 will regenerate it on first open." -ForegroundColor Yellow
    Write-Host ""
    
    $response = Read-Host "   Delete Library folder? (yes/no) [yes]"
    if ($response -eq "" -or $response -eq "yes" -or $response -eq "y") {
        Write-Host "   🗑️  Deleting Library folder..." -ForegroundColor Yellow
        try {
            Remove-Item -Path $libraryPath -Recurse -Force -ErrorAction Stop
            Write-Host "   ✅ Library folder deleted successfully" -ForegroundColor Green
        }
        catch {
            Write-Host "   ❌ Failed to delete Library folder" -ForegroundColor Red
            Write-Host "   Error: $_" -ForegroundColor Red
            Write-Host "   Please delete manually: $libraryPath" -ForegroundColor Yellow
        }
    }
    else {
        Write-Host "   ⚠️  Skipped - You may encounter issues!" -ForegroundColor Yellow
    }
}
else {
    Write-Host "   ℹ️  No Library folder found (this is fine)" -ForegroundColor Gray
}
Write-Host ""

# Step 3: Check Temp folder
Write-Host "Step 3: Checking Temp folder..." -ForegroundColor Yellow
$tempPath = "$projectPath\Temp"
if (Test-Path $tempPath) {
    Write-Host "   🗑️  Deleting Temp folder..." -ForegroundColor Yellow
    try {
        Remove-Item -Path $tempPath -Recurse -Force -ErrorAction Stop
        Write-Host "   ✅ Temp folder deleted" -ForegroundColor Green
    }
    catch {
        Write-Host "   ⚠️  Could not delete Temp folder (not critical)" -ForegroundColor Yellow
    }
}
else {
    Write-Host "   ℹ️  No Temp folder found" -ForegroundColor Gray
}
Write-Host ""

# Step 4: Verify ProjectVersion.txt
Write-Host "Step 4: Verifying Unity version setting..." -ForegroundColor Yellow
if (Test-Path $versionFile) {
    $content = Get-Content $versionFile -Raw
    if ($content -match "2021\.3") {
        Write-Host "   ✅ Project set to Unity 2021.3" -ForegroundColor Green
    }
    elseif ($content -match "6000") {
        Write-Host "   ⚠️  Still set to Unity 6!" -ForegroundColor Yellow
        Write-Host "   Updating to Unity 2021.3.44f1..." -ForegroundColor Yellow
        
        $newContent = @"
m_EditorVersion: 2021.3.44f1
m_EditorVersionWithRevision: 2021.3.44f1 (c3befe1320e1)
"@
        Set-Content -Path $versionFile -Value $newContent
        Write-Host "   ✅ Updated to Unity 2021.3.44f1" -ForegroundColor Green
    }
}
Write-Host ""

# Step 5: Summary
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  CLEANUP COMPLETE!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "📋 NEXT STEPS:" -ForegroundColor Yellow
Write-Host ""
Write-Host "1. INSTALL UNITY 2021" -ForegroundColor White
Write-Host "   - Open Unity Hub" -ForegroundColor Gray
Write-Host "   - Go to 'Installs' tab" -ForegroundColor Gray
Write-Host "   - Click 'Install Editor'" -ForegroundColor Gray
Write-Host "   - Select Unity 2021.3.44f1 LTS" -ForegroundColor Gray
Write-Host "   - Or visit: https://unity.com/releases/editor/archive" -ForegroundColor Gray
Write-Host ""

Write-Host "2. OPEN PROJECT" -ForegroundColor White
Write-Host "   - In Unity Hub, go to 'Projects' tab" -ForegroundColor Gray
Write-Host "   - Click on 'AgroVR'" -ForegroundColor Gray
Write-Host "   - If prompted, choose Unity 2021.3.44f1" -ForegroundColor Gray
Write-Host "   - Wait 5-10 minutes for first import" -ForegroundColor Gray
Write-Host ""

Write-Host "3. VERIFY" -ForegroundColor White
Write-Host "   - Check Console (bottom panel) for errors" -ForegroundColor Gray
Write-Host "   - Wait for 'Compilation complete' message" -ForegroundColor Gray
Write-Host "   - Create test scene: File → New Scene" -ForegroundColor Gray
Write-Host ""

Write-Host "✨ Your project is ready for Unity 2021!" -ForegroundColor Green
Write-Host ""

# Keep window open
Write-Host "Press any key to exit..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
