using System.Buffers.Binary;
using System.IO.Compression;
using RepairTool.Imaging;

namespace RepairTool.Tests;

public class PngTests
{
    [Fact]
    public void Rgba_rows_with_every_filter_read_back()
    {
        var (width, height) = (7, 5);
        var rgba = Enumerable.Range(0, width * height * 4).Select(i => (byte)((i * 37) ^ (i >> 3))).ToArray();

        var image = Png.Read(Encode(rgba, width, height, colorType: 6, channels: 4));

        Assert.Equal((width, height), (image.Width, image.Height));
        Assert.Equal(rgba, image.Pixels);
    }

    [Fact]
    public void Rgb_is_read_as_opaque()
    {
        byte[] rgb = [10, 20, 30, 40, 50, 60];

        var image = Png.Read(Encode(rgb, 2, 1, colorType: 2, channels: 3));

        Assert.Equal([10, 20, 30, 255, 40, 50, 60, 255], image.Pixels);
    }

    [Fact]
    public void Other_files_and_variants_are_refused()
    {
        Assert.Throws<InvalidDataException>(() => Png.Read("GIF89a"u8));
        var sixteenBits = Encode([1, 2, 3, 4], 1, 1, colorType: 6, channels: 4);
        sixteenBits[8 + 8 + 8] = 16;
        Assert.Throws<InvalidDataException>(() => Png.Read(sixteenBits));
    }

    [Fact]
    public void Framing_crops_faint_edges_and_centres_the_rest_in_the_canvas()
    {
        var pixels = new byte[10 * 10 * 4];
        for (var y = 0; y < 10; y++)
        {
            for (var x = 0; x < 10; x++)
            {
                pixels[(((y * 10) + x) * 4) + 3] = x is >= 2 and < 6 && y is >= 4 and < 6 ? (byte)255 : (byte)8;
            }
        }

        var trimmed = new RgbaImage(10, 10, pixels).Trimmed(16);
        var fitted = trimmed.Fitted(20, 20, margin: 0);

        Assert.Equal((4, 2), (trimmed.Width, trimmed.Height));
        Assert.Equal(255, fitted.Pixels[(((10 * 20) + 10) * 4) + 3]);
        Assert.Equal(0, fitted.Pixels[3]);
        Assert.Equal(0, fitted.Pixels[(((19 * 20) + 19) * 4) + 3]);
    }

    /// <summary>A PNG whose rows cycle through the five filters (CRCs left at zero: the reader does not check them).</summary>
    internal static byte[] Encode(byte[] pixels, int width, int height, byte colorType, int channels)
    {
        var stride = width * channels;
        var filtered = new byte[height * (stride + 1)];
        for (var y = 0; y < height; y++)
        {
            var filter = (byte)(y % 5);
            filtered[y * (stride + 1)] = filter;
            for (var i = 0; i < stride; i++)
            {
                int Pixel(int row, int column) => row < 0 || column < 0 ? 0 : pixels[(row * stride) + column];
                var (left, up, upLeft) = (Pixel(y, i - channels), Pixel(y - 1, i), Pixel(y - 1, i - channels));
                var estimate = left + up - upLeft;
                var paeth = Math.Abs(estimate - left) <= Math.Abs(estimate - up) && Math.Abs(estimate - left) <= Math.Abs(estimate - upLeft)
                    ? left
                    : Math.Abs(estimate - up) <= Math.Abs(estimate - upLeft) ? up : upLeft;
                var predictor = filter switch { 1 => left, 2 => up, 3 => (left + up) / 2, 4 => paeth, _ => 0 };
                filtered[(y * (stride + 1)) + 1 + i] = (byte)(pixels[(y * stride) + i] - predictor);
            }
        }

        using var compressed = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.Optimal, leaveOpen: true))
        {
            zlib.Write(filtered);
        }

        var header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        (header[8], header[9]) = (8, colorType);
        using var file = new MemoryStream();
        file.Write([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);
        var length = new byte[4];
        foreach (var (name, data) in new[] { ("IHDR", header), ("IDAT", compressed.ToArray()), ("IEND", Array.Empty<byte>()) })
        {
            BinaryPrimitives.WriteInt32BigEndian(length, data.Length);
            file.Write(length);
            file.Write(System.Text.Encoding.ASCII.GetBytes(name));
            file.Write(data);
            file.Write(new byte[4]);
        }

        return file.ToArray();
    }
}
