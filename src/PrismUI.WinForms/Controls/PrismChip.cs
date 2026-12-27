using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using PrismUI.WinForms.Graphics;
using PrismUI.WinForms.Theme;

namespace PrismUI.WinForms.Controls;

public enum PrismChipVariant
{
    Filter,
    Assist,
    Suggestion
}

public class PrismChip : PrismControlBase
{
    private PrismChipVariant _variant = PrismChipVariant.Filter;
    private PrismGlyph _glyph = PrismGlyph.None;
    private bool _selected;
    private bool _showClose;
    private bool _hovered;
    private bool _pressed;

    [DefaultValue(PrismChipVariant.Filter)]
    public PrismChipVariant Variant
    {
        get => _variant;
        set { _variant = value; Invalidate(); }
    }

    [DefaultValue(PrismGlyph.None)]
    public PrismGlyph Glyph
    {
        get => _glyph;
        set { _glyph = value; UpdateAutoWidth(); Invalidate(); }
    }

    [DefaultValue(false)]
    public bool Selected
    {
        get => _selected;
        set { _selected = value; SelectedChanged?.Invoke(this, EventArgs.Empty); UpdateAutoWidth(); Invalidate(); }
    }

    [DefaultValue(false)]
    public bool ShowCloseButton
    {
        get => _showClose;
        set { _showClose = value; UpdateAutoWidth(); Invalidate(); }
    }

    public event EventHandler? SelectedChanged;
    public event EventHandler? CloseClicked;

    public PrismChip()
    {
        Size = PrismDpi.ScaleSize(this, 100, 34);
        Font = PrismTypography.GetFont(TextScale.Subheadline, emphasized: true);
        Cursor = Cursors.Hand;
    }

    protected override void OnDpiScaleChanged()
    {
        Height = S(34);
        UpdateAutoWidth();
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        UpdateAutoWidth();
        Invalidate();
    }

    public void UpdateAutoWidth()
    {
        if (IsDisposed) return;
        using var g = CreateGraphics();
        var sz = g.MeasureString(Text ?? string.Empty, Font, new PointF(0, 0), StringFormat.GenericTypographic);
        float w = Sf(26f) + sz.Width;
        if (_selected || _glyph != PrismGlyph.None) w += Sf(22f);
        if (_showClose) w += Sf(22f);
        Size = new Size(Math.Max(S(68), (int)Math.Ceiling(w)), S(34));
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; _pressed = false; Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _pressed = false; Invalidate(); }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        if (_showClose && e.X >= Width - S(28))
        {
            CloseClicked?.Invoke(this, EventArgs.Empty);
            return;
        }
        if (_variant == PrismChipVariant.Filter)
        {
            Selected = !Selected;
        }
        base.OnMouseClick(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);

        float margin = Sf(1f);
        var rect = new RectangleF(margin, margin, Width - margin * 2f - 1f, Height - margin * 2f - 1f);
        float radius = Sf(AppCorner.Sm);

        Color bg = _selected ? Scheme.SecondaryContainer : Scheme.SurfaceContainerLow;
        Color fg = _selected ? Scheme.OnSecondaryContainer : Scheme.OnSurfaceVariant;

        if (_pressed) bg = PrismGraphics.Blend(bg, fg, 0.12f);
        else if (_hovered) bg = PrismGraphics.Blend(bg, fg, 0.08f);

        using var path = PrismGraphics.CreateRoundedRectPath(rect, radius);
        using (var brush = new SolidBrush(bg))
        {
            g.FillPath(brush, path);
        }

        if (!_selected)
        {
            using var pen = new Pen(Scheme.OutlineVariant, Math.Max(1f, Sf(1.1f)));
            g.DrawPath(pen, path);
        }

        float x = rect.X + Sf(11f);
        PrismGlyph activeGlyph = _selected ? PrismGlyph.Check : _glyph;
        if (activeGlyph != PrismGlyph.None)
        {
            float iconSize = Sf(15f);
            PrismGlyphPainter.Draw(g, activeGlyph,
                new RectangleF(x, rect.Y + (rect.Height - iconSize) / 2f, iconSize, iconSize),
                fg, Math.Max(1.4f, Sf(1.8f)));
            x += iconSize + Sf(6f);
        }

        if (!string.IsNullOrEmpty(Text))
        {
            var sz = PrismGraphics.MeasureTextCrisp(g, Text, Font);
            PrismGraphics.DrawTextCrisp(g, Text, Font,
                new PointF(x, rect.Y + (rect.Height - sz.Height) / 2f),
                _selected ? Scheme.OnSecondaryContainer : Scheme.OnSurface);
        }

        if (_showClose)
        {
            float closeSize = Sf(13f);
            PrismGlyphPainter.Draw(g, PrismGlyph.Close,
                new RectangleF(rect.Right - closeSize - Sf(9f), rect.Y + (rect.Height - closeSize) / 2f, closeSize, closeSize),
                fg, Math.Max(1.4f, Sf(1.7f)));
        }
    }
}
