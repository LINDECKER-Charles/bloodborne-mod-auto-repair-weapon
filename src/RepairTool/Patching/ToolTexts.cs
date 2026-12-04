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
        var (info, caption) = Repairs(config.Repair, fr);
        return new Dictionary<int, IReadOnlyDictionary<int, string>>
        {
            [ItemTextIds.GoodsNames] = One(ModIds.Tool, fr ? "Poudre de réparation" : "Repair Powder"),
            [ItemTextIds.GoodsInfo] = One(ModIds.Tool, fr
                ? $"{info} Consomme {bullets} balles de vif-argent."
                : $"{info} Consumes {bullets} Quicksilver Bullets."),
            [ItemTextIds.GoodsCaptions] = One(ModIds.Tool, fr
                ? $"{caption}\n\n" +
                  $"Fonctionne avec toute arme. Chaque usage consomme {bullets} balles de vif-argent, et remplace l'effet d'un papier sur l'arme."
                : $"{caption}\n\n" +
                  $"Works with any weapon. Each use consumes {bullets} Quicksilver Bullets, and replaces a paper's effect on the weapon."),
        };
    }

    /// <summary>What one use repairs: the item's short text, then its caption's first line.</summary>
    private static (string Info, string Caption) Repairs(RepairScope scope, bool fr) => (scope, fr) switch
    {
        (RepairScope.HeldWeapon, true) => ("Répare l'arme en main.", "Outil de chasseur qui répare l'arme de main droite tenue en main."),
        (RepairScope.HeldWeapon, false) => ("Repairs the weapon in hand.", "Hunter tool that repairs the right-hand weapon in hand."),
        (RepairScope.BothWeapons, true) => ("Répare les armes de main droite.", "Outil de chasseur qui répare les deux armes de main droite."),
        (RepairScope.BothWeapons, false) => ("Repairs right-hand weapons.", "Hunter tool that repairs both right-hand weapons."),
        _ => throw new ArgumentOutOfRangeException(nameof(scope), scope, null),
    };

    private static Dictionary<int, string> One(int id, string text) => new() { [id] = text };
}
