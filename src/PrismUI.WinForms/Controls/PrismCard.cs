using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using PrismUI.WinForms.Graphics;
using PrismUI.WinForms.Theme;
using PrismUI.WinForms.Theme.ColorEngine;

namespace PrismUI.WinForms.Controls;

public enum CardVariant
{
    Filled,
    Elevated,
    Outlined
}

public enum SurfaceLevel
{
    Page,
    Card,
    Block,
    Inset,
    Lowest
}

public class PrismCard : PrismContainerControlBase
{
    private CardVariant _variant = CardVariant.Filled;
    private SurfaceLevel _surfaceLevel = SurfaceLevel.Card;
    private float _cornerRadius = AppCorner.Lg;
    private bool _interactive;
    private bool _hovered;
    private bool _pressed;

    [DefaultValue(CardVariant.Filled)]
    public CardVariant Variant
    {
        get => _variant;
        set { _variant = value; Invalidate(); }
    }

    [DefaultValue(SurfaceLevel.Card)]
    public SurfaceLevel SurfaceLevel
    {
        get => _surfaceLevel;
        set { _surfaceLevel = value; UpdateBackColor(); Invalidate(); }
    }

    [DefaultValue(AppCorner.Lg)]
    public float CornerRadius
    {
        get => _cornerRadius;
        set { _cornerRadius = value; Invalidate(); }
    }

    [DefaultValue(false)]
    public bool Interactive
    {
        get => _interactive;
        set { _interactive = value; Cursor = value ? Cursors.Hand : Cursors.Default; Invalidate(); }
    }

    public PrismCard()
    {
        Padding = PrismDpi.ScalePadding(this, 18);
        UpdateBackColor();
    }

    protected override void OnDpiScaleChanged()
    {
        Padding = PrismDpi.ScalePadding(this, 18);
    }

    public override void ApplyTheme(ColorScheme scheme)
    {
        UpdateBackColor();
        base.ApplyTheme(scheme);
    }

    private void UpdateBackColor()
    {
        BackColor = ResolveBaseColor();
        ForeColor = Scheme.OnSurface;
    }

    private Color ResolveBaseColor() => _surfaceLevel switch
    {
        SurfaceLevel.Page => Scheme.Surface,
        SurfaceLevel.Lowest => Scheme.SurfaceContainerLowest,
        SurfaceLevel.Card => _variant == CardVariant.Elevated
            ? (Scheme.IsDark ? Scheme.SurfaceContainerHigh : Scheme.SurfaceContainerLowest)
            : _variant == CardVariant.Outlined
                ? (Scheme.IsDark ? Scheme.SurfaceContainerLow : Scheme.SurfaceContainerLowest)
                : Scheme.SurfaceContainer,
        SurfaceLevel.Block => Scheme.SurfaceContainerHigh,
        SurfaceLevel.Inset => Scheme.SurfaceContainerHighest,
        _ => Scheme.SurfaceContainer
    };

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        if (_interactive) { _hovered = true; Invalidate(); }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_interactive) { _hovered = false; _pressed = false; Invalidate(); }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (_interactive && e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_interactive) { _pressed = false; Invalidate(); }
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);

        Color parentBg = Parent?.BackColor ?? Scheme.Surface;
        if (parentBg == Color.Transparent) parentBg = Scheme.Surface;
        g.Clear(parentBg);

        float margin = _variant == CardVariant.Elevated ? Sf(4f) : Sf(1f);
        var rect = new RectangleF(margin, margin, Width - margin * 2f - 1f, Height - margin * 2f - 1f);
        if (rect.Width <= 0 || rect.Height <= 0) return;

        float radius = Sf(_cornerRadius);

        if (_variant == CardVariant.Elevated)
        {
            PrismGraphics.DrawSoftShadow(g, rect, radius, _hovered ? 4 : 2, Scheme.IsDark);
        }

        Color fill = ResolveBaseColor();
        if (_interactive)
        {
            if (_pressed) fill = PrismGraphics.Blend(fill, Scheme.OnSurface, 0.10f);
            else if (_hovered) fill = PrismGraphics.Blend(fill, Scheme.OnSurface, 0.06f);
        }

        using var path = PrismGraphics.CreateRoundedRectPath(rect, radius);
        using (var brush = new SolidBrush(fill))
        {
            g.FillPath(brush, path);
        }

        if (_variant == CardVariant.Outlined)
        {
            using var pen = new Pen(Scheme.OutlineVariant, 1f);
            g.DrawPath(pen, path);
        }
        else if (_variant == CardVariant.Elevated)
        {
            using var pen = new Pen(PrismGraphics.WithAlpha(Scheme.OutlineVariant, Scheme.IsDark ? 120 : 145), 1f);
            g.DrawPath(pen, path);
        }
    }
}
