using System;
using System.Drawing;

namespace PrismUI.WinForms.Theme.ColorEngine;

/// <summary>
/// Material 3 HCT (Hue, Chroma, Tone) perceptual color space.
/// </summary>
public readonly struct Hct
{
    public double Hue { get; }
    public double Chroma { get; }
    public double Tone { get; }
    public int Argb { get; }

    private Hct(int argb, double hue, double chroma, double tone)
    {
        Argb = argb;
        Hue = hue;
        Chroma = chroma;
        Tone = tone;
    }

    public Color ToColor() => Color.FromArgb(Argb);

    public static Hct FromColor(Color color) => FromInt(color.ToArgb());

    public static Hct FromInt(int argb)
    {
        var (hue, chroma) = HueAndChroma(argb);
        double tone = ColorMath.LstarFromArgb(argb);
        return new Hct(argb, hue, chroma, tone);
    }

    public static Hct From(double hue, double chroma, double tone)
    {
        int argb = SolveToInt(hue, chroma, tone);
        return FromInt(argb);
    }

    private static (double hue, double chroma) HueAndChroma(int argb)
    {
        var vc = ViewingConditions.SRgb;
        double[] xyz = ColorMath.XyzFromArgb(argb);
        double x = xyz[0], y = xyz[1], z = xyz[2];

        double rC = 0.401288 * x + 0.650173 * y - 0.051461 * z;
        double gC = -0.250268 * x + 1.204414 * y + 0.045854 * z;
        double bC = -0.002079 * x + 0.048952 * y + 0.953127 * z;

        double rD = vc.RgbD[0] * rC;
        double gD = vc.RgbD[1] * gC;
        double bD = vc.RgbD[2] * bC;

        double rAF = Math.Pow(vc.Fl * Math.Abs(rD) / 100.0, 0.42);
        double gAF = Math.Pow(vc.Fl * Math.Abs(gD) / 100.0, 0.42);
        double bAF = Math.Pow(vc.Fl * Math.Abs(bD) / 100.0, 0.42);

        double rA = ColorMath.Signum(rD) * 400.0 * rAF / (rAF + 27.13);
        double gA = ColorMath.Signum(gD) * 400.0 * gAF / (gAF + 27.13);
        double bA = ColorMath.Signum(bD) * 400.0 * bAF / (bAF + 27.13);

        double a = (11.0 * rA + -12.0 * gA + bA) / 11.0;
        double b = (rA + gA - 2.0 * bA) / 9.0;
        double u = (20.0 * rA + 20.0 * gA + 21.0 * bA) / 20.0;
        double p2 = (40.0 * rA + 20.0 * gA + bA) / 20.0;

        double atanDegrees = Math.Atan2(b, a) * 180.0 / Math.PI;
        double hue = ColorMath.SanitizeDegreesDouble(atanDegrees);

        double ac = p2 * vc.Nbb;
        double j = 100.0 * Math.Pow(ac / vc.Aw, vc.C * vc.Z);

        double huePrime = hue < 20.14 ? hue + 360.0 : hue;
        double eHue = 0.25 * (Math.Cos(huePrime * Math.PI / 180.0 + 2.0) + 3.8);
        double p1 = 50000.0 / 13.0 * eHue * vc.Nc * vc.Ncb;
        double t = p1 * Math.Sqrt(a * a + b * b) / (u + 0.305);
        double alpha = Math.Pow(t, 0.9) * Math.Pow(1.64 - Math.Pow(0.29, vc.BackgroundYToWhitePointY), 0.73);
        return (hue, alpha * Math.Sqrt(j / 100.0));
    }

    private static int SolveToInt(double hueDegrees, double chroma, double lstar)
    {
        if (chroma < 0.0001 || lstar <= 0.0 || lstar >= 100.0)
        {
            return ArgbFromLstarGray(lstar);
        }

        hueDegrees = ColorMath.SanitizeDegreesDouble(hueDegrees);
        double hueRadians = hueDegrees * Math.PI / 180.0;

        // Binary search chroma down from requested chroma until an in-gamut sRGB color
        // exists at the target tone (L*).
        double low = 0.0;
        double high = chroma;
        int bestArgb = ArgbFromLstarGray(lstar);

        for (int i = 0; i < 14; i++)
        {
            double mid = (low + high) * 0.5;
            if (TryFindInGamutAtTone(hueRadians, mid, lstar, out int candidate))
            {
                bestArgb = candidate;
                low = mid;
            }
            else
            {
                high = mid;
            }
        }

        // Also check full requested chroma first if high == chroma
        if (TryFindInGamutAtTone(hueRadians, chroma, lstar, out int exact))
        {
            return exact;
        }

        return bestArgb;
    }

    private static int ArgbFromLstarGray(double lstar)
    {
        lstar = Math.Clamp(lstar, 0.0, 100.0);
        int gray = ColorMath.Delinearized(ColorMath.YFromLstar(lstar));
        return ColorMath.ArgbFromRgb(gray, gray, gray);
    }

    private static bool TryFindInGamutAtTone(double hueRadians, double chroma, double targetLstar, out int argb)
    {
        double targetY = ColorMath.YFromLstar(targetLstar);
        double lowJ = 0.0;
        double highJ = 100.0;

        for (int iter = 0; iter < 18; iter++)
        {
            double midJ = (lowJ + highJ) * 0.5;
            double[] linRgb = Cam16ToLinRgb(midJ, chroma, hueRadians);
            double y = 0.2126 * linRgb[0] + 0.7152 * linRgb[1] + 0.0722 * linRgb[2];
            if (y < targetY)
            {
                lowJ = midJ;
            }
            else
            {
                highJ = midJ;
            }
        }

        double j = (lowJ + highJ) * 0.5;
        double[] finalLin = Cam16ToLinRgb(j, chroma, hueRadians);
        const double eps = -0.1;
        const double maxVal = 100.1;

        if (finalLin[0] >= eps && finalLin[0] <= maxVal &&
            finalLin[1] >= eps && finalLin[1] <= maxVal &&
            finalLin[2] >= eps && finalLin[2] <= maxVal)
        {
            argb = ColorMath.ArgbFromRgb(
                ColorMath.Delinearized(finalLin[0]),
                ColorMath.Delinearized(finalLin[1]),
                ColorMath.Delinearized(finalLin[2]));
            return true;
        }

        argb = 0;
        return false;
    }

    private static double[] Cam16ToLinRgb(double j, double c, double hueRadians)
    {
        var vc = ViewingConditions.SRgb;
        double alpha = (c == 0.0 || j == 0.0) ? 0.0 : c / Math.Sqrt(j / 100.0);
        double t = Math.Pow(alpha / Math.Pow(1.64 - Math.Pow(0.29, vc.BackgroundYToWhitePointY), 0.73), 1.0 / 0.9);
        double eHue = 0.25 * (Math.Cos(hueRadians + 2.0) + 3.8);
        double ac = vc.Aw * Math.Pow(j / 100.0, 1.0 / (vc.C * vc.Z));
        double p1 = eHue * (50000.0 / 13.0) * vc.Nc * vc.Ncb;
        double p2 = ac / vc.Nbb;

        double gamma = 23.0 * (p2 + 0.305) * t / (23.0 * p1 + 11.0 * t * Math.Cos(hueRadians) + 108.0 * t * Math.Sin(hueRadians));
        double a = gamma * Math.Cos(hueRadians);
        double b = gamma * Math.Sin(hueRadians);

        double rA = (460.0 * p2 + 451.0 * a + 288.0 * b) / 1403.0;
        double gA = (460.0 * p2 - 891.0 * a - 261.0 * b) / 1403.0;
        double bA = (460.0 * p2 - 220.0 * a - 6300.0 * b) / 1403.0;

        double rCBase = Math.Max(0.0, (27.13 * Math.Abs(rA)) / (400.0 - Math.Abs(rA)));
        double rC = ColorMath.Signum(rA) * (100.0 / vc.Fl) * Math.Pow(rCBase, 1.0 / 0.42);
        double gCBase = Math.Max(0.0, (27.13 * Math.Abs(gA)) / (400.0 - Math.Abs(gA)));
        double gC = ColorMath.Signum(gA) * (100.0 / vc.Fl) * Math.Pow(gCBase, 1.0 / 0.42);
        double bCBase = Math.Max(0.0, (27.13 * Math.Abs(bA)) / (400.0 - Math.Abs(bA)));
        double bC = ColorMath.Signum(bA) * (100.0 / vc.Fl) * Math.Pow(bCBase, 1.0 / 0.42);

        double rF = rC / vc.RgbD[0];
        double gF = gC / vc.RgbD[1];
        double bF = bC / vc.RgbD[2];

        double x = 1.86206786 * rF - 1.01125463 * gF + 0.14918677 * bF;
        double y = 0.38752654 * rF + 0.62144744 * gF - 0.00897398 * bF;
        double z = -0.01584150 * rF - 0.03412294 * gF + 1.04996444 * bF;

        return new[]
        {
            3.2413774792388685 * x - 1.5376652402851851 * y - 0.49885366846268053 * z,
            -0.9691452513005321 * x + 1.8758853451067872 * y + 0.04156585616912061 * z,
            0.05562093689691305 * x - 0.20395524564742123 * y + 1.0571799111220335 * z
        };
    }
}
