namespace RepairTool;

/// <summary>Every game ID the mod adds or relies on. The patcher checks that the added ones are free in its base files.</summary>
internal static class ModIds
{
    /// <summary>The tool (goods), a clone of <see cref="ToolTemplate"/>.</summary>
    public const int Tool = 1340;

    /// <summary>Empty Phantasm Shell: a hunter tool that costs bullets and buffs the weapon with the paper animation.</summary>
    public const int ToolTemplate = 1310;

    /// <summary>
    /// The tool's icon when the user gives an image: a letter cut from the game, that no item uses. Its picture file
    /// exists (the mod replaces it) and its small-icon atlas cell is empty (the mod draws in it).
    /// </summary>
    public const int Icon = 184;

    /// <summary>The shell's icon: the texture layout the tool's icon copies.</summary>
    public const int IconTemplate = 15;

    /// <summary>The halo the repair event gives: <see cref="HaloTemplate"/>'s weapon buff for 2 s, without its damage bonus.</summary>
    public const int Halo = 7210090;

    /// <summary>What the tool puts on the player (not on the weapon, so that any weapon takes it): the event's trigger.</summary>
    public const int Marker = 7210091;

    /// <summary>A neutral effect on self, with no stat change.</summary>
    public const int MarkerTemplate = 13101;

    /// <summary>Halo n°5 (stateInfo 64), the user's pick.</summary>
    public const int HaloTemplate = 1080;

    /// <summary>Repairs the right-hand weapon in hand only (verified in game): a clone of <see cref="HeldWeaponRepairTemplate"/>.</summary>
    public const int HeldWeaponRepair = 7210092;

    /// <summary>« Weapon Repair » (vanilla, unused): effect type 26, Demon's Souls' grindstone.</summary>
    public const int HeldWeaponRepairTemplate = 3969;

    /// <summary>« Weapon and Armor Repair » (vanilla, unused): repairs both right-hand weapons (verified in game).</summary>
    public const int BothWeaponsRepair = 1330;

    /// <summary>The effect the repair event gives.</summary>
    public static int Repair(RepairScope scope) => scope switch
    {
        RepairScope.HeldWeapon => HeldWeaponRepair,
        RepairScope.BothWeapons => BothWeaponsRepair,
        _ => throw new ArgumentOutOfRangeException(nameof(scope), scope, null),
    };

    /// <summary>
    /// The Bath Messengers' lineups (t210691): the script opens one of these five 10000-row ranges, picked by the game's
    /// progress flags, so the tool needs a row in each.
    /// </summary>
    public static readonly IReadOnlyList<int> ShopLineups = [100000, 110000, 120000, 130000, 140000];

    /// <summary>The tool's row in a lineup: the first free slot after the vanilla rows x0000-x0017.</summary>
    public const int ShopRowOffset = 18;

    /// <summary>Pebble's row in each lineup: always on sale, without unlock condition.</summary>
    public const int ShopTemplateOffset = 3;

    /// <summary>Marker seen on the player: repair and halo (common.emevd).</summary>
    public const int RepairEvent = 72100900;
}
