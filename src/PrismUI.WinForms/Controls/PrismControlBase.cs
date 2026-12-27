using System;
using System.Drawing;
using System.Windows.Forms;
using PrismUI.WinForms.Theme;
using PrismUI.WinForms.Theme.ColorEngine;

namespace PrismUI.WinForms.Controls;

public abstract class PrismControlBase : Control, IPrismThemed
{
    protected ColorScheme Scheme => ThemeManager.Current;
    protected float DpiScale => PrismDpi.ScaleFactor(this);
    protected int S(int logicalPx) => PrismDpi.Scale(this, logicalPx);
    protected float Sf(float logicalPx) => PrismDpi.ScaleF(this, logicalPx);

    protected PrismControlBase()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);
        DoubleBuffered = true;
        BackColor = Color.Transparent;
        ThemeManager.ThemeChanged += OnGlobalThemeChanged;
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        OnDpiScaleChanged();
        Invalidate();
    }

    protected virtual void OnDpiScaleChanged() { }

    private void OnGlobalThemeChanged(object? sender, ColorScheme scheme)
    {
        if (!IsDisposed)
        {
            ApplyTheme(scheme);
        }
    }

    public virtual void ApplyTheme(ColorScheme scheme)
    {
        Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ThemeManager.ThemeChanged -= OnGlobalThemeChanged;
        }
        base.Dispose(disposing);
    }
}

public abstract class PrismContainerControlBase : Panel, IPrismThemed
{
    protected ColorScheme Scheme => ThemeManager.Current;
    protected float DpiScale => PrismDpi.ScaleFactor(this);
    protected int S(int logicalPx) => PrismDpi.Scale(this, logicalPx);
    protected float Sf(float logicalPx) => PrismDpi.ScaleF(this, logicalPx);

    protected PrismContainerControlBase()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);
        DoubleBuffered = true;
        ThemeManager.ThemeChanged += OnGlobalThemeChanged;
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        OnDpiScaleChanged();
        Invalidate();
    }

    protected virtual void OnDpiScaleChanged() { }

    private void OnGlobalThemeChanged(object? sender, ColorScheme scheme)
    {
        if (!IsDisposed)
        {
            ApplyTheme(scheme);
        }
    }

    public virtual void ApplyTheme(ColorScheme scheme)
    {
        Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ThemeManager.ThemeChanged -= OnGlobalThemeChanged;
        }
        base.Dispose(disposing);
    }
}
