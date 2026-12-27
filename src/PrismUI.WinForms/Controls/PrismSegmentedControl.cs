using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using PrismUI.WinForms.Animation;
using PrismUI.WinForms.Graphics;
using PrismUI.WinForms.Theme;

namespace PrismUI.WinForms.Controls;

public class PrismSegmentedControl : PrismControlBase
{
    private readonly List<string> _items = new() { "Option 1", "Option 2", "Option 3" };
    private int _selectedIndex = 0;
    private int _hoveredIndex = -1;
    private readonly PrismAnimator _slideAnim = new(0f);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public IReadOnlyList<string> Items => _items;

    [DefaultValue(0)]
    public int SelectedIndex
    {
        get => _selectedIndex;
        set
        {
            if (_items.Count == 0) return;
            int clamped = Math.Clamp(value, 0, _items.Count - 1);
            if (_selectedIndex == clamped) return;
            _selectedIndex = clamped;
            _slideAnim.AnimateTo(clamped, 220, PrismEasing.SpringOvershoot);
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public event EventHandler? SelectedIndexChanged;

    public PrismSegmentedControl()
    {
        Size = PrismDpi.ScaleSize(this, 360, 42);
        Font = PrismTypography.GetFont(TextScale.Callout, emphasized: true);
        Cursor = Cursors.Hand;
        _slideAnim.Updated += _ => Invalidate();
    }

    protected override void OnDpiScaleChanged()
    {
        Height = S(42);
    }

    public void SetItems(params string[] items)
    {
        _items.Clear();
        _items.AddRange(items);
        _selectedIndex = _items.Count > 0 ? Math.Clamp(_selectedIndex, 0, _items.Count - 1) : 0;
        _slideAnim.SetImmediate(_selectedIndex);
        Invalidate();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_items.Count == 0) return;
        float segW = Width / (float)_items.Count;
        int idx = Math.Clamp((int)(e.X / segW), 0, _items.Count - 1);
        if (idx != _hoveredIndex) { _hoveredIndex = idx; Invalidate(); }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hoveredIndex = -1;
        Invalidate();
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (_items.Count == 0) return;
        float segW = Width / (float)_items.Count;
        SelectedIndex = Math.Clamp((int)(e.X / segW), 0, _items.Count - 1);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);
        if (_items.Count == 0) return;

        float margin = Sf(1f);
        var outerRect = new RectangleF(margin, margin, Width - margin * 2f - 1f, Height - margin * 2f - 1f);
        float outerRadius = outerRect.Height / 2f;

        using var outerPath = PrismGraphics.CreateRoundedRectPath(outerRect, outerRadius);
        using (var bgBrush = new SolidBrush(Scheme.SurfaceContainerHighest))
        {
            g.FillPath(bgBrush, outerPath);
        }
        using (var outerPen = new Pen(PrismGraphics.WithAlpha(Scheme.OutlineVariant, 180), 1f))
        {
            g.DrawPath(outerPen, outerPath);
        }

        float pad = Sf(3f);
        float segW = (outerRect.Width - pad * 2f) / _items.Count;
        float segH = outerRect.Height - pad * 2f;

        float pillX = outerRect.X + pad + _slideAnim.Value * segW;
        var pillRect = new RectangleF(pillX, outerRect.Y + pad, segW, segH);
        using (var pillPath = PrismGraphics.CreateRoundedRectPath(pillRect, segH / 2f))
        {
            PrismGraphics.DrawSoftShadow(g, pillRect, segH / 2f, 1, Scheme.IsDark);
            using var pillBrush = new SolidBrush(Scheme.IsDark ? Scheme.SecondaryContainer : Scheme.SurfaceBright);
            g.FillPath(pillBrush, pillPath);
            using var pillPen = new Pen(PrismGraphics.WithAlpha(Scheme.OutlineVariant, 140), 1f);
            g.DrawPath(pillPen, pillPath);
        }

        for (int i = 0; i < _items.Count; i++)
        {
            var segRect = new RectangleF(outerRect.X + pad + i * segW, outerRect.Y + pad, segW, segH);

            if (i == _hoveredIndex && i != _selectedIndex)
            {
                using var hoverPath = PrismGraphics.CreateRoundedRectPath(segRect, segH / 2f);
                using var hoverBrush = new SolidBrush(PrismGraphics.WithAlpha(Scheme.OnSurface, 12));
                g.FillPath(hoverBrush, hoverPath);
            }

            Color textColor = i == _selectedIndex
                ? (Scheme.IsDark ? Scheme.OnSecondaryContainer : Scheme.Primary)
                : Scheme.OnSurfaceVariant;
            var sz = PrismGraphics.MeasureTextCrisp(g, _items[i], Font);
            PrismGraphics.DrawTextCrisp(
                g,
                _items[i],
                Font,
                new PointF(segRect.X + (segRect.Width - sz.Width) / 2f, segRect.Y + (segRect.Height - sz.Height) / 2f),
                textColor);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _slideAnim.Dispose();
        base.Dispose(disposing);
    }
}
