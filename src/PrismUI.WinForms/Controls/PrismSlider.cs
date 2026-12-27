using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using PrismUI.WinForms.Graphics;
using PrismUI.WinForms.Theme;

namespace PrismUI.WinForms.Controls;

public class PrismSlider : PrismControlBase
{
    private float _minimum = 0f;
    private float _maximum = 100f;
    private float _value = 40f;
    private bool _dragging;
    private bool _hovered;

    [DefaultValue(0f)]
    public float Minimum
    {
        get => _minimum;
        set { _minimum = value; Value = _value; Invalidate(); }
    }

    [DefaultValue(100f)]
    public float Maximum
    {
        get => _maximum;
        set { _maximum = Math.Max(_minimum + 0.001f, value); Value = _value; Invalidate(); }
    }

    [DefaultValue(40f)]
    public float Value
    {
        get => _value;
        set
        {
            float clamped = Math.Clamp(value, _minimum, _maximum);
            if (Math.Abs(_value - clamped) < 0.001f) return;
            _value = clamped;
            ValueChanged?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }
    }

    [DefaultValue(true)]
    public bool ShowValueBubble { get; set; } = true;

    public event EventHandler? ValueChanged;

    public PrismSlider()
    {
        Size = PrismDpi.ScaleSize(this, 240, 48);
        Cursor = Cursors.Hand;
        Font = PrismTypography.GetFont(TextScale.Caption1, emphasized: true);
    }

    protected override void OnDpiScaleChanged()
    {
        Height = S(48);
    }

    private float Normalized => (_value - _minimum) / (_maximum - _minimum);

    private void UpdateFromMouse(int x)
    {
        float pad = Sf(16f);
        float trackW = Math.Max(1f, Width - pad * 2f);
        float t = Math.Clamp((x - pad) / trackW, 0f, 1f);
        Value = _minimum + (_maximum - _minimum) * t;
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; Invalidate(); }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left)
        {
            _dragging = true;
            Capture = true;
            UpdateFromMouse(e.X);
            Invalidate();
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_dragging) UpdateFromMouse(e.X);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        _dragging = false;
        Capture = false;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);

        float pad = Sf(16f);
        float trackH = Sf(6f);
        float cy = Height * 0.62f;
        float trackW = Width - pad * 2f;
        if (trackW <= 0) return;

        float thumbX = pad + trackW * Normalized;
        float gap = Sf(6f);

        float activeW = Math.Max(0f, thumbX - pad - gap);
        if (activeW > 1f)
        {
            using var activePath = PrismGraphics.CreateRoundedRectPath(
                new RectangleF(pad, cy - trackH / 2f, activeW, trackH), trackH / 2f);
            using var activeBrush = new SolidBrush(Scheme.Primary);
            g.FillPath(activeBrush, activePath);
        }

        float inactiveStart = thumbX + gap;
        float inactiveW = Math.Max(0f, pad + trackW - inactiveStart);
        if (inactiveW > 1f)
        {
            using var inactivePath = PrismGraphics.CreateRoundedRectPath(
                new RectangleF(inactiveStart, cy - trackH / 2f, inactiveW, trackH), trackH / 2f);
            using var inactiveBrush = new SolidBrush(Scheme.SurfaceContainerHighest);
            g.FillPath(inactiveBrush, inactivePath);

            float dot = Sf(4f);
            using var dotBrush = new SolidBrush(Scheme.Primary);
            g.FillEllipse(dotBrush, pad + trackW - dot, cy - dot / 2f, dot, dot);
        }

        if (_hovered || _dragging)
        {
            float haloR = Sf(15f);
            using var haloBrush = new SolidBrush(PrismGraphics.WithAlpha(Scheme.Primary, _dragging ? 36 : 20));
            g.FillEllipse(haloBrush, thumbX - haloR, cy - haloR, haloR * 2f, haloR * 2f);
        }

        float handleW = Sf(_dragging ? 4.5f : 5.5f);
        float handleH = Sf(_dragging ? 26f : 22f);
        using var handlePath = PrismGraphics.CreateRoundedRectPath(
            new RectangleF(thumbX - handleW / 2f, cy - handleH / 2f, handleW, handleH), handleW / 2f);
        using (var handleBrush = new SolidBrush(Scheme.Primary))
        {
            g.FillPath(handleBrush, handlePath);
        }

        if (ShowValueBubble && _dragging)
        {
            string txt = Math.Round(_value).ToString();
            var sz = g.MeasureString(txt, Font, new PointF(0, 0), StringFormat.GenericTypographic);
            float bw = Math.Max(Sf(28f), sz.Width + Sf(12f));
            float bh = Math.Max(Sf(20f), sz.Height + Sf(6f));
            var bubbleRect = new RectangleF(
                Math.Clamp(thumbX - bw / 2f, 2f, Width - bw - 2f),
                Math.Max(1f, cy - handleH / 2f - bh - Sf(4f)),
                bw, bh);
            using var bPath = PrismGraphics.CreateRoundedRectPath(bubbleRect, bh / 2f);
            using var bBrush = new SolidBrush(Scheme.InverseSurface);
            using var tBrush = new SolidBrush(Scheme.OnInverseSurface);
            g.FillPath(bBrush, bPath);
            g.DrawString(txt, Font, tBrush,
                new PointF(bubbleRect.X + (bw - sz.Width) / 2f, bubbleRect.Y + (bh - sz.Height) / 2f),
                StringFormat.GenericTypographic);
        }
    }
}
