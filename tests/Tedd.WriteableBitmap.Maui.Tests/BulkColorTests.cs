using System.Runtime.InteropServices;
using SkiaSharp;
using Xunit;

namespace Tedd.Maui.Tests;

public sealed class BulkColorTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(31)]
    [InlineData(65536)]
    public void FromColorsRoundsEveryChannelAndPreservesSurroundingPixels(int count)
    {
        var colors = new SKColor[count];
        var expected = new uint[count];
        for (var i = 0; i < count; i++)
        {
            var alpha = (byte)(i >> 8);
            var color = new SKColor((byte)i, (byte)(i * 73), (byte)~i, alpha);
            colors[i] = color;
            uint Scale(byte channel) => (uint)((channel * alpha + 127) / 255);
            expected[i] = (Scale(color.Red) << SKImageInfo.PlatformColorRedShift)
                        | (Scale(color.Green) << SKImageInfo.PlatformColorGreenShift)
                        | (Scale(color.Blue) << SKImageInfo.PlatformColorBlueShift)
                        | ((uint)alpha << SKImageInfo.PlatformColorAlphaShift);
        }

        var pixels = new uint[count + 2];
        Array.Fill(pixels, uint.MaxValue);
        WriteableBitmap.FromColors(colors, pixels.AsSpan(1));
        Assert.Equal(uint.MaxValue, pixels[0]);
        Assert.Equal(uint.MaxValue, pixels[^1]);
        Assert.Equal(expected, pixels[1..^1]);

        var inPlace = MemoryMarshal.Cast<SKColor, uint>(colors.AsSpan());
        WriteableBitmap.FromColors(colors, inPlace);
        Assert.Equal(expected, inPlace.ToArray());
    }

    [Fact]
    public void FromColorsRejectsShortOrPartiallyOverlappingDestinationsBeforeWriting()
    {
        var colors = new SKColor[17];
        Array.Fill(colors, new SKColor(200, 100, 50, 128));
        var original = colors.ToArray();
        Assert.Throws<ArgumentException>(() => WriteableBitmap.FromColors(colors, new uint[16]));
        Assert.Throws<ArgumentException>(() => WriteableBitmap.FromColors(
            colors.AsSpan(0, 16), MemoryMarshal.Cast<SKColor, uint>(colors.AsSpan(1))));
        Assert.Equal(original, colors);
    }

}
