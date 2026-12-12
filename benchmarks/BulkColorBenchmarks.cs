extern alias Current;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using SkiaSharp;
using Bitmap = Current::Tedd.Maui.WriteableBitmap;

namespace Tedd.Benchmarks;

[MemoryDiagnoser]
public class BulkColorBenchmarks
{
    private SKColor[] _colors = null!;
    private uint[] _pixels = null!;

    [Params(4096, 1920 * 1080)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _colors = new SKColor[Count];
        new Random(741).NextBytes(MemoryMarshal.AsBytes(_colors.AsSpan()));
        _pixels = new uint[Count];
        PerPixel();
        var expected = _pixels.ToArray();
        Array.Clear(_pixels);
        Bulk();
        if (!_pixels.AsSpan().SequenceEqual(expected))
            throw new InvalidOperationException("Bulk conversion differs from FromColor.");
    }

    [Benchmark(Baseline = true)]
    public void PerPixel()
    {
        ReadOnlySpan<SKColor> colors = _colors;
        Span<uint> pixels = _pixels;
        for (var i = 0; i < colors.Length; i++)
            pixels[i] = Bitmap.FromColor(colors[i]);
    }

    [Benchmark]
    public void Bulk() => Bitmap.FromColors(_colors, _pixels);
}
