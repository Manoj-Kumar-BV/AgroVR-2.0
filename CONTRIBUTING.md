# Contributing to AgroVR

Thank you for your interest in contributing to AgroVR: Sustainable Smart Farming and Climate-Resilient Crop Simulation! We welcome contributions from developers, researchers, educators, and sustainability enthusiasts.

## 📋 Table of Contents

- [Code of Conduct](#code-of-conduct)
- [How Can I Contribute?](#how-can-i-contribute)
- [Development Setup](#development-setup)
- [Coding Standards](#coding-standards)
- [Pull Request Process](#pull-request-process)
- [Testing Guidelines](#testing-guidelines)
- [Documentation Guidelines](#documentation-guidelines)

---

## 📜 Code of Conduct

### Our Pledge

We are committed to providing a welcoming and inspiring community for all. We pledge to make participation in our project a harassment-free experience for everyone.

### Expected Behavior

- Use welcoming and inclusive language
- Be respectful of differing viewpoints
- Accept constructive criticism gracefully
- Focus on what is best for the community
- Show empathy towards others

### Unacceptable Behavior

- Harassment, trolling, or discriminatory comments
- Publishing others' private information
- Other conduct which could reasonably be considered inappropriate

---

## 🤝 How Can I Contribute?

### 🐛 Reporting Bugs

Before creating bug reports, please check existing issues. When creating a bug report, include:

- **Clear Title**: Descriptive summary of the issue
- **Steps to Reproduce**: Numbered list of steps
- **Expected Behavior**: What should happen
- **Actual Behavior**: What actually happens
- **Environment**: Unity version, GPU model, OS
- **Screenshots**: If applicable
- **Error Logs**: Console output or crash reports

**Bug Report Template**:
```markdown
**Description**: Brief description of the bug

**Steps to Reproduce**:
1. Open AgroVR scene
2. Click '...'
3. Observe error

**Expected**: Should do X
**Actual**: Does Y instead

**Environment**:
- Unity: 2021.1.0f1
- GPU: RTX 3060
- OS: Windows 11

**Screenshots**: [Attach here]
```

### 💡 Suggesting Enhancements

Enhancement suggestions are welcome! Include:

- **Use Case**: Why is this enhancement needed?
- **Proposed Solution**: How should it work?
- **Alternatives Considered**: Other approaches
- **SDG Alignment**: How does it support sustainability?

### 🌱 Adding New Features

Priority areas for contribution:

1. **New Crop Types**
   - Wheat, corn, rice, vegetables
   - Different growth models
   - Season-specific varieties

2. **Enhanced Simulations**
   - Pest and disease systems
   - Pollination mechanics
   - Crop rotation benefits

3. **Graphics Improvements**
   - Ray tracing support
   - Advanced weather effects
   - Seasonal visual changes

4. **Analytics & Data**
   - Machine learning predictions
   - Historical data analysis
   - Real-world API integration

5. **Educational Content**
   - Tutorial systems
   - In-app learning modules
   - Quiz systems

### 📚 Documentation

Documentation improvements are highly valued:

- Clarify existing guides
- Add code comments
- Create video tutorials
- Translate to other languages
- Add example scenarios

---

## 🛠️ Development Setup

### Prerequisites

1. **Unity Hub**: Install Unity Hub
2. **Unity 2021.1.0f1**: Install exact version
3. **Git**: Install Git for version control
4. **IDE**: Visual Studio 2019+ or Rider
5. **GPU**: DirectX 11+ compatible graphics card

### Setup Steps

```bash
# 1. Fork the repository on GitHub

# 2. Clone your fork
git clone https://github.com/YOUR_USERNAME/AgroVR.git
cd AgroVR

# 3. Add upstream remote
git remote add upstream https://github.com/ORIGINAL_OWNER/AgroVR.git

# 4. Open in Unity
# Unity Hub → Open → Select AgroVR folder
# Wait for package imports (5-10 minutes)

# 5. Create a development branch
git checkout -b feature/your-feature-name
```

### Project Structure

```
AgroVR/
├── Assets/
│   ├── ComputeShaders/       # GPU compute shaders (HLSL)
│   ├── Scripts/AgroVR/        # C# core systems
│   ├── Shaders/               # Graphics shaders
│   ├── Scenes/                # Unity scenes
│   └── Prefabs/               # Reusable GameObjects
├── Documentation/
├── .gitignore
└── README.md
```

---

## 💻 Coding Standards

### C# Style Guide

Follow Unity's C# coding conventions:

```csharp
// Class names: PascalCase
public class GPUCropGrowthManager : MonoBehaviour
{
    // Public fields: PascalCase
    public ComputeShader CropSimulationShader;
    public int MaxCropCount = 1000;
    
    // Private fields: camelCase with underscore
    private ComputeBuffer _cropDataBuffer;
    private int _kernelIndex;
    
    // Constants: ALL_CAPS
    private const int THREAD_GROUP_SIZE = 128;
    
    // Methods: PascalCase with descriptive names
    private void InitializeComputeShader()
    {
        // Implementation
    }
    
    // Use XML comments for public APIs
    /// <summary>
    /// Updates crop growth on GPU using parallel computation
    /// </summary>
    /// <param name="deltaTime">Time elapsed since last update</param>
    public void UpdateGrowthOnGPU(float deltaTime)
    {
        // Implementation
    }
}
```

### HLSL/Compute Shader Style

```hlsl
// Kernel names: PascalCase
#pragma kernel UpdateCropGrowth

// Structs: PascalCase
struct CropData
{
    float3 position;
    float growthStage;
    float health;
};

// Buffers: PascalCase
RWStructuredBuffer<CropData> crops;

// Thread groups: Use powers of 2
[numthreads(128, 1, 1)]
void UpdateCropGrowth(uint3 id : SV_DispatchThreadID)
{
    // Implementation
}
```

### Best Practices

1. **Comments**: Explain why, not what
2. **Magic Numbers**: Use named constants
3. **Error Handling**: Check for null/bounds
4. **Performance**: Profile before optimizing
5. **Memory**: Dispose buffers properly
6. **VR**: Test in headset, maintain 90 FPS

---

## 🔄 Pull Request Process

### Before Submitting

- [ ] Code follows style guidelines
- [ ] All tests pass
- [ ] Documentation updated
- [ ] Comments added for complex logic
- [ ] Performance tested (FPS check)
- [ ] Tested in VR (if VR-related)
- [ ] No merge conflicts with main branch

### PR Template

```markdown
## Description
Brief description of changes

## Type of Change
- [ ] Bug fix
- [ ] New feature
- [ ] Documentation update
- [ ] Performance improvement
- [ ] Code refactoring

## Testing
How was this tested?
- [ ] Unity Editor
- [ ] VR Headset
- [ ] Performance profiling

## SDG Impact
How does this support SDG 2/6/13?

## Screenshots
[If applicable]

## Checklist
- [ ] Code follows style guide
- [ ] Comments added
- [ ] Documentation updated
- [ ] Tests pass
- [ ] Performance maintained
```

### Review Process

1. **Automated Checks**: CI/CD runs automatically
2. **Code Review**: Maintainer reviews code
3. **Testing**: Test build created
4. **Discussion**: Address feedback
5. **Merge**: Approved PRs merged to main

### After Merge

- Your contribution will be credited
- Changes included in next release
- Mentioned in changelog

---

## 🧪 Testing Guidelines

### Manual Testing

```csharp
// Test checklist before PR
1. Open Unity scene
2. Press Play
3. Verify FPS > 60 (Editor) / 90 (VR)
4. Test all controls (W, F, 1-5, R, T, Y)
5. Check console for errors
6. Verify SDG metrics update
7. Test data export (E key)
8. Check memory usage (Profiler)
9. Test in VR headset (if available)
10. Verify on different GPU (if possible)
```

### Performance Testing

```csharp
// Use Unity Profiler
Window → Analysis → Profiler

// Check these metrics:
- CPU: < 11ms per frame (90 FPS)
- GPU: < 11ms per frame
- Memory: < 1GB GPU memory
- GC Alloc: < 1MB per frame

// Profile specific systems:
- Crop simulation: < 2ms
- Soil moisture: < 1ms
- Weather particles: < 2ms
```

### Unit Testing (Future)

We plan to add unit tests. Framework TBD.

---

## 📖 Documentation Guidelines

### Code Documentation

```csharp
/// <summary>
/// Brief description of class purpose
/// </summary>
/// <remarks>
/// Detailed explanation if needed.
/// Usage example:
/// <code>
/// var manager = gameObject.AddComponent<GPUCropGrowthManager>();
/// manager.MaxCropCount = 1000;
/// </code>
/// </remarks>
public class GPUCropGrowthManager : MonoBehaviour
{
    /// <summary>
    /// Updates crop growth using GPU parallel processing
    /// </summary>
    /// <param name="deltaTime">Time since last update in seconds</param>
    /// <returns>Number of crops updated</returns>
    public int UpdateGrowthOnGPU(float deltaTime)
    {
        // Implementation
    }
}
```

### Markdown Documentation

- Use clear headings (H1 for title, H2 for sections)
- Include code examples with syntax highlighting
- Add screenshots for visual features
- Link related documentation
- Keep language simple and clear

### Commit Messages

```bash
# Format: <type>(<scope>): <subject>

# Types:
feat: New feature
fix: Bug fix
docs: Documentation only
style: Formatting changes
refactor: Code restructuring
perf: Performance improvement
test: Adding tests

# Examples:
feat(crops): Add wheat crop type with winter variant
fix(soil): Correct moisture diffusion boundary conditions
docs(readme): Update installation instructions for Unity 2022
perf(gpu): Optimize thread group size for RTX 40 series
```

---

## 🎯 Priority Areas

### High Priority

1. **Stability**: Fix crashes and errors
2. **Performance**: Maintain 90 FPS in VR
3. **Documentation**: Clear setup guides
4. **SDG Alignment**: Enhance sustainability features

### Medium Priority

1. **New Crops**: Add variety
2. **Enhanced Graphics**: Improve visuals
3. **Analytics**: Better data insights
4. **Tutorials**: In-app learning

### Low Priority

1. **Multiplayer**: Collaborative farming
2. **Mobile VR**: Quest 3 optimization
3. **Marketplace**: Virtual economy

---

## 📞 Getting Help

### Questions?

- **GitHub Discussions**: Ask questions
- **Issues**: Report bugs
- **Discord**: Join community (TBD)
- **Email**: agrovr@yourdomain.com

### Resources

- [Unity Documentation](https://docs.unity3d.com/)
- [Compute Shader Guide](https://docs.unity3d.com/Manual/class-ComputeShader.html)
- [Oculus Developer Docs](https://developer.oculus.com/)
- [UN SDGs](https://sdgs.un.org/)

---

## 🏆 Recognition

Contributors will be:
- Listed in CONTRIBUTORS.md
- Mentioned in release notes
- Credited in About section
- Eligible for maintainer role (active contributors)

---

## 📜 License

By contributing, you agree that your contributions will be licensed under the MIT License.

---

**Thank you for making AgroVR better! 🌾**

Together we're building technology for sustainable agriculture and food security.

[⬆ Back to Top](#contributing-to-agrovr)
