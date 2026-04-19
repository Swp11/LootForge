# Memory — LootForge

## Discoveries

### ParallaxBackground in headless builder (2026-04-19)
- `ParallaxBackground` extends `CanvasLayer`, causes `ObjectDisposedException` when added as child of `Node2D` in headless scene builder
- Fix: use plain `Sprite2D` for backgrounds; parallax effect implemented in runtime FarmingScene script by offsetting sprite positions

### Python binary (2026-04-19)
- System has `python` at `/c/Users/Admin/AppData/Local/Programs/Python/Python314/python`
- `python3` resolves to Microsoft Store stub (doesn't work)
- Always use `python` not `python3` when calling asset_gen.py

### API Credits (2026-04-19)
- Gemini: 429 RESOURCE_EXHAUSTED — prepayment credits depleted
- Grok: PERMISSION_DENIED — team has no credits
- reference.png not generated; asset generation blocked
- Stage 5 (assets) blocked until credits added

### WaveSpawner in scene builder
- `waveSpawner.SetScript()` call in BuildFarming removed — caused potential issues
- WaveSpawner script must be attached at runtime by FarmingScene._Ready()
