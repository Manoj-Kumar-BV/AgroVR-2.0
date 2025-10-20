# Security Policy

## Supported Versions

AgroVR is currently in active development. The following versions receive security updates:

| Version | Supported          |
| ------- | ------------------ |
| 2.0.x   | :white_check_mark: |
| 1.0.x   | :x:                |

## Security Considerations

### Project Scope

AgroVR is an **educational and research platform** designed for:
- Academic learning (Parallel Architecture & Computer Graphics courses)
- Research simulations (sustainable agriculture)
- Local execution (Unity Editor or standalone builds)

### Data Privacy

**No Data Collection:**
- AgroVR does NOT collect any user data
- No telemetry or analytics sent to external servers
- No network connections required
- All data stays on your local machine

**Local Data Storage:**
- CSV exports saved locally only (`AppData/LocalLow/`)
- No cloud synchronization
- User controls all data

### Compute Shader Security

**GPU Code Execution:**
- Compute shaders run in sandboxed GPU environment
- No access to system resources beyond allocated buffers
- Memory bounds checked automatically by Unity
- No arbitrary code execution possible

**Buffer Safety:**
- All ComputeBuffer sizes validated
- Bounds checking in shader code
- No buffer overflows possible
- Automatic cleanup on dispose

### VR Privacy

**Camera/Tracking:**
- Oculus Quest tracking data stays on device
- No recording or transmission of VR data
- User controls all VR permissions

**External Assets:**
- All 3D models and assets included locally
- No runtime downloads
- No external dependencies beyond Unity packages

## Reporting a Vulnerability

### What to Report

Please report security issues if you discover:
- **Critical**: System crashes, memory corruption, privilege escalation
- **High**: Buffer overflows, injection vulnerabilities, data leaks
- **Medium**: Input validation issues, denial of service
- **Low**: Configuration weaknesses, best practice violations

### What NOT to Report

These are expected behavior, not vulnerabilities:
- Performance issues (use GitHub Issues for bugs)
- Feature requests (use GitHub Issues)
- Unity Engine vulnerabilities (report to Unity Technologies)
- Third-party asset issues (report to asset creators)

### How to Report

**For security issues:**

1. **DO NOT** open a public GitHub Issue
2. **Email** us at: `security@agrovr.yourdomain.com`
3. **Include:**
   - Description of the vulnerability
   - Steps to reproduce
   - Potential impact
   - Suggested fix (if any)
   - Your contact information

**Response Time:**
- Initial response: Within 48 hours
- Status update: Within 7 days
- Fix timeline: Depends on severity

### Disclosure Policy

**Responsible Disclosure:**
- We follow a 90-day disclosure policy
- Security fixes released ASAP
- Public disclosure after fix is available
- Credit given to reporter (if desired)

**Process:**
1. You report the issue privately
2. We confirm and investigate (7 days)
3. We develop and test a fix (14-30 days)
4. We release patched version
5. We publish security advisory
6. Public disclosure (with your credit)

## Security Best Practices

### For Users

**Safe Usage:**
- ✅ Download from official GitHub repository only
- ✅ Verify Unity project integrity before opening
- ✅ Use official Unity versions (2021.1.0f1+)
- ✅ Keep GPU drivers updated
- ✅ Run in sandboxed Unity Editor environment

**Avoid:**
- ❌ Downloading from unofficial sources
- ❌ Running modified compute shaders from untrusted sources
- ❌ Sharing project files with unknown parties
- ❌ Running on outdated/vulnerable systems

### For Developers/Contributors

**Code Security:**
- Validate all user inputs
- Check buffer bounds before GPU dispatches
- Dispose ComputeBuffers properly
- Use try-catch for GPU operations
- Test edge cases (0 crops, max crops, invalid data)

**Review Checklist:**
```csharp
// ✅ Good - Bounds checking
if (cropCount > 0 && cropCount <= MAX_CROPS) {
    computeShader.Dispatch(kernel, threadGroups, 1, 1);
}

// ✅ Good - Proper disposal
void OnDestroy() {
    cropBuffer?.Release();
}

// ❌ Bad - No validation
computeShader.Dispatch(kernel, userInput, 1, 1); // Dangerous!
```

**GPU Safety:**
- Always validate thread group counts
- Check shader compilation success
- Handle GPU device loss gracefully
- Limit buffer sizes to reasonable values

### Dependency Security

**Unity Packages:**
- We use only official Unity packages
- Versions locked in `Packages/packages-lock.json`
- Regularly updated for security patches

**Third-Party Assets:**
- All assets from verified sources (Unity Asset Store, Oculus)
- Licenses reviewed and compliant
- No arbitrary code in assets

## Known Limitations

### Not Security Issues

**Performance:**
- GPU may hang on extremely large dispatch sizes (10M+ threads)
- Solution: We limit to safe defaults (10K crops max)

**Compatibility:**
- Older GPUs may not support compute shaders
- Solution: Check GPU capabilities at runtime

**VR:**
- Oculus SDK handles its own security
- Solution: Use official Oculus Integration package

## Security Updates

### Notification Channels

Stay informed about security updates:
- **GitHub Releases**: Watch repository for releases
- **Security Advisories**: GitHub Security tab
- **Changelog**: Check CHANGELOG.md for security notes

### Update Policy

**Critical**: Released within 48 hours  
**High**: Released within 7 days  
**Medium**: Released in next minor version  
**Low**: Released in next major version  

## Compliance

### Educational Use

AgroVR is designed for **educational purposes** and complies with:
- Academic integrity standards
- Open source licensing (MIT)
- Unity Terms of Service
- Oculus SDK License Agreement

### Data Protection

**GDPR Compliance:**
- No personal data collected = No GDPR requirements
- Local-only operation
- User controls all data

**FERPA Compliance (Education):**
- No student data stored or transmitted
- Suitable for classroom use
- Instructor controls all data

## Contact

**Security Team:**
- Email: security@agrovr.yourdomain.com
- GitHub: @AgroVR-Security
- Response time: 48 hours

**General Support:**
- GitHub Issues: For bugs and features
- GitHub Discussions: For questions
- Email: agrovr@yourdomain.com

---

## Acknowledgments

We thank the security research community for responsible disclosure and making AgroVR safer for everyone.

**Security Researchers:**
- Your name here (if you report an issue!)

---

**Last Updated**: October 20, 2025  
**Version**: 2.0.0

*Security is a priority. Thank you for helping us keep AgroVR safe!* 🔒🌾
