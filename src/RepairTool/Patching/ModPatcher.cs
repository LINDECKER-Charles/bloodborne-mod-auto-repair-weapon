using Bloodborne.Formats;
using RepairTool.Imaging;

namespace RepairTool.Patching;

/// <summary>The game files the mod is built on: each one as the game would load it without the mod.</summary>
internal interface IBaseFiles
{
    /// <param name="gamePath">Path under dvdroot_ps4, with forward slashes.</param>
    bool Exists(string gamePath);

    byte[] Read(string gamePath);

    /// <summary>The message languages (folders of <c>msg/</c>).</summary>
    IReadOnlyList<string> Languages { get; }
}

/// <summary>Builds every file of the mod from the base files: game path (under dvdroot_ps4) to new content.</summary>
internal static class ModPatcher
{
    /// <param name="icon">The tool's icon image, or null to keep the template's icon.</param>
    /// <exception cref="InvalidOperationException">
    /// An ID the mod adds is already taken in the base, or the icon slot it reuses is missing or used by an item.
    /// </exception>
    public static IReadOnlyDictionary<string, byte[]> Build(IBaseFiles files, ToolConfig config, RgbaImage? icon = null)
    {
        ArgumentNullException.ThrowIfNull(files);
        var defs = ParamDefCatalog.Read(files.Read(GamePaths.ParamDefs));
        var output = new Dictionary<string, byte[]>(StringComparer.Ordinal)
        {
            [GamePaths.GameParam] = ToolParams.Patch(files.Read(GamePaths.GameParam), defs, config, icon is null ? null : ModIds.Icon),
            [GamePaths.CommonEvents] = PatchDcx(files.Read(GamePaths.CommonEvents), body => CommonEvents.Patch(body, config.Repair)),
        };

        if (icon is not null)
        {
            var picture = ToolIcon.PicturePath(ModIds.Icon);
            if (!files.Exists(picture))
            {
                throw new InvalidOperationException($"{picture} is missing: the tool's picture replaces this game file.");
            }

            output[picture] = ToolIcon.Picture(files.Read(ToolIcon.PicturePath(ModIds.IconTemplate)), icon, ModIds.Icon);
            output[ToolIcon.AtlasPath] = ToolIcon.DrawInAtlas(files.Read(ToolIcon.AtlasPath), icon, ModIds.Icon);
        }

        foreach (var language in files.Languages.Where(l => files.Exists(GamePaths.ItemTexts(l))))
        {
            output[GamePaths.ItemTexts(language)] = MessageTexts.Patch(files.Read(GamePaths.ItemTexts(language)), ToolTexts.Items(language, config));
        }

        return output;
    }

    /// <summary>The game paths <see cref="Build"/> writes.</summary>
    public static IEnumerable<string> Targets(IBaseFiles files, bool withIcon)
    {
        ArgumentNullException.ThrowIfNull(files);
        return
        [
            GamePaths.GameParam, GamePaths.CommonEvents, .. files.Languages.Select(GamePaths.ItemTexts).Where(files.Exists),
            .. withIcon ? [ToolIcon.PicturePath(ModIds.Icon), ToolIcon.AtlasPath] : Array.Empty<string>(),
        ];
    }

    private static byte[] PatchDcx(byte[] file, Func<byte[], byte[]> patch)
    {
        var dcx = Dcx.Decompress(file);
        return Dcx.Compress(dcx.Header, patch(dcx.Body));
    }
}
