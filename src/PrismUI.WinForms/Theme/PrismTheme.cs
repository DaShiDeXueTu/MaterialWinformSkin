using System;
using System.Drawing;
using PrismUI.WinForms.Theme.ColorEngine;

namespace PrismUI.WinForms.Theme;

public static class AppCorner
{
    public const float None = 0f;
    public const float Xs = 4f;
    public const float Sm = 8f;
    public const float Md = 14f;
    public const float Lg = 18f;
    public const float Xl = 24f;
    public const float Xxl = 28f;
    public const float ListGroup = 20f;
    public const float Full = 999f;
}

public enum TextScale
{
    Display,
    LargeTitle,
    Title1,
    PageTitle,
    Title2,
    Title3,
    Headline,
    Body,
    Callout,
    Subheadline,
    Footnote,
    Caption1,
    Caption2
}

public static class PrismTypography
{
    private const string DefaultFamily = "Segoe UI";

    public static Font GetFont(TextScale scale, bool emphasized = false)
    {
        float size = scale switch
        {
            TextScale.Display => 28f,
            TextScale.LargeTitle => 24f,
            TextScale.Title1 => 21f,
            TextScale.PageTitle => 18f,
            TextScale.Title2 => 16.5f,
            TextScale.Title3 => 15f,
            TextScale.Headline => 11.5f,
            TextScale.Body => 10.5f,
            TextScale.Callout => 10f,
            TextScale.Subheadline => 9.5f,
            TextScale.Footnote => 8.75f,
            TextScale.Caption1 => 8.25f,
            TextScale.Caption2 => 7.75f,
            _ => 10.5f
        };

        FontStyle style = (scale is TextScale.Display or TextScale.LargeTitle or TextScale.Title1 or TextScale.Title2)
            ? FontStyle.Bold
            : (emphasized || scale is TextScale.PageTitle or TextScale.Headline)
                ? FontStyle.Bold
                : FontStyle.Regular;

        return new Font(DefaultFamily, size, style, GraphicsUnit.Point);
    }
}

public interface IPrismThemed
{
    void ApplyTheme(ColorScheme scheme);
}

public static class ThemeManager
{
    private static ColorScheme _current = ColorScheme.FromSeed(
        Color.FromArgb(0x00, 0x7A, 0xFF),
        Brightness.Light,
        ColorStyle.Vivid);

    public static ColorScheme Current => _current;

    public static event EventHandler<ColorScheme>? ThemeChanged;

    public static void SetTheme(Color seedColor, Brightness brightness, ColorStyle style)
    {
        _current = ColorScheme.FromSeed(seedColor, brightness, style);
        ThemeChanged?.Invoke(null, _current);
    }

    public static void SetTheme(ColorScheme scheme)
    {
        _current = scheme ?? throw new ArgumentNullException(nameof(scheme));
        ThemeChanged?.Invoke(null, _current);
    }

    public static void ToggleBrightness()
    {
        var next = _current.Brightness == Brightness.Light ? Brightness.Dark : Brightness.Light;
        SetTheme(_current.SeedColor, next, _current.Style);
    }

    public static void SetStyle(ColorStyle style) =>
        SetTheme(_current.SeedColor, _current.Brightness, style);

    public static void SetSeedColor(Color seedColor) =>
        SetTheme(seedColor, _current.Brightness, _current.Style);
}
