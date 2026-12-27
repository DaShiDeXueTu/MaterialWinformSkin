using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PrismUI.WinForms.Graphics;

public static class PrismGraphics
{
    public const TextFormatFlags DefaultTextFlags =
        TextFormatFlags.NoPrefix |
        TextFormatFlags.NoPadding |
        TextFormatFlags.SingleLine |
        TextFormatFlags.PreserveGraphicsClipping;

    public static GraphicsPath CreateRoundedRectPath(RectangleF rect, float radius)
    {
        return CreateRoundedRectPath(rect, radius, radius, radius, radius);
    }

    public static GraphicsPath CreateRoundedRectPath(
        RectangleF rect,
        float topLeft,
        float topRight,
        float bottomRight,
        float bottomLeft)
    {
        var path = new GraphicsPath();
        if (rect.Width <= 0 || rect.Height <= 0)
            return path;

        float maxR = Math.Min(rect.Width, rect.Height) / 2f;
        float tl = Math.Clamp(topLeft, 0f, maxR);
        float tr = Math.Clamp(topRight, 0f, maxR);
        float br = Math.Clamp(bottomRight, 0f, maxR);
        float bl = Math.Clamp(bottomLeft, 0f, maxR);

        if (tl <= 0.1f && tr <= 0.1f && br <= 0.1f && bl <= 0.1f)
        {
            path.AddRectangle(rect);
            return path;
        }

        if (tl > 0.1f)
            path.AddArc(rect.X, rect.Y, tl * 2f, tl * 2f, 180f, 90f);
        else
            path.AddLine(rect.X, rect.Y, rect.X, rect.Y);

        if (tr > 0.1f)
            path.AddArc(rect.Right - tr * 2f, rect.Y, tr * 2f, tr * 2f, 270f, 90f);
        else
            path.AddLine(rect.Right, rect.Y, rect.Right, rect.Y);

        if (br > 0.1f)
            path.AddArc(rect.Right - br * 2f, rect.Bottom - br * 2f, br * 2f, br * 2f, 0f, 90f);
        else
            path.AddLine(rect.Right, rect.Bottom, rect.Right, rect.Bottom);

        if (bl > 0.1f)
            path.AddArc(rect.X, rect.Bottom - bl * 2f, bl * 2f, bl * 2f, 90f, 90f);
        else
            path.AddLine(rect.X, rect.Bottom, rect.X, rect.Bottom);

        path.CloseFigure();
        return path;
    }

    public static void DrawSoftShadow(
        System.Drawing.Graphics g,
        RectangleF rect,
        float radius,
        int elevation,
        bool isDark)
    {
        if (elevation <= 0) return;

        int layers = Math.Clamp(elevation, 1, 6);
        int baseAlpha = isDark ? 28 : 14;

        for (int i = layers; i >= 1; i--)
        {
            float spread = i * 1.15f;
            float offsetY = i * 0.95f;
            var shadowRect = new RectangleF(
                rect.X - spread * 0.45f,
                rect.Y + offsetY - spread * 0.2f,
                rect.Width + spread * 0.9f,
                rect.Height + spread * 0.75f);

            int alpha = Math.Max(2, baseAlpha - i * 2);
            using var path = CreateRoundedRectPath(shadowRect, radius + spread * 0.4f);
            using var brush = new SolidBrush(Color.FromArgb(alpha, 0, 0, 0));
            g.FillPath(brush, path);
        }
    }

    public static Color Blend(Color background, Color overlay, float overlayAlpha)
    {
        overlayAlpha = Math.Clamp(overlayAlpha, 0f, 1f);
        int r = (int)Math.Round(background.R * (1f - overlayAlpha) + overlay.R * overlayAlpha);
        int g = (int)Math.Round(background.G * (1f - overlayAlpha) + overlay.G * overlayAlpha);
        int b = (int)Math.Round(background.B * (1f - overlayAlpha) + overlay.B * overlayAlpha);
        return Color.FromArgb(background.A, Math.Clamp(r, 0, 255), Math.Clamp(g, 0, 255), Math.Clamp(b, 0, 255));
    }

    public static Color WithAlpha(Color color, int alpha) =>
        Color.FromArgb(Math.Clamp(alpha, 0, 255), color.R, color.G, color.B);

    public static void DrawRipple(
        System.Drawing.Graphics g,
        GraphicsPath clipPath,
        PointF center,
        float progress,
        float maxRadius,
        Color rippleColor)
    {
        if (progress <= 0f || progress >= 1f) return;

        var state = g.Save();
        g.SetClip(clipPath, CombineMode.Intersect);

        float r = maxRadius * (0.15f + 0.85f * progress);
        float alphaFactor = progress < 0.5f ? 1f : 1f - (progress - 0.5f) * 2f;
        int alpha = (int)(rippleColor.A * alphaFactor);
        if (alpha > 0)
        {
            using var brush = new SolidBrush(Color.FromArgb(alpha, rippleColor.R, rippleColor.G, rippleColor.B));
            g.FillEllipse(brush, center.X - r, center.Y - r, r * 2f, r * 2f);
        }

        g.Restore(state);
    }

    /// <summary>
    /// Configures crisp anti-aliased vector rendering without subpixel 1px border blur.
    /// </summary>
    public static void ConfigureHighQuality(System.Drawing.Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.Default;
        g.CompositingQuality = CompositingQuality.HighQuality;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
    }

    /// <summary>
    /// Measures text with native GDI ClearType metrics for pixel-exact alignment.
    /// </summary>
    public static Size MeasureTextCrisp(System.Drawing.Graphics g, string text, Font font)
    {
        if (string.IsNullOrEmpty(text)) return Size.Empty;
        return TextRenderer.MeasureText(g, text, font, new Size(int.MaxValue, int.MaxValue), DefaultTextFlags);
    }

    /// <summary>
    /// Draws pixel-sharp ClearType text at integer-snapped coordinates.
    /// </summary>
    public static void DrawTextCrisp(System.Drawing.Graphics g, string text, Font font, PointF location, Color color)
    {
        if (string.IsNullOrEmpty(text)) return;
        var pt = new Point((int)Math.Round(location.X), (int)Math.Round(location.Y));
        TextRenderer.DrawText(g, text, font, pt, color, DefaultTextFlags);
    }
}
