using System.Collections.Generic;

public record RecipeData(
    string RecipeId,
    string ResultItemId,
    string Type,
    Dictionary<string, int> Requirements
);
