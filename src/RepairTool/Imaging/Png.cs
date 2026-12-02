using System.Buffers.Binary;
using System.IO.Compression;

namespace RepairTool.Imaging;

/// <summary>Reads 8-bit, non-interlaced PNG images (grey, grey+alpha, RGB, RGBA, palette) into RGBA.</summary>
internal static class Png
{
    private static readonly byte[] Signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private enum ColorType : byte
    {
        Grey = 0,
        Rgb = 2,
        Palette = 3,
        GreyAlpha = 4,
        Rgba = 6,
    }

    /// <exception cref="InvalidDataException">Not a PNG, or a variant this reader does not handle.</exception>
    public static RgbaImage Read(ReadOnlySpan<byte> file)
    {
        if (file.Length < Signature.Length || !file[..Signature.Length].SequenceEqual(Signature))
        {
            throw new InvalidDataException("Not a PNG file.");
        }

        var (width, height, type) = (0, 0, ColorType.Rgba);
        byte[] palette = [], transparency = [];
        using var compressed = new MemoryStream();
        for (var position = Signature.Length; position + 12 <= file.Length;)
        {
            var length = BinaryPrimitives.ReadInt32BigEndian(file[position..]);
            if (length < 0 || position + 12L + length > file.Length)
            {
                throw new InvalidDataException("PNG chunk lies outside the file.");
            }

            var name = System.Text.Encoding.ASCII.GetString(file.Slice(position + 4, 4));
            var data = file.Slice(position + 8, length);
            position += 12 + length;
            switch (name)
            {
                case "IHDR":
                    (width, height, type) = Header(data);
                    break;
                case "PLTE":
                    palette = data.ToArray();
                    break;
                case "tRNS":
                    transparency = data.ToArray();
                    break;
                case "IDAT":
                    compressed.Write(data);
                    break;
                case "IEND":
                    position = file.Length;
                    break;
            }
        }

        if (width == 0)
        {
            throw new InvalidDataException("PNG without header.");
        }

        var channels = type switch
        {
            ColorType.Grey or ColorType.Palette => 1,
            ColorType.GreyAlpha => 2,
            ColorType.Rgb => 3,
            _ => 4,
        };
        var raw = Unfilter(Inflate(compressed), width, height, channels);
        return new RgbaImage(width, height, ToRgba(raw, width * height, type, palette, transparency));
    }

    private static (int Width, int Height, ColorType Type) Header(ReadOnlySpan<byte> data)
    {
        var (width, height) = (BinaryPrimitives.ReadInt32BigEndian(data), BinaryPrimitives.ReadInt32BigEndian(data[4..]));
        var (depth, type, interlace) = (data[8], (ColorType)data[9], data[12]);
        if (depth != 8 || interlace != 0 || !Enum.IsDefined(type) || width <= 0 || height <= 0 || width > 8192 || height > 8192)
        {
            throw new InvalidDataException($"PNG {width}×{height}, depth {depth}, colour type {(int)type}, interlace {interlace}: " +
                                           "only 8-bit non-interlaced images up to 8192 pixels are read.");
        }

        return (width, height, type);
    }

    private static byte[] Inflate(MemoryStream compressed)
    {
        compressed.Position = 0;
        using var zlib = new ZLibStream(compressed, CompressionMode.Decompress);
        using var result = new MemoryStream();
        zlib.CopyTo(result);
        return result.ToArray();
    }

    /// <summary>Undoes the per-row filters (none, sub, up, average, Paeth).</summary>
    private static byte[] Unfilter(byte[] data, int width, int height, int channels)
    {
        var stride = width * channels;
        if (data.Length < height * (stride + 1))
        {
            throw new InvalidDataException("PNG image data is truncated.");
        }

        var result = new byte[height * stride];
        var none = new byte[stride];
        for (var y = 0; y < height; y++)
        {
            var filter = data[y * (stride + 1)];
            var source = data.AsSpan((y * (stride + 1)) + 1, stride);
            var row = result.AsSpan(y * stride, stride);
            ReadOnlySpan<byte> above = y == 0 ? none : result.AsSpan((y - 1) * stride, stride);
            for (var i = 0; i < stride; i++)
            {
                var left = i >= channels ? row[i - channels] : 0;
                var up = above[i];
                var upLeft = i >= channels ? above[i - channels] : 0;
                row[i] = (byte)(source[i] + filter switch
                {
                    0 => 0,
                    1 => left,
                    2 => up,
                    3 => (left + up) / 2,
                    4 => Paeth(left, up, upLeft),
                    _ => throw new InvalidDataException($"PNG row filter {filter} is unknown."),
                });
            }
        }

        return result;
    }

    private static int Paeth(int left, int up, int upLeft)
    {
        var estimate = left + up - upLeft;
        var (dl, du, dul) = (Math.Abs(estimate - left), Math.Abs(estimate - up), Math.Abs(estimate - upLeft));
        return dl <= du && dl <= dul ? left : du <= dul ? up : upLeft;
    }

    private static byte[] ToRgba(byte[] raw, int pixels, ColorType type, byte[] palette, byte[] transparency)
    {
        var rgba = new byte[pixels * 4];
        for (var i = 0; i < pixels; i++)
        {
            var pixel = rgba.AsSpan(i * 4, 4);
            switch (type)
            {
                case ColorType.Grey:
                    (pixel[0], pixel[1], pixel[2], pixel[3]) = (raw[i], raw[i], raw[i], 255);
                    break;
                case ColorType.GreyAlpha:
                    (pixel[0], pixel[1], pixel[2], pixel[3]) = (raw[i * 2], raw[i * 2], raw[i * 2], raw[(i * 2) + 1]);
                    break;
                case ColorType.Rgb:
                    (pixel[0], pixel[1], pixel[2], pixel[3]) = (raw[i * 3], raw[(i * 3) + 1], raw[(i * 3) + 2], 255);
                    break;
                case ColorType.Palette:
                    var entry = raw[i];
                    if ((entry * 3) + 2 >= palette.Length)
                    {
                        throw new InvalidDataException($"PNG palette has no entry {entry}.");
                    }

                    (pixel[0], pixel[1], pixel[2]) = (palette[entry * 3], palette[(entry * 3) + 1], palette[(entry * 3) + 2]);
                    pixel[3] = entry < transparency.Length ? transparency[entry] : (byte)255;
                    break;
                default:
                    raw.AsSpan(i * 4, 4).CopyTo(pixel);
                    break;
            }
        }

        return rgba;
    }
}
