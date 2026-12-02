namespace RepairTool.Imaging;

/// <summary>An 8-bit RGBA image, pixels row by row (straight alpha).</summary>
internal sealed class RgbaImage
{
    public RgbaImage(int width, int height, byte[] pixels)
    {
        ArgumentNullException.ThrowIfNull(pixels);
        if (width <= 0 || height <= 0 || pixels.Length != width * height * 4)
        {
            throw new ArgumentException($"{pixels.Length} bytes for a {width}×{height} RGBA image.", nameof(pixels));
        }

        (Width, Height, Pixels) = (width, height, pixels);
    }

    public int Width { get; }

    public int Height { get; }

    public byte[] Pixels { get; }

    /// <summary>The part whose alpha exceeds <paramref name="threshold"/>: faint halos at the edges do not count.</summary>
    public RgbaImage Trimmed(byte threshold)
    {
        var (left, top, right, bottom) = (Width, Height, -1, -1);
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                if (Pixels[(((y * Width) + x) * 4) + 3] > threshold)
                {
                    (left, top, right, bottom) = (Math.Min(left, x), Math.Min(top, y), Math.Max(right, x), Math.Max(bottom, y));
                }
            }
        }

        if (right < 0)
        {
            throw new InvalidDataException("The image is fully transparent.");
        }

        var (width, height) = (right - left + 1, bottom - top + 1);
        var pixels = new byte[width * height * 4];
        for (var y = 0; y < height; y++)
        {
            Pixels.AsSpan((((top + y) * Width) + left) * 4, width * 4).CopyTo(pixels.AsSpan(y * width * 4));
        }

        return new RgbaImage(width, height, pixels);
    }

    /// <summary>
    /// Scaled (keeping its proportions) into a <paramref name="width"/>×<paramref name="height"/> canvas less a
    /// <paramref name="margin"/> fraction on each side, centred on transparent black.
    /// </summary>
    public RgbaImage Fitted(int width, int height, float margin)
    {
        var scale = Math.Min(width * (1 - (2 * margin)) / Width, height * (1 - (2 * margin)) / Height);
        var (scaledWidth, scaledHeight) = (Math.Max(1, (int)MathF.Round(Width * scale)), Math.Max(1, (int)MathF.Round(Height * scale)));
        var scaled = Resampled(scaledWidth, scaledHeight);
        var canvas = new byte[width * height * 4];
        var (left, top) = ((width - scaledWidth) / 2, (height - scaledHeight) / 2);
        for (var y = 0; y < scaledHeight; y++)
        {
            scaled.AsSpan(y * scaledWidth * 4, scaledWidth * 4).CopyTo(canvas.AsSpan((((top + y) * width) + left) * 4));
        }

        return new RgbaImage(width, height, canvas);
    }

    /// <summary>Area-weighted resampling on premultiplied alpha, so that transparent pixels do not darken the edges.</summary>
    private byte[] Resampled(int width, int height)
    {
        var premultiplied = new float[Width * Height * 4];
        for (var i = 0; i < Width * Height; i++)
        {
            var alpha = Pixels[(i * 4) + 3] / 255f;
            for (var c = 0; c < 3; c++)
            {
                premultiplied[(i * 4) + c] = Pixels[(i * 4) + c] * alpha;
            }

            premultiplied[(i * 4) + 3] = Pixels[(i * 4) + 3];
        }

        var horizontal = Pass(premultiplied, Width, Height, width, horizontalPass: true);
        var both = Pass(horizontal, width, Height, height, horizontalPass: false);
        var result = new byte[width * height * 4];
        for (var i = 0; i < width * height; i++)
        {
            var alpha = both[(i * 4) + 3];
            for (var c = 0; c < 3; c++)
            {
                result[(i * 4) + c] = alpha < 0.5f ? (byte)0 : ToByte(both[(i * 4) + c] * 255f / alpha);
            }

            result[(i * 4) + 3] = ToByte(alpha);
        }

        return result;
    }

    /// <summary>Resamples one axis: each target pixel averages the source span it covers, partial pixels weighted.</summary>
    private static float[] Pass(float[] source, int width, int height, int target, bool horizontalPass)
    {
        var (sourceLength, lines) = horizontalPass ? (width, height) : (height, width);
        var result = new float[(horizontalPass ? target * height : width * target) * 4];
        var ratio = (float)sourceLength / target;
        Span<float> sum = stackalloc float[4];
        for (var line = 0; line < lines; line++)
        {
            for (var t = 0; t < target; t++)
            {
                var (from, to) = (t * ratio, (t + 1) * ratio);
                sum.Clear();
                for (var s = (int)from; s < Math.Min(sourceLength, (int)MathF.Ceiling(to)); s++)
                {
                    var weight = MathF.Min(to, s + 1) - MathF.Max(from, s);
                    var index = (horizontalPass ? (line * width) + s : (s * width) + line) * 4;
                    for (var c = 0; c < 4; c++)
                    {
                        sum[c] += source[index + c] * weight;
                    }
                }

                var output = (horizontalPass ? (line * target) + t : (t * width) + line) * 4;
                for (var c = 0; c < 4; c++)
                {
                    result[output + c] = sum[c] / ratio;
                }
            }
        }

        return result;
    }

    private static byte ToByte(float value) => (byte)Math.Clamp((int)MathF.Round(value), 0, 255);
}
