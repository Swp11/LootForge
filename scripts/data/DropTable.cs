using System.Collections.Generic;

public class DropTable
{
    public string MonsterType { get; set; } = "";
    public List<LootManager.DropEntry> Entries { get; set; } = new();
}
