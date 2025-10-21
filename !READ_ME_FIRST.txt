# ⚠️ UNITY VERSION FIX - READ THIS FIRST!

## 🔴 PROBLEM
You opened the project with **Unity 6.2**, but AgroVR needs **Unity 2021.3 LTS**.

Unity 6 has breaking changes that prevent the project from running correctly.

---

## ✅ SIMPLE FIX (3 Steps)

### **Step 1: Run the Cleanup Script**

1. Open this folder in File Explorer
2. Right-click on **`FIX_UNITY_VERSION.ps1`**
3. Select **"Run with PowerShell"**
4. Follow the prompts (press Enter for defaults)
5. Script will clean Unity 6 cache

### **Step 2: Install Unity 2021**

#### Option A: Quick Install
1. Click this link: https://unity.com/releases/editor/archive
2. Select **"Unity 2021.X"** from dropdown
3. Find **Unity 2021.3.44f1** (or latest 2021.3.x)
4. Click **"Unity Hub"** button (installs via Hub)

#### Option B: Via Unity Hub
1. Open **Unity Hub**
2. Click **"Installs"** tab
3. Click **"Install Editor"**
4. Look for **Unity 2021.3 LTS**
5. Select these modules:
   - ✅ Visual Studio
   - ✅ Windows Build Support
   - ✅ Documentation
   - ✅ Android Build Support (for VR)

### **Step 3: Open Project**

1. In Unity Hub, go to **"Projects"** tab
2. Click on **"AgroVR"**
3. If asked which version, choose **"Unity 2021.3.44f1"**
4. Wait 5-10 minutes for first-time import
5. ✅ **Done!** Project should now work

---

## ⏰ Time Required
- Running cleanup script: **2 minutes**
- Installing Unity 2021: **20-30 minutes**
- First project import: **5-10 minutes**
- **Total: ~40 minutes**

---

## 🆘 Still Having Issues?

### Issue: "Unity 2021 not in the list"
**Fix**: You need to install it first (see Step 2 above)

### Issue: Script won't run
**Fix**: 
1. Open PowerShell as Administrator
2. Run: `Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser`
3. Type `Y` and press Enter
4. Try running the script again

### Issue: Errors after opening in Unity 2021
**Fix**:
1. Wait for "Compilation complete" message (bottom-right)
2. Menu: `Assets` → `Reimport All`
3. Wait 5 minutes

---

## 📖 Detailed Guide
See **`UNITY_SETUP_FIX.md`** for the complete detailed guide.

---

**Quick Summary**: 
- ❌ Unity 6.2 = Won't work
- ✅ Unity 2021.3 = Will work perfectly

**You can have both versions installed** - they don't conflict with each other!
