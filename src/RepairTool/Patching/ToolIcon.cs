using Bloodborne.Formats;
using RepairTool.Imaging;

namespace RepairTool.Patching;

/// <summary>
/// The tool's two menu icons, both BC7 with PS4 tiling:
/// <list type="bullet">
/// <item>its picture (<c>menu/menu_knowledge_&lt;id&gt;</c>, 400×400): the item's details and the quick item slot;</item>
/// <item>its cell in the small-icon atlases (<c>MENU_Icon_*</c> of <c>menu/common.tpf.dcx</c>): the item lists (inventory,
/// shop, item slots).</item>
/// </list>
/// </summary>
internal static class ToolIcon
{
    /// <summary>The menu's shared textures, the small-icon atlases among them.</summary>
    public const string AtlasPath = "menu/common.tpf.dcx";

    private const int Bc7Format = 102;
    private const int Bc7Dxgi = 98;
    private const int BlockPixels = 4;

    /// <summary>
    /// Atlas <c>MENU_Icon_0000n</c> holds icons 144 × (n − 1) to 144 × n − 1, row by row in 80-pixel cells, 12 to a row
    /// (icon 15 at cell 15 of MENU_Icon_00001, 146 at cell 2 of MENU_Icon_00002).
    /// </summary>
    private const int CellSize = 80;

    private const int CellsPerRow = 12;
    private const int CellsPerAtlas = 144;
    private const int AtlasCount = 3;
    private const int CellBlocks = CellSize / BlockPixels;

    /// <summary>Faint pixels (shadows, glows) left out when framing the image.</summary>
    private const byte FramingAlpha = 16;

    /// <summary>The game's icons fill their canvas almost to the edge.</summary>
    private const float Margin = 0.03f;

    public static string PicturePath(int iconId) => $"menu/menu_knowledge_{iconId:D5}.tpf.dcx";

    /// <summary>The picture of icon <paramref name="iconId"/>, cut on another icon's picture.</summary>
    /// <param name="templateDcx">The template's picture pack, compressed.</param>
    /// <exception cref="InvalidOperationException">The template is not a single flat BC7 texture.</exception>
    public static byte[] Picture(ReadOnlySpan<byte> templateDcx, RgbaImage image, int iconId)
    {
        ArgumentNullException.ThrowIfNull(image);
        var dcx = Dcx.Decompress(templateDcx);
        var pack = Tpf.Read(dcx.Body);
        if (pack.Textures is not [{ TextureCount: 1 } texture])
        {
            throw new InvalidOperationException("The template picture is not a single texture.");
        }

        RequireBc7(texture);
        var fitted = Frame(image, texture.Width, texture.Height);
        texture.Data = Ps4Tiling.Tile2D(Bc7.Encode(fitted.Pixels, fitted.Width, fitted.Height),
            Blocks(texture.Width), Blocks(texture.Height), Bc7.BlockSize);
        texture.Name = $"MENU_Knowledge_{iconId:D5}";
        return Dcx.Compress(dcx.Header, pack.Write());
    }

    /// <summary>The menu textures with the image drawn in icon <paramref name="iconId"/>'s atlas cell, the rest untouched.</summary>
    /// <param name="atlasDcx"><see cref="AtlasPath"/> of the base layer.</param>
    /// <exception cref="InvalidOperationException">The atlas is missing or not BC7, or the cell already holds an icon.</exception>
    public static byte[] DrawInAtlas(ReadOnlySpan<byte> atlasDcx, RgbaImage image, int iconId)
    {
        ArgumentNullException.ThrowIfNull(image);
        ArgumentOutOfRangeException.ThrowIfNegative(iconId);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(iconId, CellsPerAtlas * AtlasCount);
        var dcx = Dcx.Decompress(atlasDcx);
        var pack = Tpf.Read(dcx.Body);
        var name = $"MENU_Icon_{(iconId / CellsPerAtlas) + 1:D5}";
        var atlas = pack.Textures.SingleOrDefault(t => t.Name == name)
                    ?? throw new InvalidOperationException($"{AtlasPath} has no texture {name}.");
        RequireBc7(atlas);

        var (wide, high) = (Blocks(atlas.Width), Blocks(atlas.Height));
        var linear = Ps4Tiling.Untile2D(atlas.Data, wide, high, Bc7.BlockSize);
        var cell = iconId % CellsPerAtlas;
        var (left, top) = (cell % CellsPerRow * CellBlocks, cell / CellsPerRow * CellBlocks);
        var rowBytes = CellBlocks * Bc7.BlockSize;
        Span<byte> CellRow(int row) => linear.AsSpan((((top + row) * wide) + left) * Bc7.BlockSize, rowBytes);

        var current = new byte[CellBlocks * rowBytes];
        for (var row = 0; row < CellBlocks; row++)
        {
            CellRow(row).CopyTo(current.AsSpan(row * rowBytes));
        }

        if (Bc7.Decode(current, CellSize, CellSize).Where((_, i) => i % 4 == 3).Any(alpha => alpha != 0))
        {
            throw new InvalidOperationException($"{name}: the cell of icon {iconId} already holds an icon.");
        }

        var fitted = Frame(image, CellSize, CellSize);
        var drawn = Bc7.Encode(fitted.Pixels, CellSize, CellSize);
        for (var row = 0; row < CellBlocks; row++)
        {
            drawn.AsSpan(row * rowBytes, rowBytes).CopyTo(CellRow(row));
        }

        atlas.Data = Ps4Tiling.Tile2D(linear, wide, high, Bc7.BlockSize);
        return Dcx.Compress(dcx.Header, pack.Write());
    }

    private static RgbaImage Frame(RgbaImage image, int width, int height) => image.Trimmed(FramingAlpha).Fitted(width, height, Margin);

    private static int Blocks(int pixels) => (pixels + BlockPixels - 1) / BlockPixels;

    private static void RequireBc7(TpfTexture texture)
    {
        if (texture is not { Format: Bc7Format, DxgiFormat: Bc7Dxgi, Mipmaps: 1 })
        {
            throw new InvalidOperationException($"{texture.Name} is not a BC7 texture without mipmaps.");
        }
    }
}
