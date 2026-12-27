using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using PrismUI.WinForms.Graphics;
using PrismUI.WinForms.Theme;
using PrismUI.WinForms.Theme.ColorEngine;

namespace PrismUI.WinForms.Controls;

/// <summary>
/// Inset grouped list container inspired by prism_ui's InsetGroupedList.
/// </summary>
public class PrismListGroup : PrismContainerControlBase
{
    public PrismListGroup()
    {
        Padding = PrismDpi.ScalePadding(this, 1, 6, 1, 6);
        BackColor = ThemeManager.Current.SurfaceContainerLow;
    }

    protected override void OnDpiScaleChanged()
    {
        Padding = PrismDpi.ScalePadding(this, 1, 6, 1, 6);
    }

    public override void ApplyTheme(ColorScheme scheme)
    {
        BackColor = scheme.SurfaceContainerLow;
        base.ApplyTheme(scheme);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);

        Color parentBg = Parent?.BackColor ?? Scheme.Surface;
        if (parentBg == Color.Transparent) parentBg = Scheme.Surface;
        g.Clear(parentBg);

        var rect = new RectangleF(1, 1, Width - 3, Height - 3);
        using var path = PrismGraphics.CreateRoundedRectPath(rect, Sf(AppCorner.ListGroup));
        using var brush = new SolidBrush(Scheme.SurfaceContainerLow);
        g.FillPath(brush, path);

        using var border = new Pen(Scheme.OutlineVariant, Math.Max(1f, Sf(1f)));
        g.DrawPath(border, path);
    }
}

public enum GlyphTone
{
    Connection,
    Data,
    Settings,
    System,
    Error
}

/// <summary>
/// DPI-aware list row with optional GlyphBadge plate, title, subtitle, trailing value, and chevron.
/// </summary>
public class PrismListRow : PrismContainerControlBase
{
    private string _title = "List Row";
    private string _subtitle = string.Empty;
    private string _trailingText = string.Empty;
    private PrismGlyph _glyph = PrismGlyph.None;
    private GlyphTone _glyphTone = GlyphTone.Connection;
    private bool _showChevron = true;
    private bool _showSeparator = true;
    private bool _hovered;
    private bool _pressed;

    [DefaultValue("List Row")]
    public string Title
    {
        get => _title;
        set { _title = value ?? string.Empty; Invalidate(); }
    }

    [DefaultValue("")]
    public string Subtitle
    {
        get => _subtitle;
        set
        {
            _subtitle = value ?? string.Empty;
            UpdateRowHeight();
            Invalidate();
        }
    }

    [DefaultValue("")]
    public string TrailingText
    {
        get => _trailingText;
        set { _trailingText = value ?? string.Empty; Invalidate(); }
    }

    [DefaultValue(PrismGlyph.None)]
    public PrismGlyph Glyph
    {
        get => _glyph;
        set { _glyph = value; Invalidate(); }
    }

    [DefaultValue(GlyphTone.Connection)]
    public GlyphTone GlyphTone
    {
        get => _glyphTone;
        set { _glyphTone = value; Invalidate(); }
    }

    [DefaultValue(true)]
    public bool ShowChevron
    {
        get => _showChevron;
        set { _showChevron = value; Invalidate(); }
    }

    [DefaultValue(true)]
    public bool ShowSeparator
    {
        get => _showSeparator;
        set { _showSeparator = value; Invalidate(); }
    }

    public PrismListRow()
    {
        Dock = DockStyle.Top;
        Cursor = Cursors.Hand;
        BackColor = ThemeManager.Current.SurfaceContainerLow;
        UpdateRowHeight();
    }

    protected override void OnDpiScaleChanged()
    {
        UpdateRowHeight();
    }

    private void UpdateRowHeight()
    {
        Height = S(string.IsNullOrEmpty(_subtitle) ? 54 : 68);
    }

    public override void ApplyTheme(ColorScheme scheme)
    {
        BackColor = scheme.SurfaceContainerLow;
        base.ApplyTheme(scheme);
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; _pressed = false; Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _pressed = false; Invalidate(); }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);

        Color bg = Scheme.SurfaceContainerLow;
        if (_pressed) bg = PrismGraphics.Blend(bg, Scheme.OnSurface, 0.08f);
        else if (_hovered) bg = PrismGraphics.Blend(bg, Scheme.OnSurface, 0.04f);

        g.Clear(bg);

        float x = Sf(18f);

        if (_glyph != PrismGlyph.None)
        {
            float badgeSize = Sf(32f);
            float by = (Height - badgeSize) / 2f;
            var badgeRect = new RectangleF(x, by, badgeSize, badgeSize);
            (Color plate, Color ink) = ResolveBadgeColors();

            using var badgePath = PrismGraphics.CreateRoundedRectPath(badgeRect, Sf(9f));
            using var badgeBrush = new SolidBrush(plate);
            g.FillPath(badgeBrush, badgePath);

            float inset = Sf(6.5f);
            var iconRect = new RectangleF(x + inset, by + inset, badgeSize - inset * 2f, badgeSize - inset * 2f);
            PrismGlyphPainter.Draw(g, _glyph, iconRect, ink, Math.Max(1.4f, Sf(1.8f)));
            x += badgeSize + Sf(14f);
        }

        using var titleFont = PrismTypography.GetFont(TextScale.Body);

        if (string.IsNullOrEmpty(_subtitle))
        {
            var sz = PrismGraphics.MeasureTextCrisp(g, _title, titleFont);
            PrismGraphics.DrawTextCrisp(g, _title, titleFont, new PointF(x, (Height - sz.Height) / 2f), Scheme.OnSurface);
        }
        else
        {
            using var subFont = PrismTypography.GetFont(TextScale.Footnote);
            var tSz = PrismGraphics.MeasureTextCrisp(g, _title, titleFont);
            var sSz = PrismGraphics.MeasureTextCrisp(g, _subtitle, subFont);
            float gap = Sf(3f);
            float totalH = tSz.Height + sSz.Height + gap;
            float ty = (Height - totalH) / 2f;
            PrismGraphics.DrawTextCrisp(g, _title, titleFont, new PointF(x, ty), Scheme.OnSurface);
            PrismGraphics.DrawTextCrisp(g, _subtitle, subFont, new PointF(x, ty + tSz.Height + gap), Scheme.OnSurfaceVariant);
        }

        float rightX = Width - Sf(18f);
        if (_showChevron)
        {
            float chevSize = Sf(14f);
            PrismGlyphPainter.Draw(g, PrismGlyph.ChevronRight,
                new RectangleF(rightX - chevSize, (Height - chevSize) / 2f, chevSize, chevSize),
                Scheme.OnSurfaceVariant, Math.Max(1.4f, Sf(1.8f)));
            rightX -= chevSize + Sf(8f);
        }

        if (!string.IsNullOrEmpty(_trailingText))
        {
            using var trailFont = PrismTypography.GetFont(TextScale.Callout);
            var tSz = PrismGraphics.MeasureTextCrisp(g, _trailingText, trailFont);
            PrismGraphics.DrawTextCrisp(g, _trailingText, trailFont, new PointF(rightX - tSz.Width, (Height - tSz.Height) / 2f), Scheme.OnSurfaceVariant);
        }

        if (_showSeparator)
        {
            using var sepPen = new Pen(Scheme.OutlineVariant, 1f);
            g.DrawLine(sepPen, x, Height - 1, Width - Sf(18f), Height - 1);
        }
    }

    private (Color plate, Color ink) ResolveBadgeColors() => _glyphTone switch
    {
        GlyphTone.Connection => (Scheme.Primary, Scheme.OnPrimary),
        GlyphTone.Data => (Scheme.Tertiary, Scheme.OnTertiary),
        GlyphTone.Settings => (Scheme.Secondary, Scheme.OnSecondary),
        GlyphTone.Error => (Scheme.Error, Scheme.OnError),
        _ => (Scheme.SurfaceContainerHighest, Scheme.OnSurface)
    };
}
