using System.Collections.Generic;
using System.Drawing;

namespace PrismUI.WinForms.Theme.ColorEngine;

public sealed class TonalPalette
{
    public double Hue { get; }
    public double Chroma { get; }

    private readonly Dictionary<int, int> _cache = new();

    private TonalPalette(double hue, double chroma)
    {
        Hue = hue;
        Chroma = chroma;
    }

    public static TonalPalette Of(double hue, double chroma) => new(hue, chroma);

    public static TonalPalette FromHct(Hct hct) => new(hct.Hue, hct.Chroma);

    public int GetArgb(int tone)
    {
        if (_cache.TryGetValue(tone, out int cached))
            return cached;

        int argb = Hct.From(Hue, Chroma, tone).Argb;
        _cache[tone] = argb;
        return argb;
    }

    public Color GetColor(int tone) => Color.FromArgb(GetArgb(tone));
}
