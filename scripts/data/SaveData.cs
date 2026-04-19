using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public int PlayerLevel { get; set; } = 1;
    public int PlayerXP { get; set; } = 0;
    public int PlayerMaxHealth { get; set; } = 100;
    public int PlayerAttackPower { get; set; } = 10;
    public string CurrentZone { get; set; } = "zone_1";
    public Dictionary<string, int> Inventory { get; set; } = new();
    public List<string> UnlockedArtifacts { get; set; } = new();
    public List<string> EquippedGear { get; set; } = new();
    public int AscensionCount { get; set; } = 0;
    public string LastSaveTimestamp { get; set; } = "";
    public string SelectedFarmingZone { get; set; } = "zone_1";
}
