# LootForge

## Dimension: 2D

## Input Actions

| Action | Keys |
|--------|------|
| skill_1 | 1 |
| skill_2 | 2 |
| skill_3 | 3 |
| skill_4 | 4 |
| open_forge | F |
| pause | Escape |

## Autoloads (Singletons)

| Script | Role |
|--------|------|
| `GameManager.cs` | Global state machine (MainMenu/Farming/Dungeon/Forge), scene transitions |
| `SaveManager.cs` | JSON save/load, offline progress calculation (12h cap) |
| `LootManager.cs` | Drop tables per monster, rarity rolls, loot feed signal |
| `CraftingManager.cs` | Recipe DB, material check, consumption, gear creation |
| `ArtifactManager.cs` | Artifact registry, passive buffs (applied globally), dungeon gate check |
| `AudioManager.cs` | Ambient/boss/SFX track management |

## Scenes

### Main (entry point)
- **File:** res://scenes/main.tscn
- **Root type:** Node2D
- **Children:** CanvasLayer (MainMenuUI)
- **Script:** MainScene.cs

### Farming
- **File:** res://scenes/farming.tscn
- **Root type:** Node2D
- **Children:** ParallaxBackground, Player, WaveSpawner, HUD (CanvasLayer), ProjectileContainer
- **Script:** FarmingScene.cs

### Player
- **File:** res://scenes/player.tscn
- **Root type:** CharacterBody2D
- **Children:** Sprite2D, AnimationPlayer, CollisionShape2D, HurtBox (Area2D), AttackHitBox (Area2D)
- **Script:** PlayerController.cs

### Enemy (base)
- **File:** res://scenes/enemy.tscn
- **Root type:** CharacterBody2D
- **Children:** Sprite2D, AnimationPlayer, CollisionShape2D, HurtBox (Area2D), AttackHitBox (Area2D)
- **Script:** EnemyController.cs

### Projectile
- **File:** res://scenes/projectile.tscn
- **Root type:** Area2D
- **Children:** Sprite2D, CollisionShape2D, VisibleOnScreenNotifier2D
- **Script:** ProjectileController.cs

### Loot Drop
- **File:** res://scenes/loot_drop.tscn
- **Root type:** Area2D
- **Children:** Sprite2D, CollisionShape2D, Label (name popup)
- **Script:** LootDrop.cs

### Dungeon
- **File:** res://scenes/dungeon.tscn
- **Root type:** Node2D
- **Children:** RoomContainer, Player (instance), HUD (CanvasLayer), DungeonUI
- **Script:** DungeonScene.cs

### BossArena
- **File:** res://scenes/boss_arena.tscn
- **Root type:** Node2D
- **Children:** Background (Sprite2D), Player (instance), BossContainer, HUD (CanvasLayer)
- **Script:** BossArenaScene.cs

### Boss_RustGolem
- **File:** res://scenes/boss_rust_golem.tscn
- **Root type:** CharacterBody2D
- **Children:** Sprite2D, AnimationPlayer, CollisionShape2D, HurtBox (Area2D), SlagSpawner (Node2D)
- **Script:** BossRustGolem.cs

### Boss_VoidWraith
- **File:** res://scenes/boss_void_wraith.tscn
- **Root type:** CharacterBody2D
- **Children:** Sprite2D, AnimationPlayer, CollisionShape2D, HurtBox (Area2D), CloneContainer (Node2D)
- **Script:** BossVoidWraith.cs

### Boss_IronSentinel
- **File:** res://scenes/boss_iron_sentinel.tscn
- **Root type:** CharacterBody2D
- **Children:** Sprite2D, AnimationPlayer, CollisionShape2D, HurtBox (Area2D), ShieldSprite (Sprite2D), MissileSpawner (Node2D)
- **Script:** BossIronSentinel.cs

### Forge
- **File:** res://scenes/forge.tscn
- **Root type:** Control
- **Children:** InventoryPanel (PanelContainer), AnvilPanel (PanelContainer), RecipeBookPanel (PanelContainer), ForgeButton (Button)
- **Script:** ForgeScene.cs

### Spire
- **File:** res://scenes/spire.tscn
- **Root type:** Node2D
- **Children:** FloorContainer, Player (instance), HUD (CanvasLayer)
- **Script:** SpireScene.cs

### HUD
- **File:** res://scenes/hud.tscn
- **Root type:** CanvasLayer
- **Children:** Control → VBoxContainer (HealthBar, XPBar), SkillBar (HBoxContainer, 4 SkillButton), LootFeed (VBoxContainer), MaterialCounter (Label)
- **Script:** HUDController.cs

## Scripts

### GameManager
- **File:** res://scripts/GameManager.cs
- **Extends:** Node (Autoload)
- **Signals emitted:** StateChanged, SceneTransitionRequested
- **Manages:** GameState enum (MainMenu, Farming, Dungeon, Forge, Spire)

### SaveManager
- **File:** res://scripts/SaveManager.cs
- **Extends:** Node (Autoload)
- **Signals emitted:** GameSaved, GameLoaded
- **Manages:** SaveData serialization, offline time delta, 12h cap

### LootManager
- **File:** res://scripts/LootManager.cs
- **Extends:** Node (Autoload)
- **Signals emitted:** LootDropped(string itemName, int quantity, Rarity rarity)
- **Manages:** Drop tables dictionary, rarity probabilities

### CraftingManager
- **File:** res://scripts/CraftingManager.cs
- **Extends:** Node (Autoload)
- **Signals emitted:** ItemCrafted(string itemId), RecipeUnlocked(string recipeId)
- **Manages:** Recipe database, CanCraft check, material consumption

### ArtifactManager
- **File:** res://scripts/ArtifactManager.cs
- **Extends:** Node (Autoload)
- **Signals emitted:** ArtifactUnlocked(string artifactId), DungeonUnlocked(string dungeonId)
- **Manages:** Artifact state, passive buff application, dungeon gate checks

### AudioManager
- **File:** res://scripts/AudioManager.cs
- **Extends:** Node (Autoload)
- **Manages:** Ambient/music crossfade, SFX playback

### MainScene
- **File:** res://scripts/MainScene.cs
- **Extends:** Node2D
- **Attaches to:** Main:Main
- **Signals received:** GameManager.StateChanged → OnStateChanged

### FarmingScene
- **File:** res://scripts/FarmingScene.cs
- **Extends:** Node2D
- **Attaches to:** Farming:Farming
- **Signals emitted:** WaveCompleted, ZoneAdvanced
- **Signals received:** WaveSpawner.WaveCleared → OnWaveCleared
- **Instantiates:** Enemy, LootDrop

### PlayerController
- **File:** res://scripts/PlayerController.cs
- **Extends:** CharacterBody2D
- **Attaches to:** Player:Player
- **Signals emitted:** HealthChanged(int current, int max), Died, SkillUsed(int slot)
- **Signals received:** HurtBox.AreaEntered → OnHurtEntered
- **Instantiates:** Projectile (ranged skill)

### EnemyController
- **File:** res://scripts/EnemyController.cs
- **Extends:** CharacterBody2D
- **Attaches to:** Enemy:Enemy
- **Signals emitted:** Died(EnemyController enemy), DamageDealt(int amount)
- **Signals received:** HurtBox.AreaEntered → OnHurtEntered
- **Instantiates:** Projectile (ranged enemies)

### ProjectileController
- **File:** res://scripts/ProjectileController.cs
- **Extends:** Area2D
- **Attaches to:** Projectile:Projectile
- **Signals emitted:** HitTarget(Node2D target)
- **Signals received:** BodyEntered → OnBodyEntered, VisibleOnScreenNotifier2D.ScreenExited → OnScreenExited

### LootDrop
- **File:** res://scripts/LootDrop.cs
- **Extends:** Area2D
- **Attaches to:** LootDrop:LootDrop
- **Signals emitted:** Collected(string itemId, int quantity)
- **Signals received:** BodyEntered → OnBodyEntered

### WaveSpawner
- **File:** res://scripts/WaveSpawner.cs
- **Extends:** Node2D
- **Attaches to:** Farming:WaveSpawner
- **Signals emitted:** WaveStarted(int waveNumber), WaveCleared, AllWavesComplete
- **Instantiates:** Enemy

### BossController (base class)
- **File:** res://scripts/BossController.cs
- **Extends:** CharacterBody2D
- **Signals emitted:** PhaseChanged(int phase), Died, DamageTaken(int amount, int remaining)

### BossRustGolem
- **File:** res://scripts/BossRustGolem.cs
- **Extends:** BossController
- **Attaches to:** Boss_RustGolem:Boss_RustGolem

### BossVoidWraith
- **File:** res://scripts/BossVoidWraith.cs
- **Extends:** BossController
- **Attaches to:** Boss_VoidWraith:Boss_VoidWraith
- **Instantiates:** Boss_VoidWraith (clones)

### BossIronSentinel
- **File:** res://scripts/BossIronSentinel.cs
- **Extends:** BossController
- **Attaches to:** Boss_IronSentinel:Boss_IronSentinel
- **Instantiates:** Projectile (missiles)

### DungeonScene
- **File:** res://scripts/DungeonScene.cs
- **Extends:** Node2D
- **Attaches to:** Dungeon:Dungeon
- **Signals emitted:** RoomCleared, DungeonCompleted

### BossArenaScene
- **File:** res://scripts/BossArenaScene.cs
- **Extends:** Node2D
- **Attaches to:** BossArena:BossArena
- **Signals received:** BossController.Died → OnBossDefeated

### ForgeScene
- **File:** res://scripts/ForgeScene.cs
- **Extends:** Control
- **Attaches to:** Forge:Forge
- **Signals received:** CraftingManager.ItemCrafted → OnItemCrafted

### HUDController
- **File:** res://scripts/HUDController.cs
- **Extends:** CanvasLayer
- **Attaches to:** HUD:HUD
- **Signals received:** PlayerController.HealthChanged → OnHealthChanged, LootManager.LootDropped → OnLootDropped

### SpireScene
- **File:** res://scripts/SpireScene.cs
- **Extends:** Node2D
- **Attaches to:** Spire:Spire

## Data Classes (no Godot base)

- `res://scripts/data/ItemData.cs` — ItemId, Name, Rarity, Stats
- `res://scripts/data/RecipeData.cs` — RecipeId, Requirements[], Result
- `res://scripts/data/SaveData.cs` — serializable game state
- `res://scripts/data/DropTable.cs` — monster-keyed drop probability tables
- `res://scripts/data/WaveData.cs` — wave template: enemy types, counts, timing

## Signal Map

- Player:HurtBox.AreaEntered → PlayerController.OnHurtEntered
- Enemy:HurtBox.AreaEntered → EnemyController.OnHurtEntered
- Projectile:BodyEntered → ProjectileController.OnBodyEntered
- LootDrop:BodyEntered → LootDrop.OnBodyEntered
- WaveSpawner.WaveCleared → FarmingScene.OnWaveCleared
- EnemyController.Died → FarmingScene (remove + trigger loot)
- LootDrop.Collected → LootManager (add to inventory)
- PlayerController.HealthChanged → HUDController.OnHealthChanged
- LootManager.LootDropped → HUDController.OnLootDropped
- BossController.Died → BossArenaScene.OnBossDefeated
- BossController.Died → ArtifactManager (unlock artifact)
- CraftingManager.ItemCrafted → ForgeScene.OnItemCrafted
- GameManager.StateChanged → MainScene.OnStateChanged
- ArtifactManager.ArtifactUnlocked → HUDController (notification)

## Asset Hints

- Player sprite sheet: armored blacksmith, 128×128px per frame, 5 states (idle/run/attack/hit/die)
- Enemy sprites: skeleton/goblin/wraith/troll, 96×96px, 4 states (idle/walk/attack/die)
- Boss sprites: rust-golem/void-wraith/iron-sentinel, 256×256px, multi-state
- Background: farming parallax (bg_farming.png, 2560×720 or tiling), dungeon interior (bg_dungeon.png)
- Item icons: 6 icons sliced from 2x3 grid, 64×64px each
- Ground tile: cracked obsidian, 64×64px, tileable

## Build Order

1. `dotnet build`
2. `scenes/BuildLootDrop.cs` → `res://scenes/loot_drop.tscn`
3. `scenes/BuildProjectile.cs` → `res://scenes/projectile.tscn`
4. `scenes/BuildPlayer.cs` → `res://scenes/player.tscn`
5. `scenes/BuildEnemy.cs` → `res://scenes/enemy.tscn`
6. `scenes/BuildHUD.cs` → `res://scenes/hud.tscn`
7. `scenes/BuildBossRustGolem.cs` → `res://scenes/boss_rust_golem.tscn`
8. `scenes/BuildBossVoidWraith.cs` → `res://scenes/boss_void_wraith.tscn`
9. `scenes/BuildBossIronSentinel.cs` → `res://scenes/boss_iron_sentinel.tscn`
10. `scenes/BuildBossArena.cs` → `res://scenes/boss_arena.tscn`
11. `scenes/BuildDungeon.cs` → `res://scenes/dungeon.tscn`
12. `scenes/BuildForge.cs` → `res://scenes/forge.tscn`
13. `scenes/BuildSpire.cs` → `res://scenes/spire.tscn`
14. `scenes/BuildFarming.cs` → `res://scenes/farming.tscn`
15. `scenes/BuildMain.cs` → `res://scenes/main.tscn`
