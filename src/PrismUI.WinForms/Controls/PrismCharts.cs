using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using PrismUI.WinForms.Graphics;
using PrismUI.WinForms.Theme;

namespace PrismUI.WinForms.Controls;

public sealed class ProportionSegment
{
    public string Label { get; init; } = string.Empty;
    public float Value { get; init; }
    public Color? Color { get; init; }
}

/// <summary>
/// DPI-aware multi-segment rounded proportion bar inspired by prism_ui's ProportionBar.
/// </summary>
public class PrismProportionBar : PrismControlBase
{
    private readonly List<ProportionSegment> _segments = new();

    public PrismProportionBar()
    {
        Size = PrismDpi.ScaleSize(this, 320, 56);
        Font = PrismTypography.GetFont(TextScale.Caption1);
    }

    protected override void OnDpiScaleChanged()
    {
        Height = S(56);
    }

    public void SetSegments(params ProportionSegment[] segments)
    {
        _segments.Clear();
        _segments.AddRange(segments);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);
        if (_segments.Count == 0) return;

        float total = _segments.Sum(s => Math.Max(0f, s.Value));
        if (total <= 0f) return;

        Color[] fallbacks = { Scheme.Primary, Scheme.Tertiary, Scheme.Secondary, Scheme.PrimaryContainer };
        float barH = Sf(12f);
        float gap = Sf(4f);
        float pad = Sf(2f);
        float totalGap = gap * Math.Max(0, _segments.Count - 1);
        float availW = Math.Max(1f, Width - pad * 2f - totalGap);
        float x = pad;

        for (int i = 0; i < _segments.Count; i++)
        {
            var seg = _segments[i];
            float w = availW * (Math.Max(0f, seg.Value) / total);
            if (w < 2f) continue;

            Color c = seg.Color ?? fallbacks[i % fallbacks.Length];
            using var path = PrismGraphics.CreateRoundedRectPath(new RectangleF(x, Sf(4f), w, barH), barH / 2f);
            using var brush = new SolidBrush(c);
            g.FillPath(brush, path);
            x += w + gap;
        }

        // Wrapping legend row so it never clips on narrow widths or high DPI
        float lx = pad;
        float ly = Sf(24f);
        float dotSize = Sf(8f);
        float lineH = g.MeasureString("Ag", Font, new PointF(0, 0), StringFormat.GenericTypographic).Height + Sf(4f);

        for (int i = 0; i < _segments.Count; i++)
        {
            var seg = _segments[i];
            Color c = seg.Color ?? fallbacks[i % fallbacks.Length];
            string txt = $"{seg.Label} {Math.Round(seg.Value / total * 100f)}%";
            var sz = g.MeasureString(txt, Font, new PointF(0, 0), StringFormat.GenericTypographic);
            float itemW = dotSize + Sf(5f) + sz.Width + Sf(12f);

            if (lx > pad && lx + itemW > Width)
            {
                lx = pad;
                ly += lineH;
            }

            using var dotBrush = new SolidBrush(c);
            g.FillEllipse(dotBrush, lx, ly + (sz.Height - dotSize) / 2f, dotSize, dotSize);
            using var tBrush = new SolidBrush(Scheme.OnSurfaceVariant);
            g.DrawString(txt, Font, tBrush, new PointF(lx + dotSize + Sf(5f), ly), StringFormat.GenericTypographic);
            lx += itemW;
        }
    }
}

/// <summary>
/// DPI-aware smooth Material 3 line chart with gradient fill, gridlines, and point markers.
/// </summary>
public class PrismLineChart : PrismControlBase
{
    private float[] _values = { 24, 38, 32, 56, 48, 72, 65, 88 };
    private string[] _labels = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun", "Now" };

    public PrismLineChart()
    {
        Size = PrismDpi.ScaleSize(this, 420, 180);
        Font = PrismTypography.GetFont(TextScale.Caption2);
    }

    public void SetData(float[] values, string[]? labels = null)
    {
        _values = values.Length > 0 ? values : new[] { 0f };
        _labels = labels ?? Array.Empty<string>();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);
        if (_values.Length < 2) return;

        float left = Sf(16f), right = Width - Sf(16f), top = Sf(14f), bottom = Height - Sf(28f);
        float chartW = right - left;
        float chartH = bottom - top;
        if (chartW <= 10 || chartH <= 10) return;

        float min = _values.Min();
        float max = _values.Max();
        if (Math.Abs(max - min) < 0.001f) { min -= 1f; max += 1f; }
        float padRange = (max - min) * 0.12f;
        min -= padRange;
        max += padRange;

        using (var gridPen = new Pen(PrismGraphics.WithAlpha(Scheme.OutlineVariant, 120), 1f) { DashStyle = DashStyle.Dash })
        {
            for (int i = 0; i <= 3; i++)
            {
                float gy = top + chartH * (i / 3f);
                g.DrawLine(gridPen, left, gy, right, gy);
            }
        }

        var pts = new PointF[_values.Length];
        for (int i = 0; i < _values.Length; i++)
        {
            float px = left + chartW * (i / (float)(_values.Length - 1));
            float norm = (_values[i] - min) / (max - min);
            float py = bottom - norm * chartH;
            pts[i] = new PointF(px, py);
        }

        using (var areaPath = new GraphicsPath())
        {
            areaPath.AddCurve(pts, 0.35f);
            areaPath.AddLine(pts[^1].X, bottom, pts[0].X, bottom);
            areaPath.CloseFigure();

            using var gradBrush = new LinearGradientBrush(
                new RectangleF(left, top, chartW, chartH),
                PrismGraphics.WithAlpha(Scheme.Primary, 72),
                PrismGraphics.WithAlpha(Scheme.Primary, 4),
                LinearGradientMode.Vertical);
            g.FillPath(gradBrush, areaPath);
        }

        using (var linePen = new Pen(Scheme.Primary, Math.Max(2f, Sf(2.4f))) { LineJoin = LineJoin.Round })
        {
            g.DrawCurve(linePen, pts, 0.35f);
        }

        float dotR = Sf(3.8f);
        using var dotFill = new SolidBrush(Scheme.SurfaceContainerLowest);
        using var dotStroke = new Pen(Scheme.Primary, Math.Max(1.6f, Sf(2f)));
        using var labelBrush = new SolidBrush(Scheme.OnSurfaceVariant);

        for (int i = 0; i < pts.Length; i++)
        {
            g.FillEllipse(dotFill, pts[i].X - dotR, pts[i].Y - dotR, dotR * 2f, dotR * 2f);
            g.DrawEllipse(dotStroke, pts[i].X - dotR, pts[i].Y - dotR, dotR * 2f, dotR * 2f);

            if (i < _labels.Length)
            {
                var sz = g.MeasureString(_labels[i], Font, new PointF(0, 0), StringFormat.GenericTypographic);
                g.DrawString(_labels[i], Font, labelBrush,
                    new PointF(pts[i].X - sz.Width / 2f, bottom + Sf(6f)),
                    StringFormat.GenericTypographic);
            }
        }
    }
}
