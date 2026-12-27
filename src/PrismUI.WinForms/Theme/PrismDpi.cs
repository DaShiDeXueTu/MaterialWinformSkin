using System;
using System.Drawing;
using System.Windows.Forms;

namespace PrismUI.WinForms.Theme;

/// <summary>
/// PerMonitorV2 DPI scaling helpers so logical 96-DPI design tokens scale crisply
/// across 100%, 125%, 150%, 175%, and 200% Windows display scaling.
/// </summary>
public static class PrismDpi
{
    public const float BaseDpi = 96f;

    public static float ScaleFactor(Control? control)
    {
        if (control == null || control.IsDisposed) return 1f;
        int dpi = control.DeviceDpi;
        return dpi > 0 ? dpi / BaseDpi : 1f;
    }

    public static int Scale(Control? control, int logicalPx) =>
        (int)Math.Round(logicalPx * ScaleFactor(control));

    public static float ScaleF(Control? control, float logicalPx) =>
        logicalPx * ScaleFactor(control);

    public static Size ScaleSize(Control? control, int logicalW, int logicalH) =>
        new(Scale(control, logicalW), Scale(control, logicalH));

    public static Padding ScalePadding(Control? control, int all)
    {
        int p = Scale(control, all);
        return new Padding(p);
    }

    public static Padding ScalePadding(Control? control, int left, int top, int right, int bottom) =>
        new(Scale(control, left), Scale(control, top), Scale(control, right), Scale(control, bottom));
}
