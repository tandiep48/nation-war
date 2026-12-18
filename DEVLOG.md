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

## 2026-12-19
- Did: Finished M0 (repo on GitHub, C# solution, F5 prints). Finished the first-2D-game tutorial. Built M2: `Region` scene (Area2D + Polygon2D + CollisionPolygon2D), 5 hex regions in `Main.tscn`, hover and selected highlight, `Map.cs` tracks the selected region, CanvasLayer label shows its name.
- Learned / problems: Use the Area2D's own `InputEvent` signal, not `_Input`, or every region reacts to every click. Signal handler parameter types must match exactly (`long shapeIdx`, not `int`). Custom signals use `[Signal] delegate ... EventHandler` and `EmitSignal(SignalName.X, this)`. Region emits, Map listens, so regions don't know about each other. Hover/selected colors need `_isHovered` and `_isSelected` flags plus one `UpdateColor()`.
- Next: M3. Decide how `Province` refers to its owner and neighbors (ids vs object references). Create plain-C# `Province` and `Faction` (no Godot types), then `GameState` autoload. Try one `Resource` and one Autoload to close the last M1 item. Also move the bottom-left region fully inside the 1152x648 window.

## 2026-11-23
- Did: Installed .NET SDK and Godot 4.7.2 (.NET/mono build). Replaced Flatpak VS Code with the RPM build. Installed C# extension, IntelliSense works (`GD.` autocompletes). "Hello from C#" prints from a test project.
- Learned / problems: Flatpak VS Code could not find the host `dotnet`, so the C# language server failed. The RPM version fixed it. "C# Tools for Godot" needs the `ms-vscode.mono-debug` extension installed first.
- Next: Create a clean game project, `git init`, copy these two files into it, then start M1 (official "Your first 2D game" tutorial in a scratch project).
