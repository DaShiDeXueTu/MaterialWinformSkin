using System;
using System.Drawing;

namespace PrismUI.WinForms.Theme.ColorEngine;

public enum Brightness
{
    Light,
    Dark
}

/// <summary>
/// Four Prism UI color styles that turn a single seed color into a complete theme.
/// </summary>
public enum ColorStyle
{
    /// <summary>Bold. Your color takes center stage as the accent.</summary>
    Vivid,
    /// <summary>Immersive. Backgrounds take on the hue of your color too.</summary>
    Tinted,
    /// <summary>Calm. A gentler, more muted take on your color.</summary>
    Soft,
    /// <summary>Pure. All the hue is gone, leaving only tone.</summary>
    Monochrome
}

/// <summary>
/// Material 3 + Prism UI semantic color roles.
/// </summary>
public sealed class ColorScheme
{
    public Brightness Brightness { get; init; }
    public ColorStyle Style { get; init; }
    public Color SeedColor { get; init; }

    public Color Primary { get; init; }
    public Color OnPrimary { get; init; }
    public Color PrimaryContainer { get; init; }
    public Color OnPrimaryContainer { get; init; }
    public Color PrimaryFixed { get; init; }

    public Color Secondary { get; init; }
    public Color OnSecondary { get; init; }
    public Color SecondaryContainer { get; init; }
    public Color OnSecondaryContainer { get; init; }

    public Color Tertiary { get; init; }
    public Color OnTertiary { get; init; }
    public Color TertiaryContainer { get; init; }
    public Color OnTertiaryContainer { get; init; }

    public Color Error { get; init; }
    public Color OnError { get; init; }
    public Color ErrorContainer { get; init; }
    public Color OnErrorContainer { get; init; }

    public Color Success { get; init; }
    public Color OnSuccess { get; init; }
    public Color SuccessContainer { get; init; }
    public Color Warning { get; init; }
    public Color OnWarning { get; init; }
    public Color WarningContainer { get; init; }

    public Color Surface { get; init; }
    public Color OnSurface { get; init; }
    public Color SurfaceBright { get; init; }
    public Color SurfaceContainerLowest { get; init; }
    public Color SurfaceContainerLow { get; init; }
    public Color SurfaceContainer { get; init; }
    public Color SurfaceContainerHigh { get; init; }
    public Color SurfaceContainerHighest { get; init; }
    public Color OnSurfaceVariant { get; init; }

    public Color Outline { get; init; }
    public Color OutlineVariant { get; init; }
    public Color Shadow { get; init; }
    public Color Scrim { get; init; }

    public Color InverseSurface { get; init; }
    public Color OnInverseSurface { get; init; }
    public Color InversePrimary { get; init; }

    public bool IsDark => Brightness == Brightness.Dark;

    public static ColorScheme FromSeed(
        Color seedColor,
        Brightness brightness = Brightness.Light,
        ColorStyle style = ColorStyle.Vivid)
    {
        bool dark = brightness == Brightness.Dark;
        Hct source = Hct.FromColor(seedColor);

        TonalPalette primaryPalette;
        TonalPalette secondaryPalette;
        TonalPalette tertiaryPalette;
        TonalPalette neutralPalette;
        TonalPalette neutralVariantPalette;
        TonalPalette errorPalette = TonalPalette.Of(25.0, 84.0);
        TonalPalette successPalette = TonalPalette.Of(145.0, 55.0);
        TonalPalette warningPalette = TonalPalette.Of(70.0, 72.0);

        switch (style)
        {
            case ColorStyle.Vivid:
            case ColorStyle.Tinted:
                primaryPalette = TonalPalette.Of(source.Hue, source.Chroma);
                secondaryPalette = TonalPalette.Of(source.Hue, Math.Max(source.Chroma - 32.0, source.Chroma * 0.5));
                tertiaryPalette = TonalPalette.Of(ColorMath.SanitizeDegreesDouble(source.Hue + 60.0), Math.Max(source.Chroma * 0.75, 24.0));
                neutralPalette = TonalPalette.Of(source.Hue, source.Chroma / 8.0);
                neutralVariantPalette = TonalPalette.Of(source.Hue, (source.Chroma / 8.0) + 4.0);
                break;

            case ColorStyle.Soft:
                primaryPalette = TonalPalette.Of(source.Hue, 36.0);
                secondaryPalette = TonalPalette.Of(source.Hue, 16.0);
                tertiaryPalette = TonalPalette.Of(ColorMath.SanitizeDegreesDouble(source.Hue + 60.0), 24.0);
                neutralPalette = TonalPalette.Of(source.Hue, 6.0);
                neutralVariantPalette = TonalPalette.Of(source.Hue, 8.0);
                break;

            case ColorStyle.Monochrome:
            default:
                primaryPalette = TonalPalette.Of(source.Hue, 0.0);
                secondaryPalette = TonalPalette.Of(source.Hue, 0.0);
                tertiaryPalette = TonalPalette.Of(source.Hue, 0.0);
                neutralPalette = TonalPalette.Of(source.Hue, 0.0);
                neutralVariantPalette = TonalPalette.Of(source.Hue, 0.0);
                break;
        }

        const double surfaceChroma = 3.0;
        const double paperChroma = 1.5;
        const double tintDivisor = 6.0;
        const double maxTintChroma = 10.0;
        const double primaryContainerChroma = 48.0;

        double? tint = style == ColorStyle.Tinted
            ? Math.Min(source.Chroma / tintDivisor, maxTintChroma)
            : null;

        Color Neutral(TonalPalette pal, double maxChroma, int tone)
        {
            double c = tint ?? Math.Min(pal.Chroma, maxChroma);
            return Hct.From(pal.Hue, c, tone).ToColor();
        }

        Color primary;
        Color onPrimary;

        if (style is ColorStyle.Vivid or ColorStyle.Tinted)
        {
            double accentTone = dark
                ? Math.Clamp(source.Tone + 3.0, 50.0, 75.0)
                : Math.Clamp(source.Tone, 35.0, 60.0);

            primary = Math.Abs(accentTone - source.Tone) < 0.5
                ? Color.FromArgb(255, seedColor)
                : Hct.From(source.Hue, source.Chroma, accentTone).ToColor();

            onPrimary = accentTone <= 60.0
                ? Color.White
                : TonalPalette.Of(source.Hue, source.Chroma).GetColor(10);
        }
        else if (style == ColorStyle.Monochrome)
        {
            primary = primaryPalette.GetColor(dark ? 90 : 10);
            onPrimary = primaryPalette.GetColor(dark ? 10 : 100);
        }
        else
        {
            primary = primaryPalette.GetColor(dark ? 80 : 40);
            onPrimary = primaryPalette.GetColor(dark ? 20 : 100);
        }

        var containerPal = TonalPalette.Of(primaryPalette.Hue, Math.Min(primaryPalette.Chroma, primaryContainerChroma));
        double paperMax = dark ? surfaceChroma : paperChroma;

        return new ColorScheme
        {
            Brightness = brightness,
            Style = style,
            SeedColor = seedColor,

            Primary = primary,
            OnPrimary = onPrimary,
            PrimaryContainer = style == ColorStyle.Monochrome
                ? primaryPalette.GetColor(dark ? 30 : 88)
                : containerPal.GetColor(dark ? 30 : 90),
            OnPrimaryContainer = style == ColorStyle.Monochrome
                ? primaryPalette.GetColor(dark ? 92 : 15)
                : containerPal.GetColor(dark ? 90 : 30),
            PrimaryFixed = primaryPalette.GetColor(90),

            Secondary = secondaryPalette.GetColor(dark ? 80 : 40),
            OnSecondary = secondaryPalette.GetColor(dark ? 20 : 100),
            SecondaryContainer = secondaryPalette.GetColor(dark ? 30 : 90),
            OnSecondaryContainer = secondaryPalette.GetColor(dark ? 90 : 10),

            Tertiary = tertiaryPalette.GetColor(dark ? 80 : 40),
            OnTertiary = tertiaryPalette.GetColor(dark ? 20 : 100),
            TertiaryContainer = tertiaryPalette.GetColor(dark ? 30 : 90),
            OnTertiaryContainer = tertiaryPalette.GetColor(dark ? 90 : 10),

            Error = errorPalette.GetColor(dark ? 80 : 40),
            OnError = errorPalette.GetColor(dark ? 20 : 100),
            ErrorContainer = errorPalette.GetColor(dark ? 30 : 90),
            OnErrorContainer = errorPalette.GetColor(dark ? 90 : 10),

            Success = successPalette.GetColor(dark ? 78 : 42),
            OnSuccess = successPalette.GetColor(dark ? 15 : 100),
            SuccessContainer = Hct.From(145, 22, dark ? 24 : 92).ToColor(),

            Warning = warningPalette.GetColor(dark ? 80 : 48),
            OnWarning = warningPalette.GetColor(dark ? 15 : 100),
            WarningContainer = Hct.From(70, 24, dark ? 25 : 92).ToColor(),

            Surface = Neutral(neutralPalette, paperMax, dark ? 6 : 96),
            OnSurface = neutralPalette.GetColor(dark ? 95 : 10),
            SurfaceBright = Neutral(neutralPalette, paperMax, dark ? 24 : 100),
            SurfaceContainerLowest = Neutral(neutralPalette, surfaceChroma, dark ? 4 : 100),
            SurfaceContainerLow = Neutral(neutralPalette, surfaceChroma, dark ? 11 : 98),
            SurfaceContainer = Neutral(neutralPalette, surfaceChroma, dark ? 14 : 93),
            SurfaceContainerHigh = Neutral(neutralPalette, surfaceChroma, dark ? 19 : 90),
            SurfaceContainerHighest = Neutral(neutralPalette, surfaceChroma, dark ? 24 : 86),
            OnSurfaceVariant = neutralVariantPalette.GetColor(dark ? 82 : 30),

            Outline = neutralVariantPalette.GetColor(dark ? 62 : 45),
            OutlineVariant = Neutral(neutralVariantPalette, 5.0, dark ? 30 : 78),
            Shadow = Color.FromArgb(dark ? 120 : 28, 0, 0, 0),
            Scrim = Color.FromArgb(128, 0, 0, 0),

            InverseSurface = neutralPalette.GetColor(dark ? 90 : 20),
            OnInverseSurface = neutralPalette.GetColor(dark ? 20 : 95),
            InversePrimary = primaryPalette.GetColor(dark ? 40 : 80)
        };
    }
}
