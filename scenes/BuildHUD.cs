using Godot;

public partial class BuildHUD : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: hud");

        var temp = new Node();
        var root = new CanvasLayer();
        root.Name = "HUD";
        root.Layer = 10;
        temp.AddChild(root);

        var ctrl = new Control();
        ctrl.Name = "HUDControl";
        ctrl.AnchorsPreset = 15; // full rect
        ctrl.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        root.AddChild(ctrl);

        // Top-left: health + XP bars
        var topLeft = new VBoxContainer();
        topLeft.Name = "TopLeftPanel";
        topLeft.Position = new Vector2(16, 16);
        topLeft.CustomMinimumSize = new Vector2(200, 60);
        ctrl.AddChild(topLeft);

        var healthBar = new ProgressBar();
        healthBar.Name = "HealthBar";
        healthBar.CustomMinimumSize = new Vector2(200, 20);
        healthBar.MaxValue = 100;
        healthBar.Value = 100;
        healthBar.ShowPercentage = false;
        topLeft.AddChild(healthBar);

        var xpBar = new ProgressBar();
        xpBar.Name = "XPBar";
        xpBar.CustomMinimumSize = new Vector2(200, 10);
        xpBar.MaxValue = 100;
        xpBar.Value = 0;
        xpBar.ShowPercentage = false;
        topLeft.AddChild(xpBar);

        // Top-right: material counter
        var matCounter = new Label();
        matCounter.Name = "MaterialCounter";
        matCounter.Text = "Materials: 0";
        matCounter.HorizontalAlignment = HorizontalAlignment.Right;
        matCounter.AnchorLeft = 1.0f;
        matCounter.AnchorRight = 1.0f;
        matCounter.AnchorTop = 0.0f;
        matCounter.AnchorBottom = 0.0f;
        matCounter.OffsetLeft = -200;
        matCounter.OffsetTop = 16;
        matCounter.OffsetRight = -16;
        matCounter.OffsetBottom = 40;
        ctrl.AddChild(matCounter);

        // Right side: loot feed
        var lootFeed = new VBoxContainer();
        lootFeed.Name = "LootFeed";
        lootFeed.AnchorLeft = 1.0f;
        lootFeed.AnchorRight = 1.0f;
        lootFeed.AnchorTop = 0.1f;
        lootFeed.AnchorBottom = 0.6f;
        lootFeed.OffsetLeft = -200;
        lootFeed.OffsetRight = -8;
        ctrl.AddChild(lootFeed);

        // Bottom: skill bar
        var skillBar = new HBoxContainer();
        skillBar.Name = "SkillBar";
        skillBar.AnchorLeft = 0.5f;
        skillBar.AnchorRight = 0.5f;
        skillBar.AnchorTop = 1.0f;
        skillBar.AnchorBottom = 1.0f;
        skillBar.OffsetLeft = -120;
        skillBar.OffsetRight = 120;
        skillBar.OffsetTop = -70;
        skillBar.OffsetBottom = -10;
        for (int i = 0; i < 4; i++)
        {
            var btn = new Button();
            btn.Name = $"SkillButton{i + 1}";
            btn.Text = $"{i + 1}";
            btn.CustomMinimumSize = new Vector2(56, 56);
            skillBar.AddChild(btn);
        }
        ctrl.AddChild(skillBar);

        root.SetScript(GD.Load("res://scripts/HUDController.cs"));
        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/hud.tscn");
    }
}
