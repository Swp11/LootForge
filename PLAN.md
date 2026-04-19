# Game Plan: LootForge

## Game Description

LootForge is a 2D Idle RPG with a three-stage loop: Farming (auto-combat, scrolling waves), Bossing (reactive pattern-based fights), and Crafting (material → gear → artifact progression). The player is the Last Smith on floating void-corrupted island ruins, seeking to reignite the Great Forge. Grimdark industrial fantasy aesthetic: dark void-purple backgrounds, neon-blue skill effects, molten-gold loot glows.

## Risk Tasks

### 1. Boss Phase System (3-Phase State Machine)
- **Why isolated:** Multi-phase boss transitions with combos, clones, and hazard spawning are stateful and interaction-heavy — bugs surface as invisible phases, stuck transitions, or cascade crashes.
- **Approach:** Implement as a base `BossController` with virtual phase methods. Each boss subclass overrides `Phase1Pattern()`, `Phase2Pattern()`, `Phase3Pattern()`. Phase transitions trigger at 66% and 33% HP thresholds. Use a coroutine-style timer queue for combo step sequencing.
- **Verify:** All 3 bosses reach all 3 phases; phase transitions trigger at correct HP; combos sequence correctly with correct timing; clone mechanics work for Void-Wraith; hazard spawning works for Rust-Golem; Sentinel shield/vent cycle works.

### 2. Sprite Animations (Player + Enemies)
- **Why isolated:** Multi-state character animations (idle, run, attack, hit, die) have wrong-frame, wrong-direction, pop-on-transition failure modes that contaminate other systems when mixed in the main build.
- **Approach:** Each character uses `AnimationPlayer` with named tracks (idle, run, attack, hit, die). State machine: `AnimationStateMachine` enum in script, transitions driven by velocity/combat state. Player faces right by default; flip `flip_h` on Sprite2D for left-facing.
- **Verify:** All animations play correct frames; transitions smooth; no frame-pop on direction change; death animation plays once and stops; attack animation syncs with damage application frame.

## Main Build

All systems implemented together as interconnected autoloads and scene scripts.

### Systems to Build

**Core Game Systems (Autoloads)**
- `GameManager` — state machine (Farming, Dungeon, Forge, MainMenu), scene transitions
- `SaveManager` — JSON save/load to user:// with offline progress calculation
- `LootManager` — per-monster drop tables, rarity rolls, loot feed events
- `CraftingManager` — recipe database, material consumption, gear/artifact creation
- `ArtifactManager` — artifact registry, passive buffs, dungeon unlock state
- `AudioManager` — farming ambient, boss orchestral, crafting sfx

**Farming Scene** (`scenes/farming.tscn`)
- Auto-scrolling world (player position fixed, background parallax scrolls)
- Monster wave spawner (configurable per-zone wave templates)
- Player auto-attack (nearest enemy, 0.8s cooldown)
- 4 active skill slots with cooldowns and animations
- Melee monsters advance left; ranged monsters stop and fire projectiles
- Zone progression: clear 10 waves → advance to next zone
- Idle progress: on scene load, compute elapsed time → apply offline drops

**Boss Dungeon Scene** (`scenes/dungeon.tscn`)
- Fixed-width stage: Entrance → 3 Challenge Rooms → Boss Gate → Boss Arena
- Environmental puzzles: Void-Siphon (crystal order), Kinetic Gate (burst DPS check), Mirror Path (echo matching)
- Boss arena loads appropriate boss scene based on artifact gating check

**Boss Scenes** (`scenes/boss_*.tscn`)
- Boss 1: Rust-Golem — overhead slam pattern, molten slag hazards at 50% HP
- Boss 2: Void-Wraith — teleport/projectile, clone split at 50% HP
- Boss 3: Iron Sentinel — rotating shield + missile volley, vent phase

**Forge/Crafting Scene** (`scenes/forge.tscn`)
- Left panel: inventory sorted by material rarity (Common/Refined/Exotic/Ancient/Celestial)
- Center panel: Anvil — selected recipe with visual requirements check
- Right panel: recipe book filtered by type (Weapon/Armor/Accessory/Artifact)
- Forge button with glow effect when requirements met
- Dismantle button: convert gear to refined materials

**HUD** (CanvasLayer on all combat scenes)
- Health bar + XP bar (top-left, metal frames)
- 4 skill buttons with cooldown radial overlays (bottom bar)
- Loot feed scroll panel (right side, fades old entries)
- Material count display (top-right)

**Idle/Offline Progress**
- SaveManager records exit timestamp
- On load: compute delta, cap at 12h
- Apply sub-resource drops only (no gear drops offline)
- Player selects farming zone for offline targeting

**Infinite Spire** (end-game — scenes/spire.tscn)
- Procedurally generated floors, scaling difficulty per 10 floors
- Celestial Shard drops from floor 50+
- Floor boss every 50 floors (modified boss patterns)

**Ascension System**
- Resets level/gear, grants permanent Celestial Mark bonuses

### Assets needed
- Player: armored blacksmith sprite (idle, run, attack, hit, die) — 128×128px display
- Enemies: skeleton, goblin, wraith, troll (idle, walk, attack, die) — 96×96px display
- Bosses: rust-golem, void-wraith, iron-sentinel — 256×256px display
- Backgrounds: farming parallax (bg_farming.png), dungeon interior (bg_dungeon.png)
- Item icons: 6 icons in 2x3 grid kit — sliced to 64×64px each
- UI: metal frame texture for skill buttons

### Verify
- Movement: player auto-attacks nearest enemy each frame
- Animation: attack animation frame matches damage application
- Physics: projectiles arc/travel correctly, hit detection via Area2D
- UI: health bar updates on damage, loot feed scrolls correctly, skill cooldowns render
- No missing textures (magenta/checkerboard)
- Loot drops display in feed and add to inventory
- Crafting: recipes check materials, consume on forge, add gear to inventory
- Artifacts grant passive buffs; dungeons lock without correct artifact
- Offline: loading after idle time applies calculated drops
- Save/load: game state persists across sessions
- reference.png consistency: dark void-purple palette, neon effects, metal UI frames
- **Presentation video:** ~30s cinematic MP4 showcasing farming → boss fight → crafting loop
  - Write test/Presentation.cs (SceneTree script), ~900 frames at 30 FPS
  - Camera pans across farming scene, zoom into boss arena, cut to forge
  - Output: screenshots/presentation/gameplay.mp4

## Task Status

| # | Task | Status |
|---|------|--------|
| 0 | Stage 1: Visual target (reference.png) | ⚠️ BLOCKED (API credits) |
| 1 | Stage 2: PLAN.md | ✅ DONE |
| 2 | Stage 3: Scaffold (project.godot, .csproj, STRUCTURE.md, stubs) | 🔄 IN PROGRESS |
| 3 | Stage 4: CLAUDE.md | ⬜ TODO |
| 4 | Stage 5: Asset generation | ⚠️ BLOCKED (API credits) |
| 5 | Risk Task 1: Boss phase system | ⬜ TODO |
| 6 | Risk Task 2: Sprite animations | ⬜ TODO |
| 7 | Main Build: Autoloads + GameManager | ⬜ TODO |
| 8 | Main Build: Farming scene | ⬜ TODO |
| 9 | Main Build: Dungeon + Boss scenes | ⬜ TODO |
| 10 | Main Build: Forge/Crafting scene | ⬜ TODO |
| 11 | Main Build: HUD | ⬜ TODO |
| 12 | Main Build: Save/Load + Offline | ⬜ TODO |
| 13 | Main Build: Infinite Spire + Ascension | ⬜ TODO |
| 14 | Presentation video | ⬜ TODO |
