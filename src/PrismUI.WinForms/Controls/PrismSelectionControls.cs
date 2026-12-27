using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using PrismUI.WinForms.Animation;
using PrismUI.WinForms.Graphics;
using PrismUI.WinForms.Theme;

namespace PrismUI.WinForms.Controls;

public class PrismSwitch : PrismControlBase
{
    private bool _checked;
    private bool _hovered;
    private bool _pressed;
    private readonly PrismAnimator _anim = new(0f);

    [DefaultValue(false)]
    public bool Checked
    {
        get => _checked;
        set
        {
            if (_checked == value) return;
            _checked = value;
            _anim.AnimateTo(value ? 1f : 0f, 200, PrismEasing.SpringOvershoot);
            CheckedChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public event EventHandler? CheckedChanged;

    public PrismSwitch()
    {
        Size = PrismDpi.ScaleSize(this, 52, 32);
        Cursor = Cursors.Hand;
        _anim.Updated += _ => Invalidate();
    }

    protected override void OnDpiScaleChanged()
    {
        Size = PrismDpi.ScaleSize(this, 52, 32);
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; _pressed = false; Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _pressed = false; Invalidate(); }

    protected override void OnClick(EventArgs e)
    {
        Checked = !Checked;
        base.OnClick(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);

        float pad = Sf(2f);
        var trackRect = new RectangleF(pad, pad, Width - pad * 2f - 1f, Height - pad * 2f - 1f);
        float radius = trackRect.Height / 2f;
        float t = Math.Clamp(_anim.Value, 0f, 1f);

        Color offTrack = Scheme.SurfaceContainerHighest;
        Color onTrack = Scheme.Primary;
        Color trackColor = Theme.ColorEngine.ColorMath.LerpColor(offTrack, onTrack, t);

        Color offBorder = Scheme.Outline;
        Color borderColor = Theme.ColorEngine.ColorMath.LerpColor(offBorder, onTrack, t);

        using var trackPath = PrismGraphics.CreateRoundedRectPath(trackRect, radius);
        using (var trackBrush = new SolidBrush(trackColor))
        {
            g.FillPath(trackBrush, trackPath);
        }
        using (var borderPen = new Pen(borderColor, Math.Max(1.2f, Sf(1.5f))))
        {
            g.DrawPath(borderPen, trackPath);
        }

        float offThumb = trackRect.Height * 0.56f;
        float onThumb = trackRect.Height * 0.82f;
        float baseThumb = offThumb + (onThumb - offThumb) * t;
        if (_pressed) baseThumb += Sf(2f);

        float leftX = trackRect.X + (trackRect.Height - offThumb) / 2f;
        float rightX = trackRect.Right - (trackRect.Height - onThumb) / 2f - onThumb;
        float thumbX = leftX + (rightX - leftX) * _anim.Value;
        float thumbY = trackRect.Y + (trackRect.Height - baseThumb) / 2f;

        if (_hovered || _pressed)
        {
            float halo = baseThumb + Sf(10f);
            float hx = thumbX + baseThumb / 2f - halo / 2f;
            float hy = thumbY + baseThumb / 2f - halo / 2f;
            using var haloBrush = new SolidBrush(PrismGraphics.WithAlpha(Scheme.Primary, _pressed ? 34 : 20));
            g.FillEllipse(haloBrush, hx, hy, halo, halo);
        }

        Color thumbColor = Theme.ColorEngine.ColorMath.LerpColor(Scheme.Outline, Scheme.OnPrimary, t);
        using (var thumbBrush = new SolidBrush(thumbColor))
        {
            g.FillEllipse(thumbBrush, thumbX, thumbY, baseThumb, baseThumb);
        }

        if (t > 0.45f)
        {
            float iconSize = baseThumb * 0.58f;
            var iconRect = new RectangleF(
                thumbX + (baseThumb - iconSize) / 2f,
                thumbY + (baseThumb - iconSize) / 2f,
                iconSize, iconSize);
            PrismGlyphPainter.Draw(g, PrismGlyph.Check, iconRect,
                PrismGraphics.WithAlpha(Scheme.Primary, (int)(255 * Math.Clamp((t - 0.45f) / 0.55f, 0f, 1f))),
                Math.Max(1.4f, Sf(1.8f)));
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _anim.Dispose();
        base.Dispose(disposing);
    }
}

public class PrismCheckbox : PrismControlBase
{
    private bool _checked;
    private bool _hovered;
    private bool _pressed;
    private readonly PrismAnimator _anim = new(0f);

    [DefaultValue(false)]
    public bool Checked
    {
        get => _checked;
        set
        {
            if (_checked == value) return;
            _checked = value;
            _anim.AnimateTo(value ? 1f : 0f, 180);
            CheckedChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public event EventHandler? CheckedChanged;

    public PrismCheckbox()
    {
        Size = PrismDpi.ScaleSize(this, 180, 36);
        Font = PrismTypography.GetFont(TextScale.Body);
        Cursor = Cursors.Hand;
        _anim.Updated += _ => Invalidate();
    }

    protected override void OnDpiScaleChanged()
    {
        Height = S(36);
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; _pressed = false; Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _pressed = false; Invalidate(); }
    protected override void OnClick(EventArgs e) { Checked = !Checked; base.OnClick(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);

        float boxSize = Sf(18f);
        float boxY = (Height - boxSize) / 2f;
        float boxX = Sf(9f);
        var boxRect = new RectangleF(boxX, boxY, boxSize, boxSize);

        if (_hovered || _pressed)
        {
            float halo = Sf(34f);
            using var haloBrush = new SolidBrush(PrismGraphics.WithAlpha(Scheme.Primary, _pressed ? 34 : 20));
            g.FillEllipse(haloBrush, boxX + boxSize / 2f - halo / 2f, boxY + boxSize / 2f - halo / 2f, halo, halo);
        }

        float t = _anim.Value;
        using var path = PrismGraphics.CreateRoundedRectPath(boxRect, Sf(4.5f));

        if (t > 0.01f)
        {
            using var fillBrush = new SolidBrush(PrismGraphics.WithAlpha(Scheme.Primary, (int)(255 * t)));
            g.FillPath(fillBrush, path);
        }

        Color borderColor = Theme.ColorEngine.ColorMath.LerpColor(Scheme.OnSurfaceVariant, Scheme.Primary, t);
        using (var pen = new Pen(borderColor, Math.Max(1.4f, Sf(1.8f))))
        {
            g.DrawPath(pen, path);
        }

        if (t > 0.25f)
        {
            float inset = Sf(2f);
            var iconRect = new RectangleF(boxX + inset, boxY + inset, boxSize - inset * 2f, boxSize - inset * 2f);
            PrismGlyphPainter.Draw(g, PrismGlyph.Check, iconRect,
                PrismGraphics.WithAlpha(Scheme.OnPrimary, (int)(255 * t)),
                Math.Max(1.6f, Sf(2.0f)));
        }

        if (!string.IsNullOrEmpty(Text))
        {
            var sz = PrismGraphics.MeasureTextCrisp(g, Text, Font);
            PrismGraphics.DrawTextCrisp(g, Text, Font, new PointF(boxX + boxSize + Sf(12f), (Height - sz.Height) / 2f), Scheme.OnSurface);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _anim.Dispose();
        base.Dispose(disposing);
    }
}

public class PrismRadioButton : PrismControlBase
{
    private bool _checked;
    private bool _hovered;
    private bool _pressed;
    private readonly PrismAnimator _anim = new(0f);

    [DefaultValue(false)]
    public bool Checked
    {
        get => _checked;
        set
        {
            if (_checked == value) return;
            _checked = value;
            _anim.AnimateTo(value ? 1f : 0f, 180);
            if (_checked && Parent != null)
            {
                foreach (Control c in Parent.Controls)
                {
                    if (c is PrismRadioButton rb && rb != this && rb.Checked)
                    {
                        rb.Checked = false;
                    }
                }
            }
            CheckedChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public event EventHandler? CheckedChanged;

    public PrismRadioButton()
    {
        Size = PrismDpi.ScaleSize(this, 180, 36);
        Font = PrismTypography.GetFont(TextScale.Body);
        Cursor = Cursors.Hand;
        _anim.Updated += _ => Invalidate();
    }

    protected override void OnDpiScaleChanged()
    {
        Height = S(36);
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; _pressed = false; Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _pressed = false; Invalidate(); }
    protected override void OnClick(EventArgs e) { Checked = true; base.OnClick(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);

        float size = Sf(20f);
        float x = Sf(8f);
        float y = (Height - size) / 2f;

        if (_hovered || _pressed)
        {
            float halo = Sf(34f);
            using var haloBrush = new SolidBrush(PrismGraphics.WithAlpha(Scheme.Primary, _pressed ? 34 : 20));
            g.FillEllipse(haloBrush, x + size / 2f - halo / 2f, y + size / 2f - halo / 2f, halo, halo);
        }

        float t = _anim.Value;
        Color ringColor = Theme.ColorEngine.ColorMath.LerpColor(Scheme.OnSurfaceVariant, Scheme.Primary, t);
        using (var pen = new Pen(ringColor, Math.Max(1.6f, Sf(2f))))
        {
            g.DrawEllipse(pen, x, y, size, size);
        }

        if (t > 0.05f)
        {
            float dot = Sf(10f) * t;
            using var dotBrush = new SolidBrush(Scheme.Primary);
            g.FillEllipse(dotBrush, x + (size - dot) / 2f, y + (size - dot) / 2f, dot, dot);
        }

        if (!string.IsNullOrEmpty(Text))
        {
            var sz = PrismGraphics.MeasureTextCrisp(g, Text, Font);
            PrismGraphics.DrawTextCrisp(g, Text, Font, new PointF(x + size + Sf(12f), (Height - sz.Height) / 2f), Scheme.OnSurface);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _anim.Dispose();
        base.Dispose(disposing);
    }
}
