using System;
using System.Drawing;

namespace PrismUI.WinForms.Theme.ColorEngine;

internal static class ColorMath
{
    private static readonly double[,] SrgbToXyz =
    {
        { 0.41233895, 0.35762064, 0.18051042 },
        { 0.2126, 0.7152, 0.0722 },
        { 0.01932141, 0.11916382, 0.95034478 }
    };

    private static readonly double[,] XyzToSrgb =
    {
        { 3.2413774792388685, -1.5376652402851851, -0.49885366846268053 },
        { -0.9691452513005321, 1.8758853451067872, 0.04156585616912061 },
        { 0.05562093689691305, -0.20395524564742123, 1.0571799111220335 }
    };

    public static readonly double[] WhitePointD65 = { 95.047, 100.0, 108.883 };

    public static int ArgbFromRgb(int red, int green, int blue) =>
        unchecked((int)(0xFF000000u | ((uint)(red & 255) << 16) | ((uint)(green & 255) << 8) | (uint)(blue & 255)));

    public static Color ColorFromArgb(int argb) => Color.FromArgb(argb);

    public static int ArgbFromColor(Color c) => c.ToArgb();

    public static int RedFromArgb(int argb) => (argb >> 16) & 255;
    public static int GreenFromArgb(int argb) => (argb >> 8) & 255;
    public static int BlueFromArgb(int argb) => argb & 255;

    public static double[] XyzFromArgb(int argb)
    {
        double r = Linearized(RedFromArgb(argb));
        double g = Linearized(GreenFromArgb(argb));
        double b = Linearized(BlueFromArgb(argb));
        return MatrixMultiply(r, g, b, SrgbToXyz);
    }

    public static int ArgbFromXyz(double x, double y, double z)
    {
        var linear = MatrixMultiply(x, y, z, XyzToSrgb);
        int r = Delinearized(linear[0]);
        int g = Delinearized(linear[1]);
        int b = Delinearized(linear[2]);
        return ArgbFromRgb(r, g, b);
    }

    public static double LstarFromArgb(int argb)
    {
        double y = XyzFromArgb(argb)[1];
        return 116.0 * LabF(y / 100.0) - 16.0;
    }

    public static double YFromLstar(double lstar) => 100.0 * LabInvF((lstar + 16.0) / 116.0);

    public static double LstarFromY(double y) => LabF(y / 100.0) * 116.0 - 16.0;

    public static double Linearized(int rgbComponent)
    {
        double normalized = rgbComponent / 255.0;
        if (normalized <= 0.040449936)
        {
            return normalized / 12.92 * 100.0;
        }
        return Math.Pow((normalized + 0.055) / 1.055, 2.4) * 100.0;
    }

    public static int Delinearized(double rgbComponent)
    {
        double normalized = rgbComponent / 100.0;
        double delinearized;
        if (normalized <= 0.0031308)
        {
            delinearized = normalized * 12.92;
        }
        else
        {
            delinearized = 1.055 * Math.Pow(normalized, 1.0 / 2.4) - 0.055;
        }
        return Math.Clamp((int)Math.Round(delinearized * 255.0), 0, 255);
    }

    public static double[] MatrixMultiply(double a, double b, double c, double[,] matrix) =>
        new[]
        {
            a * matrix[0, 0] + b * matrix[0, 1] + c * matrix[0, 2],
            a * matrix[1, 0] + b * matrix[1, 1] + c * matrix[1, 2],
            a * matrix[2, 0] + b * matrix[2, 1] + c * matrix[2, 2]
        };

    public static double Lerp(double start, double stop, double amount) =>
        (1.0 - amount) * start + amount * stop;

    public static double SanitizeDegreesDouble(double degrees)
    {
        degrees %= 360.0;
        if (degrees < 0) degrees += 360.0;
        return degrees;
    }

    public static int Signum(double num) => num < 0 ? -1 : num == 0 ? 0 : 1;

    private static double LabF(double t)
    {
        const double e = 216.0 / 24389.0;
        const double kappa = 24389.0 / 27.0;
        return t > e ? Math.Cbrt(t) : (kappa * t + 16.0) / 116.0;
    }

    private static double LabInvF(double ft)
    {
        const double e = 216.0 / 24389.0;
        const double kappa = 24389.0 / 27.0;
        double ft3 = ft * ft * ft;
        return ft3 > e ? ft3 : (116.0 * ft - 16.0) / kappa;
    }

    public static Color LerpColor(Color a, Color b, float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return Color.FromArgb(
            (int)Math.Round(a.A + (b.A - a.A) * t),
            (int)Math.Round(a.R + (b.R - a.R) * t),
            (int)Math.Round(a.G + (b.G - a.G) * t),
            (int)Math.Round(a.B + (b.B - a.B) * t));
    }
}
