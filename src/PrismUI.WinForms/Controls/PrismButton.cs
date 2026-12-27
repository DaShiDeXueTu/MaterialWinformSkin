using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using PrismUI.WinForms.Animation;
using PrismUI.WinForms.Graphics;
using PrismUI.WinForms.Theme;

namespace PrismUI.WinForms.Controls;

public enum PrismButtonVariant
{
    Filled,
    Tonal,
    Outlined,
    Text,
    Elevated
}

public enum PrismButtonSize
{
    Small,
    Medium,
    Large
}

public class PrismButton : PrismControlBase
{
    private PrismButtonVariant _variant = PrismButtonVariant.Filled;
    private PrismButtonSize _size = PrismButtonSize.Medium;
    private PrismGlyph _glyph = PrismGlyph.None;
    private float _cornerRadius = AppCorner.Full;
    private bool _hovered;
    private bool _pressed;

    private readonly PrismAnimator _hoverAnim = new(0f);
    private readonly PrismAnimator _rippleAnim = new(0f);
    private PointF _rippleCenter;

    [DefaultValue(PrismButtonVariant.Filled)]
    public PrismButtonVariant Variant
    {
        get => _variant;
        set { _variant = value; Invalidate(); }
    }

    [DefaultValue(PrismButtonSize.Medium)]
    public PrismButtonSize ButtonSize
    {
        get => _size;
        set
        {
            _size = value;
            UpdateDefaultSize();
            Invalidate();
        }
    }

    [DefaultValue(PrismGlyph.None)]
    public PrismGlyph Glyph
    {
        get => _glyph;
        set { _glyph = value; Invalidate(); }
    }

    [DefaultValue(AppCorner.Full)]
    public float CornerRadius
    {
        get => _cornerRadius;
        set { _cornerRadius = value; Invalidate(); }
    }

    public PrismButton()
    {
        Cursor = Cursors.Hand;
        Font = PrismTypography.GetFont(TextScale.Callout, emphasized: true);
        UpdateDefaultSize();

        _hoverAnim.Updated += _ => Invalidate();
        _rippleAnim.Updated += _ => Invalidate();
    }

    protected override void OnDpiScaleChanged()
    {
        UpdateDefaultSize();
    }

    private int LogicalHeight => _size switch
    {
        PrismButtonSize.Small => 34,
        PrismButtonSize.Large => 46,
        _ => 40
    };

    private void UpdateDefaultSize()
    {
        Height = S(LogicalHeight);
        if (Width < S(80)) Width = S(124);
    }

    public void SizeToFit(int minLogicalWidth = 88)
    {
        if (IsDisposed) return;
        using var g = CreateGraphics();
        var textSize = string.IsNullOrEmpty(Text)
            ? SizeF.Empty
            : g.MeasureString(Text, Font, new PointF(0, 0), StringFormat.GenericTypographic);
        float iconW = _glyph != PrismGlyph.None ? Sf(_size == PrismButtonSize.Small ? 15f : 18f) : 0f;
        float gap = !string.IsNullOrEmpty(Text) && _glyph != PrismGlyph.None ? Sf(8f) : 0f;
        float horizPad = Sf(_size == PrismButtonSize.Small ? 26f : 34f);
        int w = Math.Max(S(minLogicalWidth), (int)Math.Ceiling(textSize.Width + iconW + gap + horizPad));
        Size = new Size(w, S(LogicalHeight));
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _hovered = true;
        _hoverAnim.AnimateTo(1f, 140);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hovered = false;
        _pressed = false;
        _hoverAnim.AnimateTo(0f, 160);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left)
        {
            _pressed = true;
            _rippleCenter = e.Location;
            _rippleAnim.SetImmediate(0.01f);
            _rippleAnim.AnimateTo(1f, 360, PrismEasing.Decelerate);
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        _pressed = false;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);

        float pad = _variant == PrismButtonVariant.Elevated ? Sf(3f) : Sf(1f);
        var rect = new RectangleF(pad, pad, Width - pad * 2f - 1f, Height - pad * 2f - 1f);
        if (rect.Width <= 0 || rect.Height <= 0) return;

        float radius = Math.Min(Sf(_cornerRadius), rect.Height / 2f);

        (Color bg, Color fg, Color? border) = ResolveColors();

        if (!Enabled)
        {
            bg = _variant is PrismButtonVariant.Outlined or PrismButtonVariant.Text
                ? Color.Transparent
                : PrismGraphics.Blend(Scheme.Surface, Scheme.OnSurface, 0.12f);
            fg = PrismGraphics.WithAlpha(Scheme.OnSurface, 97);
            border = _variant == PrismButtonVariant.Outlined
                ? PrismGraphics.WithAlpha(Scheme.OnSurface, 30)
                : null;
        }
        else
        {
            if (_hoverAnim.Value > 0.01f)
            {
                Color baseForHover = bg == Color.Transparent ? (Parent?.BackColor ?? Scheme.Surface) : bg;
                bg = PrismGraphics.Blend(baseForHover, fg, 0.08f * _hoverAnim.Value);
            }
            if (_pressed)
            {
                Color baseForPress = bg == Color.Transparent ? (Parent?.BackColor ?? Scheme.Surface) : bg;
                bg = PrismGraphics.Blend(baseForPress, fg, 0.12f);
            }
        }

        if (_variant == PrismButtonVariant.Elevated && Enabled)
        {
            PrismGraphics.DrawSoftShadow(g, rect, radius, _hovered ? 3 : 2, Scheme.IsDark);
        }

        using var path = PrismGraphics.CreateRoundedRectPath(rect, radius);

        if (bg != Color.Transparent)
        {
            using var bgBrush = new SolidBrush(bg);
            g.FillPath(bgBrush, path);
        }

        if (_rippleAnim.IsRunning)
        {
            float maxR = (float)Math.Sqrt(rect.Width * rect.Width + rect.Height * rect.Height);
            PrismGraphics.DrawRipple(g, path, _rippleCenter, _rippleAnim.Value, maxR, PrismGraphics.WithAlpha(fg, 44));
        }

        if (border.HasValue)
        {
            using var pen = new Pen(border.Value, Math.Max(1f, Sf(1.2f)));
            g.DrawPath(pen, path);
        }

        float iconSize = Sf(_size == PrismButtonSize.Small ? 15f : 18f);
        float gap = string.IsNullOrEmpty(Text) || _glyph == PrismGlyph.None ? 0f : Sf(8f);

        var textSize = string.IsNullOrEmpty(Text)
            ? Size.Empty
            : PrismGraphics.MeasureTextCrisp(g, Text, Font);

        float totalW = (_glyph != PrismGlyph.None ? iconSize : 0f) + gap + textSize.Width;
        float startX = rect.X + (rect.Width - totalW) / 2f;

        if (_glyph != PrismGlyph.None)
        {
            var iconRect = new RectangleF(startX, rect.Y + (rect.Height - iconSize) / 2f, iconSize, iconSize);
            PrismGlyphPainter.Draw(g, _glyph, iconRect, fg, Math.Max(1.4f, Sf(1.8f)));
            startX += iconSize + gap;
        }

        if (!string.IsNullOrEmpty(Text))
        {
            float ty = rect.Y + (rect.Height - textSize.Height) / 2f;
            PrismGraphics.DrawTextCrisp(g, Text, Font, new PointF(startX, ty), fg);
        }
    }

    private (Color bg, Color fg, Color? border) ResolveColors() => _variant switch
    {
        PrismButtonVariant.Filled => (Scheme.Primary, Scheme.OnPrimary, null),
        PrismButtonVariant.Tonal => (Scheme.SecondaryContainer, Scheme.OnSecondaryContainer, null),
        PrismButtonVariant.Outlined => (Color.Transparent, Scheme.Primary, Scheme.Outline),
        PrismButtonVariant.Text => (Color.Transparent, Scheme.Primary, null),
        PrismButtonVariant.Elevated => (Scheme.SurfaceContainerLow, Scheme.Primary, null),
        _ => (Scheme.Primary, Scheme.OnPrimary, null)
    };

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _hoverAnim.Dispose();
            _rippleAnim.Dispose();
        }
        base.Dispose(disposing);
    }
}

public enum IconButtonVariant
{
    Standard,
    Filled,
    Tonal,
    Outlined
}

public class PrismIconButton : PrismControlBase
{
    private IconButtonVariant _variant = IconButtonVariant.Standard;
    private PrismGlyph _glyph = PrismGlyph.Settings;
    private bool _selected;
    private bool _toggleable;
    private bool _hovered;
    private bool _pressed;

    [DefaultValue(IconButtonVariant.Standard)]
    public IconButtonVariant Variant
    {
        get => _variant;
        set { _variant = value; Invalidate(); }
    }

    [DefaultValue(PrismGlyph.Settings)]
    public PrismGlyph Glyph
    {
        get => _glyph;
        set { _glyph = value; Invalidate(); }
    }

    [DefaultValue(false)]
    public bool Toggleable
    {
        get => _toggleable;
        set { _toggleable = value; Invalidate(); }
    }

    [DefaultValue(false)]
    public bool Selected
    {
        get => _selected;
        set { _selected = value; SelectedChanged?.Invoke(this, EventArgs.Empty); Invalidate(); }
    }

    public event EventHandler? SelectedChanged;

    public PrismIconButton()
    {
        Size = PrismDpi.ScaleSize(this, 40, 40);
        Cursor = Cursors.Hand;
    }

    protected override void OnDpiScaleChanged()
    {
        Size = PrismDpi.ScaleSize(this, 40, 40);
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; _pressed = false; Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _pressed = false; Invalidate(); }

    protected override void OnClick(EventArgs e)
    {
        if (_toggleable)
        {
            Selected = !Selected;
        }
        base.OnClick(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);

        float pad = Sf(2f);
        var rect = new RectangleF(pad, pad, Width - pad * 2f - 1f, Height - pad * 2f - 1f);
        if (rect.Width <= 0 || rect.Height <= 0) return;

        (Color bg, Color fg, Color? border) = _variant switch
        {
            IconButtonVariant.Filled => _selected || !_toggleable
                ? (Scheme.Primary, Scheme.OnPrimary, (Color?)null)
                : (Scheme.SurfaceContainerHighest, Scheme.Primary, (Color?)null),
            IconButtonVariant.Tonal => _selected || !_toggleable
                ? (Scheme.SecondaryContainer, Scheme.OnSecondaryContainer, (Color?)null)
                : (Scheme.SurfaceContainerHighest, Scheme.OnSurfaceVariant, (Color?)null),
            IconButtonVariant.Outlined => _selected
                ? (Scheme.InverseSurface, Scheme.OnInverseSurface, (Color?)null)
                : (Color.Transparent, Scheme.OnSurfaceVariant, (Color?)Scheme.Outline),
            _ => (Color.Transparent, _selected ? Scheme.Primary : Scheme.OnSurfaceVariant, (Color?)null)
        };

        if (_pressed)
            bg = PrismGraphics.Blend(bg == Color.Transparent ? Scheme.Surface : bg, fg, 0.14f);
        else if (_hovered)
            bg = PrismGraphics.Blend(bg == Color.Transparent ? Scheme.Surface : bg, fg, 0.08f);

        if (bg != Color.Transparent)
        {
            using var brush = new SolidBrush(bg);
            g.FillEllipse(brush, rect);
        }

        if (border.HasValue)
        {
            using var pen = new Pen(border.Value, Math.Max(1f, Sf(1.2f)));
            g.DrawEllipse(pen, rect);
        }

        float iconSize = Math.Min(rect.Width, rect.Height) * 0.50f;
        var iconRect = new RectangleF(
            rect.X + (rect.Width - iconSize) / 2f,
            rect.Y + (rect.Height - iconSize) / 2f,
            iconSize, iconSize);
        PrismGlyphPainter.Draw(g, _glyph, iconRect, fg, Math.Max(1.4f, Sf(1.8f)));
    }
}
