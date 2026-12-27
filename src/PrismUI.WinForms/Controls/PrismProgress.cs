using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PrismUI.WinForms.Graphics;
using PrismUI.WinForms.Theme;
using Timer = System.Windows.Forms.Timer;

namespace PrismUI.WinForms.Controls;

public class PrismProgressBar : PrismControlBase
{
    private float _value = 0.6f;
    private bool _indeterminate;
    private float _indeterminatePhase;
    private readonly Timer _timer;

    [DefaultValue(0.6f)]
    public float Value
    {
        get => _value;
        set { _value = Math.Clamp(value, 0f, 1f); Invalidate(); }
    }

    [DefaultValue(false)]
    public bool Indeterminate
    {
        get => _indeterminate;
        set
        {
            _indeterminate = value;
            if (_indeterminate) _timer.Start();
            else _timer.Stop();
            Invalidate();
        }
    }

    public PrismProgressBar()
    {
        Size = PrismDpi.ScaleSize(this, 240, 14);
        _timer = new Timer { Interval = 16 };
        _timer.Tick += (_, _) =>
        {
            _indeterminatePhase = (_indeterminatePhase + 0.018f) % 1f;
            Invalidate();
        };
    }

    protected override void OnDpiScaleChanged()
    {
        Height = S(14);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);

        float trackH = Sf(6f);
        float pad = Sf(2f);
        float y = (Height - trackH) / 2f;
        float w = Width - pad * 2f;
        if (w <= 0) return;

        if (!_indeterminate)
        {
            float activeW = w * _value;
            float gap = activeW > Sf(2f) && activeW < w - Sf(2f) ? Sf(4f) : 0f;

            if (activeW > 1f)
            {
                using var aPath = PrismGraphics.CreateRoundedRectPath(new RectangleF(pad, y, activeW, trackH), trackH / 2f);
                using var aBrush = new SolidBrush(Scheme.Primary);
                g.FillPath(aBrush, aPath);
            }

            float inactiveX = pad + activeW + gap;
            float inactiveW = Math.Max(0f, pad + w - inactiveX);
            if (inactiveW > 1f)
            {
                using var tPath = PrismGraphics.CreateRoundedRectPath(new RectangleF(inactiveX, y, inactiveW, trackH), trackH / 2f);
                using var tBrush = new SolidBrush(Scheme.SecondaryContainer);
                g.FillPath(tBrush, tPath);

                float dot = Sf(4f);
                using var dotBrush = new SolidBrush(Scheme.Primary);
                g.FillEllipse(dotBrush, pad + w - dot, y + (trackH - dot) / 2f, dot, dot);
            }
        }
        else
        {
            using var tPath = PrismGraphics.CreateRoundedRectPath(new RectangleF(pad, y, w, trackH), trackH / 2f);
            using var tBrush = new SolidBrush(Scheme.SecondaryContainer);
            g.FillPath(tBrush, tPath);

            float segW = w * 0.34f;
            float startX = pad + (_indeterminatePhase * (w + segW)) - segW;
            float clippedStart = Math.Max(pad, startX);
            float clippedEnd = Math.Min(pad + w, startX + segW);
            if (clippedEnd > clippedStart + 1f)
            {
                using var aPath = PrismGraphics.CreateRoundedRectPath(
                    new RectangleF(clippedStart, y, clippedEnd - clippedStart, trackH), trackH / 2f);
                using var aBrush = new SolidBrush(Scheme.Primary);
                g.FillPath(aBrush, aPath);
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Stop();
            _timer.Dispose();
        }
        base.Dispose(disposing);
    }
}

public class PrismLoadingIndicator : PrismControlBase
{
    private float _angle;
    private readonly Timer _timer;

    public PrismLoadingIndicator()
    {
        Size = PrismDpi.ScaleSize(this, 40, 40);
        _timer = new Timer { Interval = 16 };
        _timer.Tick += (_, _) =>
        {
            _angle = (_angle + 6f) % 360f;
            Invalidate();
        };
        _timer.Start();
    }

    protected override void OnDpiScaleChanged()
    {
        Size = PrismDpi.ScaleSize(this, 40, 40);
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (Visible && !DesignMode) _timer.Start();
        else _timer.Stop();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);

        float pad = Sf(4f);
        float size = Math.Min(Width, Height) - pad * 2f;
        if (size <= 4f) return;

        var rect = new RectangleF((Width - size) / 2f, (Height - size) / 2f, size, size);
        float stroke = Math.Max(2.2f, Sf(3.2f));

        using (var trackPen = new Pen(Scheme.SecondaryContainer, stroke))
        {
            g.DrawEllipse(trackPen, rect);
        }

        float sweep = 95f + 75f * (float)Math.Sin(_angle * Math.PI / 180.0);
        using (var arcPen = new Pen(Scheme.Primary, stroke) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            g.DrawArc(arcPen, rect, _angle, sweep);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Stop();
            _timer.Dispose();
        }
        base.Dispose(disposing);
    }
}

public enum PrismBadgeTone
{
    Primary,
    Success,
    Warning,
    Error,
    Neutral
}

public class PrismBadge : PrismControlBase
{
    private PrismBadgeTone _tone = PrismBadgeTone.Primary;

    [DefaultValue(PrismBadgeTone.Primary)]
    public PrismBadgeTone Tone
    {
        get => _tone;
        set { _tone = value; Invalidate(); }
    }

    public PrismBadge()
    {
        Font = PrismTypography.GetFont(TextScale.Caption1, emphasized: true);
        Size = PrismDpi.ScaleSize(this, 76, 26);
    }

    protected override void OnDpiScaleChanged()
    {
        UpdateAutoSize();
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        UpdateAutoSize();
        Invalidate();
    }

    public void UpdateAutoSize()
    {
        if (IsDisposed) return;
        using var g = CreateGraphics();
        var sz = g.MeasureString(Text ?? string.Empty, Font, new PointF(0, 0), StringFormat.GenericTypographic);
        Size = new Size(Math.Max(S(28), (int)Math.Ceiling(sz.Width + Sf(20f))), Math.Max(S(24), (int)Math.Ceiling(sz.Height + Sf(10f))));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);

        (Color bg, Color fg) = _tone switch
        {
            PrismBadgeTone.Success => (Scheme.SuccessContainer, Scheme.Success),
            PrismBadgeTone.Warning => (Scheme.WarningContainer, Scheme.Warning),
            PrismBadgeTone.Error => (Scheme.ErrorContainer, Scheme.Error),
            PrismBadgeTone.Neutral => (Scheme.SurfaceContainerHighest, Scheme.OnSurfaceVariant),
            _ => (Scheme.PrimaryContainer, Scheme.OnPrimaryContainer)
        };

        var rect = new RectangleF(1, 1, Width - 3, Height - 3);
        using var path = PrismGraphics.CreateRoundedRectPath(rect, rect.Height / 2f);
        using var bBrush = new SolidBrush(bg);
        g.FillPath(bBrush, path);

        if (!string.IsNullOrEmpty(Text))
        {
            var sz = PrismGraphics.MeasureTextCrisp(g, Text, Font);
            PrismGraphics.DrawTextCrisp(g, Text, Font,
                new PointF(rect.X + (rect.Width - sz.Width) / 2f, rect.Y + (rect.Height - sz.Height) / 2f),
                fg);
        }
    }
}

public class PrismDivider : PrismControlBase
{
    public PrismDivider()
    {
        Height = S(2);
        Dock = DockStyle.Top;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        using var pen = new Pen(Scheme.OutlineVariant, 1f);
        float y = Height / 2f;
        e.Graphics.DrawLine(pen, 0, y, Width, y);
    }
}
