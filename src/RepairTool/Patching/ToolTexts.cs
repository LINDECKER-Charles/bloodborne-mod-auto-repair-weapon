using Bloodborne.Formats;

namespace RepairTool.Patching;

/// <summary>The tool's texts: French for the French game, English for every other language.</summary>
internal static class ToolTexts
{
    private const string French = "frafr";

    public static IReadOnlyDictionary<int, IReadOnlyDictionary<int, string>> Items(string language, ToolConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);
        var fr = language == French;
        var bullets = config.BulletCost;
        return new Dictionary<int, IReadOnlyDictionary<int, string>>
        {
            [ItemTextIds.GoodsNames] = One(ModIds.Tool, fr ? "Poudre de réparation" : "Repair Powder"),
            [ItemTextIds.GoodsInfo] = One(ModIds.Tool, fr
                ? $"Répare les armes de main droite. Consomme {bullets} balles de vif-argent."
                : $"Repairs right-hand weapons. Consumes {bullets} Quicksilver Bullets."),
            [ItemTextIds.GoodsCaptions] = One(ModIds.Tool, fr
                ? "Outil de chasseur qui répare les deux armes de main droite.\n\n" +
                  $"Fonctionne avec toute arme. Chaque usage consomme {bullets} balles de vif-argent, et remplace l'effet d'un papier sur l'arme."
                : "Hunter tool that repairs both right-hand weapons.\n\n" +
                  $"Works with any weapon. Each use consumes {bullets} Quicksilver Bullets, and replaces a paper's effect on the weapon."),
        };
    }

    private static Dictionary<int, string> One(int id, string text) => new() { [id] = text };
}
