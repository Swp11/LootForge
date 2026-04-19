public record ItemData(
    string Id,
    string Name,
    LootManager.Rarity Rarity,
    string Type,
    int AttackBonus,
    int DefenseBonus,
    float AttackSpeedBonus
);
