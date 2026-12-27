using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using PrismUI.WinForms.Animation;
using PrismUI.WinForms.Graphics;
using PrismUI.WinForms.Theme;

namespace PrismUI.WinForms.Controls;

public sealed class NavigationItem
{
    public string Id { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public PrismGlyph Glyph { get; init; } = PrismGlyph.Home;
    public string? Badge { get; init; }
}

public class PrismNavigationSidebar : PrismControlBase
{
    private readonly List<NavigationItem> _items = new();
    private int _selectedIndex = 0;
    private int _hoveredIndex = -1;
    private string _headerTitle = "Prism UI";
    private string _headerSubtitle = "Material 3";

    [DefaultValue("Prism UI")]
    public string HeaderTitle
    {
        get => _headerTitle;
        set { _headerTitle = value ?? string.Empty; Invalidate(); }
    }

    [DefaultValue("Material 3")]
    public string HeaderSubtitle
    {
        get => _headerSubtitle;
        set { _headerSubtitle = value ?? string.Empty; Invalidate(); }
    }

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
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }
    }

    public event EventHandler? SelectedIndexChanged;

    public PrismNavigationSidebar()
    {
        Width = S(248);
        Dock = DockStyle.Left;
        Cursor = Cursors.Hand;
    }

    protected override void OnDpiScaleChanged()
    {
        Width = S(248);
    }

    public void SetItems(params NavigationItem[] items)
    {
        _items.Clear();
        _items.AddRange(items);
        _selectedIndex = _items.Count > 0 ? Math.Clamp(_selectedIndex, 0, _items.Count - 1) : 0;
        Invalidate();
    }

    private float HeaderHeight => Sf(80f);
    private float ItemHeight => Sf(46f);
    private float ItemGap => Sf(5f);

    private int HitTest(int y)
    {
        float relY = y - HeaderHeight;
        if (relY < 0) return -1;
        int idx = (int)(relY / (ItemHeight + ItemGap));
        return idx >= 0 && idx < _items.Count ? idx : -1;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int idx = HitTest(e.Y);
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
        int idx = HitTest(e.Y);
        if (idx >= 0) SelectedIndex = idx;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);
        g.Clear(Scheme.SurfaceContainerLow);

        using (var sepPen = new Pen(Scheme.OutlineVariant, 1f))
        {
            g.DrawLine(sepPen, Width - 1, 0, Width - 1, Height);
        }

        // Header logo & titles
        float logoSize = Sf(38f);
        float logoX = Sf(16f);
        float logoY = (HeaderHeight - logoSize) / 2f;
        using (var logoBrush = new SolidBrush(Scheme.PrimaryContainer))
        using (var logoPath = PrismGraphics.CreateRoundedRectPath(new RectangleF(logoX, logoY, logoSize, logoSize), Sf(11f)))
        {
            g.FillPath(logoBrush, logoPath);
        }
        float glyphPad = Sf(9f);
        PrismGlyphPainter.Draw(g, PrismGlyph.Sparkles,
            new RectangleF(logoX + glyphPad, logoY + glyphPad, logoSize - glyphPad * 2f, logoSize - glyphPad * 2f),
            Scheme.OnPrimaryContainer, Math.Max(1.5f, Sf(1.8f)));

        using (var titleFont = PrismTypography.GetFont(TextScale.Title3, emphasized: true))
        using (var subFont = PrismTypography.GetFont(TextScale.Caption1))
        {
            var tSz = PrismGraphics.MeasureTextCrisp(g, _headerTitle, titleFont);
            var sSz = PrismGraphics.MeasureTextCrisp(g, _headerSubtitle, subFont);
            float textX = logoX + logoSize + Sf(12f);
            float totalH = tSz.Height + sSz.Height + Sf(2f);
            float ty = (HeaderHeight - totalH) / 2f;
            PrismGraphics.DrawTextCrisp(g, _headerTitle, titleFont, new PointF(textX, ty), Scheme.OnSurface);
            PrismGraphics.DrawTextCrisp(g, _headerSubtitle, subFont, new PointF(textX, ty + tSz.Height + Sf(2f)), Scheme.OnSurfaceVariant);
        }

        using var itemFont = PrismTypography.GetFont(TextScale.Callout, emphasized: false);
        using var itemActiveFont = PrismTypography.GetFont(TextScale.Callout, emphasized: true);
        using var badgeFont = PrismTypography.GetFont(TextScale.Caption2, emphasized: true);

        float itemH = ItemHeight;
        float itemGap = ItemGap;
        float pillInsetX = Sf(12f);
        float iconSize = Sf(19f);

        for (int i = 0; i < _items.Count; i++)
        {
            var item = _items[i];
            float y = HeaderHeight + i * (itemH + itemGap);
            var pillRect = new RectangleF(pillInsetX, y, Width - pillInsetX * 2f - 1f, itemH);
            bool active = i == _selectedIndex;
            bool hovered = i == _hoveredIndex;

            if (active || hovered)
            {
                Color pillColor = active
                    ? Scheme.SecondaryContainer
                    : PrismGraphics.WithAlpha(Scheme.OnSurface, 12);
                using var path = PrismGraphics.CreateRoundedRectPath(pillRect, pillRect.Height / 2f);
                using var brush = new SolidBrush(pillColor);
                g.FillPath(brush, path);
            }

            Color fg = active ? Scheme.OnSecondaryContainer : Scheme.OnSurfaceVariant;
            float iconX = pillRect.X + Sf(16f);
            PrismGlyphPainter.Draw(g, item.Glyph,
                new RectangleF(iconX, y + (itemH - iconSize) / 2f, iconSize, iconSize),
                fg, Math.Max(1.4f, Sf(active ? 2.0f : 1.7f)));

            var font = active ? itemActiveFont : itemFont;
            var sz = PrismGraphics.MeasureTextCrisp(g, item.Label, font);
            PrismGraphics.DrawTextCrisp(g, item.Label, font,
                new PointF(iconX + iconSize + Sf(12f), y + (itemH - sz.Height) / 2f), fg);

            if (!string.IsNullOrEmpty(item.Badge))
            {
                var bSz = PrismGraphics.MeasureTextCrisp(g, item.Badge, badgeFont);
                float bh = Math.Max(Sf(20f), bSz.Height + Sf(6f));
                float bw = Math.Max(bh, bSz.Width + Sf(12f));
                var bRect = new RectangleF(pillRect.Right - bw - Sf(10f), y + (itemH - bh) / 2f, bw, bh);
                using var bPath = PrismGraphics.CreateRoundedRectPath(bRect, bh / 2f);
                using var bBrush = new SolidBrush(active ? Scheme.Primary : Scheme.SurfaceContainerHighest);
                g.FillPath(bBrush, bPath);
                PrismGraphics.DrawTextCrisp(g, item.Badge, badgeFont,
                    new PointF(bRect.X + (bw - bSz.Width) / 2f, bRect.Y + (bh - bSz.Height) / 2f),
                    active ? Scheme.OnPrimary : Scheme.OnSurfaceVariant);
            }
        }
    }
}

public class PrismTabView : PrismControlBase
{
    private readonly List<string> _tabs = new() { "Overview", "Components", "Tokens" };
    private int _selectedIndex = 0;
    private int _hoveredIndex = -1;
    private readonly PrismAnimator _indicatorAnim = new(0f);

    [DefaultValue(0)]
    public int SelectedIndex
    {
        get => _selectedIndex;
        set
        {
            if (_tabs.Count == 0) return;
            int clamped = Math.Clamp(value, 0, _tabs.Count - 1);
            if (_selectedIndex == clamped) return;
            _selectedIndex = clamped;
            _indicatorAnim.AnimateTo(clamped, 210, PrismEasing.Standard);
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public event EventHandler? SelectedIndexChanged;

    public PrismTabView()
    {
        Size = PrismDpi.ScaleSize(this, 360, 46);
        Font = PrismTypography.GetFont(TextScale.Callout, emphasized: true);
        Cursor = Cursors.Hand;
        _indicatorAnim.Updated += _ => Invalidate();
    }

    protected override void OnDpiScaleChanged()
    {
        Height = S(46);
    }

    public void SetTabs(params string[] tabs)
    {
        _tabs.Clear();
        _tabs.AddRange(tabs);
        _selectedIndex = _tabs.Count > 0 ? Math.Clamp(_selectedIndex, 0, _tabs.Count - 1) : 0;
        _indicatorAnim.SetImmediate(_selectedIndex);
        Invalidate();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_tabs.Count == 0) return;
        float tabW = Width / (float)_tabs.Count;
        int idx = Math.Clamp((int)(e.X / tabW), 0, _tabs.Count - 1);
        if (idx != _hoveredIndex) { _hoveredIndex = idx; Invalidate(); }
    }

    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hoveredIndex = -1; Invalidate(); }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (_tabs.Count == 0) return;
        float tabW = Width / (float)_tabs.Count;
        SelectedIndex = Math.Clamp((int)(e.X / tabW), 0, _tabs.Count - 1);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PrismGraphics.ConfigureHighQuality(g);
        if (_tabs.Count == 0) return;

        Color bg = Parent?.BackColor ?? Scheme.Surface;
        if (bg == Color.Transparent) bg = Scheme.Surface;
        g.Clear(bg);

        using (var linePen = new Pen(Scheme.OutlineVariant, 1f))
        {
            g.DrawLine(linePen, 0, Height - 1, Width, Height - 1);
        }

        float indH = Sf(3f);
        float tabW = Width / (float)_tabs.Count;
        for (int i = 0; i < _tabs.Count; i++)
        {
            var rect = new RectangleF(i * tabW, 0, tabW, Height - indH);
            if (i == _hoveredIndex)
            {
                using var hBrush = new SolidBrush(PrismGraphics.WithAlpha(Scheme.Primary, 14));
                g.FillRectangle(hBrush, rect);
            }

            Color fg = i == _selectedIndex ? Scheme.Primary : Scheme.OnSurfaceVariant;
            var sz = PrismGraphics.MeasureTextCrisp(g, _tabs[i], Font);
            PrismGraphics.DrawTextCrisp(g, _tabs[i], Font,
                new PointF(rect.X + (rect.Width - sz.Width) / 2f, rect.Y + (rect.Height - sz.Height) / 2f),
                fg);
        }

        float indW = Math.Min(Sf(64f), tabW * 0.52f);
        float indX = _indicatorAnim.Value * tabW + (tabW - indW) / 2f;
        using var indPath = PrismGraphics.CreateRoundedRectPath(new RectangleF(indX, Height - indH - 1f, indW, indH), indH / 2f);
        using var indBrush = new SolidBrush(Scheme.Primary);
        g.FillPath(indBrush, indPath);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _indicatorAnim.Dispose();
        base.Dispose(disposing);
    }
}
