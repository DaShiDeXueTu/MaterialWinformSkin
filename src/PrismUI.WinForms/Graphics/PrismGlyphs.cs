using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace PrismUI.WinForms.Graphics;

public enum PrismGlyph
{
    None,
    Home,
    Palette,
    Sliders,
    Components,
    List,
    Search,
    Settings,
    Check,
    Close,
    ChevronRight,
    ChevronDown,
    Sun,
    Moon,
    Info,
    Warning,
    Error,
    Success,
    Add,
    Remove,
    Eye,
    EyeOff,
    Bell,
    Sparkles,
    Layers,
    Menu,
    Minimize,
    Maximize,
    Restore
}

/// <summary>
/// Stroke-based vector icon engine inspired by prism_ui's GlyphPainter.
/// </summary>
public static class PrismGlyphPainter
{
    public static void Draw(System.Drawing.Graphics g, PrismGlyph glyph, RectangleF bounds, Color color, float strokeWidth = 1.8f)
    {
        if (glyph == PrismGlyph.None) return;

        var state = g.Save();
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float x = bounds.X;
        float y = bounds.Y;
        float w = bounds.Width;
        float h = bounds.Height;
        float cx = x + w * 0.5f;
        float cy = y + h * 0.5f;

        using var pen = new Pen(color, strokeWidth)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };
        using var brush = new SolidBrush(color);

        switch (glyph)
        {
            case PrismGlyph.Home:
                g.DrawLines(pen, new[]
                {
                    new PointF(x + w * 0.14f, y + h * 0.46f),
                    new PointF(cx, y + h * 0.14f),
                    new PointF(x + w * 0.86f, y + h * 0.46f)
                });
                g.DrawLines(pen, new[]
                {
                    new PointF(x + w * 0.24f, y + h * 0.40f),
                    new PointF(x + w * 0.24f, y + h * 0.84f),
                    new PointF(x + w * 0.76f, y + h * 0.84f),
                    new PointF(x + w * 0.76f, y + h * 0.40f)
                });
                break;

            case PrismGlyph.Palette:
                g.DrawEllipse(pen, x + w * 0.14f, y + h * 0.14f, w * 0.72f, h * 0.72f);
                g.FillEllipse(brush, x + w * 0.30f, y + h * 0.32f, w * 0.12f, h * 0.12f);
                g.FillEllipse(brush, x + w * 0.54f, y + h * 0.28f, w * 0.12f, h * 0.12f);
                g.FillEllipse(brush, x + w * 0.60f, y + h * 0.52f, w * 0.12f, h * 0.12f);
                g.FillEllipse(brush, x + w * 0.34f, y + h * 0.58f, w * 0.12f, h * 0.12f);
                break;

            case PrismGlyph.Sliders:
                g.DrawLine(pen, x + w * 0.16f, y + h * 0.28f, x + w * 0.84f, y + h * 0.28f);
                g.DrawLine(pen, x + w * 0.16f, y + h * 0.50f, x + w * 0.84f, y + h * 0.50f);
                g.DrawLine(pen, x + w * 0.16f, y + h * 0.72f, x + w * 0.84f, y + h * 0.72f);
                g.FillEllipse(brush, x + w * 0.30f, y + h * 0.20f, w * 0.16f, h * 0.16f);
                g.FillEllipse(brush, x + w * 0.56f, y + h * 0.42f, w * 0.16f, h * 0.16f);
                g.FillEllipse(brush, x + w * 0.26f, y + h * 0.64f, w * 0.16f, h * 0.16f);
                break;

            case PrismGlyph.Components:
                float bSize = w * 0.30f;
                g.DrawRectangle(pen, x + w * 0.15f, y + h * 0.15f, bSize, bSize);
                g.DrawRectangle(pen, x + w * 0.55f, y + h * 0.15f, bSize, bSize);
                g.DrawRectangle(pen, x + w * 0.15f, y + h * 0.55f, bSize, bSize);
                g.DrawEllipse(pen, x + w * 0.55f, y + h * 0.55f, bSize, bSize);
                break;

            case PrismGlyph.List:
                for (int i = 0; i < 3; i++)
                {
                    float ly = y + h * (0.26f + i * 0.24f);
                    g.FillEllipse(brush, x + w * 0.16f, ly - 1.5f, 3.2f, 3.2f);
                    g.DrawLine(pen, x + w * 0.32f, ly, x + w * 0.84f, ly);
                }
                break;

            case PrismGlyph.Search:
                g.DrawEllipse(pen, x + w * 0.16f, y + h * 0.16f, w * 0.50f, h * 0.50f);
                g.DrawLine(pen, x + w * 0.60f, y + h * 0.60f, x + w * 0.84f, y + h * 0.84f);
                break;

            case PrismGlyph.Settings:
                g.DrawEllipse(pen, x + w * 0.33f, y + h * 0.33f, w * 0.34f, h * 0.34f);
                for (int i = 0; i < 8; i++)
                {
                    double ang = i * Math.PI / 4.0;
                    float r1 = w * 0.29f;
                    float r2 = w * 0.40f;
                    g.DrawLine(pen,
                        cx + (float)Math.Cos(ang) * r1, cy + (float)Math.Sin(ang) * r1,
                        cx + (float)Math.Cos(ang) * r2, cy + (float)Math.Sin(ang) * r2);
                }
                break;

            case PrismGlyph.Check:
                g.DrawLines(pen, new[]
                {
                    new PointF(x + w * 0.20f, y + h * 0.52f),
                    new PointF(x + w * 0.42f, y + h * 0.74f),
                    new PointF(x + w * 0.80f, y + h * 0.28f)
                });
                break;

            case PrismGlyph.Close:
                g.DrawLine(pen, x + w * 0.24f, y + h * 0.24f, x + w * 0.76f, y + h * 0.76f);
                g.DrawLine(pen, x + w * 0.76f, y + h * 0.24f, x + w * 0.24f, y + h * 0.76f);
                break;

            case PrismGlyph.ChevronRight:
                g.DrawLines(pen, new[]
                {
                    new PointF(x + w * 0.38f, y + h * 0.24f),
                    new PointF(x + w * 0.64f, cy),
                    new PointF(x + w * 0.38f, y + h * 0.76f)
                });
                break;

            case PrismGlyph.ChevronDown:
                g.DrawLines(pen, new[]
                {
                    new PointF(x + w * 0.24f, y + h * 0.38f),
                    new PointF(cx, y + h * 0.64f),
                    new PointF(x + w * 0.76f, y + h * 0.38f)
                });
                break;

            case PrismGlyph.Sun:
                g.DrawEllipse(pen, x + w * 0.30f, y + h * 0.30f, w * 0.40f, h * 0.40f);
                for (int i = 0; i < 8; i++)
                {
                    double ang = i * Math.PI / 4.0;
                    float r1 = w * 0.31f;
                    float r2 = w * 0.42f;
                    g.DrawLine(pen,
                        cx + (float)Math.Cos(ang) * r1, cy + (float)Math.Sin(ang) * r1,
                        cx + (float)Math.Cos(ang) * r2, cy + (float)Math.Sin(ang) * r2);
                }
                break;

            case PrismGlyph.Moon:
                using (var moonPath = new GraphicsPath())
                {
                    moonPath.AddArc(x + w * 0.16f, y + h * 0.16f, w * 0.68f, h * 0.68f, 45f, 250f);
                    g.DrawPath(pen, moonPath);
                }
                g.DrawArc(pen, x + w * 0.34f, y + h * 0.20f, w * 0.48f, h * 0.48f, 95f, 160f);
                break;

            case PrismGlyph.Info:
                g.DrawEllipse(pen, x + w * 0.14f, y + h * 0.14f, w * 0.72f, h * 0.72f);
                g.FillEllipse(brush, cx - 1.3f, y + h * 0.30f, 2.6f, 2.6f);
                g.DrawLine(pen, cx, y + h * 0.46f, cx, y + h * 0.70f);
                break;

            case PrismGlyph.Warning:
                g.DrawPolygon(pen, new[]
                {
                    new PointF(cx, y + h * 0.16f),
                    new PointF(x + w * 0.86f, y + h * 0.82f),
                    new PointF(x + w * 0.14f, y + h * 0.82f)
                });
                g.DrawLine(pen, cx, y + h * 0.40f, cx, y + h * 0.58f);
                g.FillEllipse(brush, cx - 1.2f, y + h * 0.68f, 2.4f, 2.4f);
                break;

            case PrismGlyph.Error:
                g.DrawEllipse(pen, x + w * 0.14f, y + h * 0.14f, w * 0.72f, h * 0.72f);
                g.DrawLine(pen, x + w * 0.36f, y + h * 0.36f, x + w * 0.64f, y + h * 0.64f);
                g.DrawLine(pen, x + w * 0.64f, y + h * 0.36f, x + w * 0.36f, y + h * 0.64f);
                break;

            case PrismGlyph.Success:
                g.DrawEllipse(pen, x + w * 0.14f, y + h * 0.14f, w * 0.72f, h * 0.72f);
                g.DrawLines(pen, new[]
                {
                    new PointF(x + w * 0.32f, y + h * 0.52f),
                    new PointF(x + w * 0.45f, y + h * 0.65f),
                    new PointF(x + w * 0.68f, y + h * 0.38f)
                });
                break;

            case PrismGlyph.Add:
                g.DrawLine(pen, cx, y + h * 0.22f, cx, y + h * 0.78f);
                g.DrawLine(pen, x + w * 0.22f, cy, x + w * 0.78f, cy);
                break;

            case PrismGlyph.Remove:
                g.DrawLine(pen, x + w * 0.22f, cy, x + w * 0.78f, cy);
                break;

            case PrismGlyph.Eye:
                g.DrawArc(pen, x + w * 0.12f, y + h * 0.24f, w * 0.76f, h * 0.52f, 200f, 140f);
                g.DrawArc(pen, x + w * 0.12f, y + h * 0.24f, w * 0.76f, h * 0.52f, 20f, 140f);
                g.DrawEllipse(pen, cx - w * 0.12f, cy - h * 0.12f, w * 0.24f, h * 0.24f);
                break;

            case PrismGlyph.EyeOff:
                g.DrawArc(pen, x + w * 0.12f, y + h * 0.24f, w * 0.76f, h * 0.52f, 200f, 140f);
                g.DrawLine(pen, x + w * 0.20f, y + h * 0.80f, x + w * 0.80f, y + h * 0.20f);
                break;

            case PrismGlyph.Bell:
                g.DrawArc(pen, x + w * 0.24f, y + h * 0.18f, w * 0.52f, h * 0.54f, 180f, 180f);
                g.DrawLine(pen, x + w * 0.24f, y + h * 0.45f, x + w * 0.18f, y + h * 0.72f);
                g.DrawLine(pen, x + w * 0.76f, y + h * 0.45f, x + w * 0.82f, y + h * 0.72f);
                g.DrawLine(pen, x + w * 0.16f, y + h * 0.72f, x + w * 0.84f, y + h * 0.72f);
                g.DrawArc(pen, cx - w * 0.10f, y + h * 0.70f, w * 0.20f, h * 0.14f, 0f, 180f);
                break;

            case PrismGlyph.Sparkles:
                DrawStar4(g, pen, cx, cy, w * 0.34f);
                break;

            case PrismGlyph.Layers:
                g.DrawPolygon(pen, new[]
                {
                    new PointF(cx, y + h * 0.16f),
                    new PointF(x + w * 0.84f, y + h * 0.36f),
                    new PointF(cx, y + h * 0.56f),
                    new PointF(x + w * 0.16f, y + h * 0.36f)
                });
                g.DrawLines(pen, new[]
                {
                    new PointF(x + w * 0.16f, y + h * 0.58f),
                    new PointF(cx, y + h * 0.78f),
                    new PointF(x + w * 0.84f, y + h * 0.58f)
                });
                break;

            case PrismGlyph.Menu:
                g.DrawLine(pen, x + w * 0.18f, y + h * 0.28f, x + w * 0.82f, y + h * 0.28f);
                g.DrawLine(pen, x + w * 0.18f, cy, x + w * 0.82f, cy);
                g.DrawLine(pen, x + w * 0.18f, y + h * 0.72f, x + w * 0.82f, y + h * 0.72f);
                break;

            case PrismGlyph.Minimize:
                g.DrawLine(pen, x + w * 0.24f, cy, x + w * 0.76f, cy);
                break;

            case PrismGlyph.Maximize:
                g.DrawRectangle(pen, x + w * 0.24f, y + h * 0.24f, w * 0.52f, h * 0.52f);
                break;

            case PrismGlyph.Restore:
                g.DrawRectangle(pen, x + w * 0.22f, y + h * 0.32f, w * 0.44f, h * 0.44f);
                g.DrawLines(pen, new[]
                {
                    new PointF(x + w * 0.34f, y + h * 0.32f),
                    new PointF(x + w * 0.34f, y + h * 0.22f),
                    new PointF(x + w * 0.76f, y + h * 0.22f),
                    new PointF(x + w * 0.76f, y + h * 0.64f),
                    new PointF(x + w * 0.66f, y + h * 0.64f)
                });
                break;
        }

        g.Restore(state);
    }

    private static void DrawStar4(System.Drawing.Graphics g, Pen pen, float cx, float cy, float r)
    {
        float inner = r * 0.32f;
        var pts = new[]
        {
            new PointF(cx, cy - r),
            new PointF(cx + inner, cy - inner),
            new PointF(cx + r, cy),
            new PointF(cx + inner, cy + inner),
            new PointF(cx, cy + r),
            new PointF(cx - inner, cy + inner),
            new PointF(cx - r, cy),
            new PointF(cx - inner, cy - inner)
        };
        g.DrawPolygon(pen, pts);
    }
}
