# DEVLOG

One entry per session, newest at the top. Keep each entry short.
Always finish with a **Next:** line so the next session can start immediately.

Template:
```
## YYYY-MM-DD
- Did: ...
- Learned / problems: ...
- Next: ...
```

---

## 2026-11-23
- Did: Installed .NET SDK and Godot 4.7.2 (.NET/mono build). Replaced Flatpak VS Code with the RPM build. Installed C# extension, IntelliSense works (`GD.` autocompletes). "Hello from C#" prints from a test project.
- Learned / problems: Flatpak VS Code could not find the host `dotnet`, so the C# language server failed. The RPM version fixed it. "C# Tools for Godot" needs the `ms-vscode.mono-debug` extension installed first.
- Next: Create a clean game project, `git init`, copy these two files into it, then start M1 (official "Your first 2D game" tutorial in a scratch project).
