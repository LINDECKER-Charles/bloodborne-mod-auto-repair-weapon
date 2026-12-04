using Bloodborne.Formats;

namespace RepairTool.Patching;

/// <summary>
/// The tool's rows in gameparam: the tool itself, its marker and halo, the held weapon's repair, and its lines in the Bath
/// Messengers' shop. Each is a clone of a vanilla row with a few fields changed; every other row stays byte-identical.
/// </summary>
internal static class ToolParams
{
    /// <summary>Price of the tool at the Bath Messengers.</summary>
    public const int ShopPrice = 3000;

    private const int GoodsEquipType = 3;
    private const int SpEffectReference = 2;
    private const int WeaponBuffCategory = 10000;
    private const int NoCategory = 0;
    private const float HaloSeconds = 2f;
    private const float MarkerSeconds = 1f;
    private const int GrindstoneEffectType = 26;
    private const int RightHandWeapon = 1;

    /// <summary>Wear removed per use: the value of <see cref="ModIds.BothWeaponsRepair"/>.</summary>
    private const int RepairPoints = 150;

    /// <summary>The item icon fields: the tool's icon slot must be free in all of them.</summary>
    private static readonly (string Table, string Field)[] ItemIconFields =
    [
        ("EquipParamGoods.param", "iconId"), ("EquipParamWeapon.param", "iconId"), ("EquipParamProtector.param", "iconIdM"),
        ("EquipParamProtector.param", "iconIdF"), ("EquipParamAccessory.param", "iconId"), ("Magic.param", "iconId"),
    ];

    /// <param name="gameParamDcx">gameparam.parambnd.dcx of the base layer.</param>
    /// <exception cref="InvalidOperationException">An added ID is taken, or a template row is missing or unexpected.</exception>
    /// <param name="iconId">The tool's own icon, or null to keep the template's.</param>
    public static byte[] Patch(ReadOnlySpan<byte> gameParamDcx, ParamDefCatalog defs, ToolConfig config, int? iconId)
    {
        ArgumentNullException.ThrowIfNull(defs);
        ArgumentNullException.ThrowIfNull(config);
        var archive = GameParamArchive.Read(gameParamDcx);
        if (iconId is { } icon)
        {
            EnsureUnusedIcon(archive, defs, icon);
        }

        var tables = new Dictionary<string, byte[]>
        {
            ["EquipParamGoods.param"] = Clone(archive, defs, "EquipParamGoods.param", [(ModIds.Tool, ModIds.ToolTemplate, row => Tool(row, config, iconId))]),
            ["SpEffectParam.param"] = Clone(archive, defs, "SpEffectParam.param", Effects(config.Repair)),
            ["ShopLineupParam.param"] = Clone(archive, defs, "ShopLineupParam.param",
                [.. ModIds.ShopLineups.Select(l => (l + ModIds.ShopRowOffset, l + ModIds.ShopTemplateOffset, (Action<ParamRow>)ShopLine))]),
        };
        return archive.Write(tables);
    }

    /// <summary>The halo and the marker; the held weapon's repair too, as the game only has the one for both weapons.</summary>
    private static IReadOnlyList<(int Id, int Template, Action<ParamRow> Edit)> Effects(RepairScope scope) =>
    [
        (ModIds.Halo, ModIds.HaloTemplate, Halo),
        (ModIds.Marker, ModIds.MarkerTemplate, Marker),
        .. scope == RepairScope.HeldWeapon ? [(ModIds.HeldWeaponRepair, ModIds.HeldWeaponRepairTemplate, HeldWeaponRepair)] : Array.Empty<(int, int, Action<ParamRow>)>(),
    ];

    /// <summary>
    /// The shell's paper animation and bullet cost, but its effect on the player instead of an enchantment, and without
    /// the papers' use limits (categories 1 and 16): those refuse the item on a weapon that already deals elemental
    /// damage (a bolt gem, for instance).
    /// </summary>
    private static void Tool(ParamRow row, ToolConfig config, int? iconId)
    {
        if (iconId is { } icon)
        {
            row.SetInteger("iconId", icon);
        }

        Expect(row, "refCategory", SpEffectReference);
        row.SetInteger("refId", ModIds.Marker);
        row.SetInteger("isEnhance", 0);
        row.SetInteger("useLimitCategory", 0);
        row.SetInteger("useLimitCategory2", 0);
        row.SetInteger("bulletConsumeNum", config.BulletCost);
        row.SetInteger("properFaith", 0);         // the shell asks for arcane
        row.SetInteger("compTrophySedId", -1);    // not a hunter tool of the trophy
        row.SetInteger("sortId", row.GetInteger("sortId") + 1);
    }

    /// <summary>Short and in no category, so that it replaces nothing on the player.</summary>
    private static void Marker(ParamRow row)
    {
        row.SetInteger("spCategory", NoCategory);
        row.SetSingle("effectEndurance", MarkerSeconds);
    }

    /// <summary>A weapon buff, like the papers: it replaces a paper buff in effect.</summary>
    private static void Halo(ParamRow row)
    {
        Expect(row, "spCategory", WeaponBuffCategory);
        row.SetSingle("effectEndurance", HaloSeconds);
        row.SetInteger("magicAttackPower", 0);
        row.SetInteger("bAdjustMagicAblity", 0);
        row.SetInteger("bAdjustFaithAblity", 0);
    }

    /// <summary>
    /// The template's target (effect type and weapon restriction), with the amount of the repair of both weapons: the
    /// held weapon is repaired as much.
    /// </summary>
    private static void HeldWeaponRepair(ParamRow row)
    {
        Expect(row, "stateInfo", GrindstoneEffectType);
        Expect(row, "wepParamChange", RightHandWeapon);
        row.SetInteger("insideDurability", -RepairPoints);
    }

    private static void ShopLine(ParamRow row)
    {
        Expect(row, "equipType", GoodsEquipType);
        row.SetInteger("equipId", ModIds.Tool);
        row.SetInteger("value", ShopPrice);
        row.SetInteger("sellQuantity", -1);
        row.SetInteger("eventFlag", -1);
        row.SetInteger("qwcId", -1);
    }

    /// <summary>The table with each row added as a copy of its template, then edited in place.</summary>
    private static byte[] Clone(GameParamArchive archive, ParamDefCatalog defs, string table, IReadOnlyList<(int Id, int Template, Action<ParamRow> Edit)> rows)
    {
        var source = archive.Open(table, defs);
        var added = new List<NewParamRow>(rows.Count);
        foreach (var (id, templateId, _) in rows)
        {
            if (source.Find(id) is not null)
            {
                throw new InvalidOperationException($"{table}: row {id} already exists (another mod, or a file this tool built).");
            }

            var template = source.Find(templateId) ?? throw new InvalidOperationException($"{table}: template row {templateId} is missing.");
            added.Add(new NewParamRow(id, template.Data.ToArray()));
        }

        var written = ParamTable.InsertRows(archive.Archive.Open(archive.Archive.Find(table)).Span, source.Layout, added);
        var result = ParamTable.Read(written, source.Layout);
        foreach (var (id, _, edit) in rows)
        {
            edit(result.Find(id)!);
        }

        return written;
    }

    private static void EnsureUnusedIcon(GameParamArchive archive, ParamDefCatalog defs, int icon)
    {
        foreach (var (table, field) in ItemIconFields)
        {
            if (archive.Open(table, defs).Rows.FirstOrDefault(r => r.GetInteger(field) == icon) is { } user)
            {
                throw new InvalidOperationException($"Icon {icon} is already used by {table} row {user.Id} ({field}).");
            }
        }
    }

    private static void Expect(ParamRow row, string field, long value)
    {
        if (row.GetInteger(field) != value)
        {
            throw new InvalidOperationException($"Template row {row.Id}: {field} is {row.GetInteger(field)}, {value} expected.");
        }
    }
}
