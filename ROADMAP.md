# ROADMAP

Turn-based, single-player war and state management game (original setting).
Painted 2D map, clickable regions, auto-resolved battles.
Engine: Godot 4 (.NET) · Language: C# · Editor: VS Code · Targets: Windows, Linux

## How to use this file
- Work on **one milestone at a time**. Don't start the next until the current one's "Done when" is true.
- Each task should fit in a short session (30–90 min). If it doesn't, split it.
- At the end of every session: tick boxes, commit, and add a line to `DEVLOG.md` with a "Next:" note.

## Guiding rules
- Game rules live in **plain C# classes** (no Godot types). Godot nodes only display state and forward input.
- Placeholder art first. Real art last.
- Cut scope before cutting quality. Out-of-scope ideas go in the Parking Lot.

---

## M0 · Setup
- [x] Install .NET SDK and Godot 4 (.NET build)
- [x] VS Code (RPM) with C# extension installed
- [x] Hello-world C# script prints in `_Ready()`
- [ ] Create clean game project, `git init`, add `.gitignore`, push to GitHub
- [ ] Copy `ROADMAP.md` and `DEVLOG.md` into the project root

**Done when:** F5 runs the project and the C# script prints to the output panel.

## M1 · Godot basics
- [ ] Finish the official "Your first 2D game" tutorial (C# tabs) in a scratch project
- [ ] Try one signal, one `Control` layout (VBox/HBox/Margin), one `Resource` class, one Autoload

**Done when:** I can explain nodes, scenes, signals and Resources in my own words.

## M2 · Clickable map
- [ ] Placeholder map image (flat colors are fine)
- [ ] 5 clickable regions (Polygon2D or Area2D with CollisionPolygon2D)
- [ ] Hover highlight and selected highlight
- [ ] Name label for the selected region

**Done when:** clicking a region selects it and shows its name.

## M3 · Data model
- [ ] `Province` (id, name, owner, gold, food, neighbors)
- [ ] `Faction` (id, name, color, treasury)
- [ ] `GameState` autoload holding all provinces and factions
- [ ] Load initial data from a Resource or JSON file
- [ ] Unit tests for the plain-C# logic (xUnit or GdUnit4)

**Done when:** game state loads at startup and I can query it from code.

## M4 · Province info UI
- [ ] Side panel showing province name, owner, gold, food
- [ ] Top bar showing current faction, turn number and resources
- [ ] Tooltips on key values
- [ ] Theme resource for consistent fonts and colors

**Done when:** selecting a province updates the panel from `GameState`, not hard-coded values.

## M5 · Turn loop
- [ ] `TurnManager` with phases (player turn, AI turn, end turn)
- [ ] End Turn button
- [ ] Per-turn income and upkeep
- [ ] Turn counter and event log panel

**Done when:** pressing End Turn advances the turn and resources change correctly.

## M6 · Armies and movement
- [ ] `Army` (owner, location, strength)
- [ ] Recruit army in an owned province (costs gold or food)
- [ ] Move an army to an adjacent province (one move per turn)
- [ ] Army markers on the map
- [ ] Capture an empty enemy province

**Done when:** I can recruit, move and capture an undefended province.

## M7 · Battles (auto-resolve)
- [ ] Battle calculation (strength comparison plus randomness, with a seedable RNG)
- [ ] Casualties and winner
- [ ] Battle report popup
- [ ] Unit tests for battle math

**Done when:** moving into an enemy-held province triggers a battle and shows a report.

## M8 · Basic AI
- [ ] AI factions recruit when they have resources
- [ ] AI moves toward the weakest neighbor
- [ ] AI turn is visible in the event log
- [ ] Win and lose conditions (control all provinces, or lose the capital)

**Done when:** a full game can be played start to finish against AI.

## M9 · Save and load
- [ ] Serialize `GameState` to JSON
- [ ] Save and load from the menu
- [ ] Version field in the save file

**Done when:** quitting and reloading restores the exact game state.

## M10 · Menus and polish
- [ ] Main menu, pause menu, settings (volume, window mode)
- [ ] Original setting lore and faction text
- [ ] Final map art and UI art
- [ ] Sound effects and music (free-licensed, credit them)
- [ ] Balance pass

**Done when:** a friend can play it with no instructions from me.

## M11 · Release
- [ ] Export presets for Windows and Linux (and Web, optional)
- [ ] Test exported builds on a clean setup
- [ ] README with screenshots, gameplay GIF and architecture notes
- [ ] Publish on itch.io (free)
- [ ] Credits and licenses file for all third-party assets

**Done when:** the itch.io page is public and a stranger can download and play it.

---

## Parking Lot (post-v1 ideas, don't touch until M11 is done)
- Tactical battle screen
- Heroes / commanders with skills
- Diplomacy and alliances
- Random events
- Fog of war
- Multiple scenarios or maps
- Steam release

## Risks and decisions
| Date | Decision / Risk | Notes |
|------|-----------------|-------|
| 2026-11-23 | VS Code must be the RPM build, not Flatpak | Flatpak sandbox can't see the host `dotnet`, so C# IntelliSense fails |
