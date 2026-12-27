using System;

namespace PrismUI.WinForms.Theme.ColorEngine;

internal sealed class ViewingConditions
{
    public static readonly ViewingConditions SRgb = Make();

    public double BackgroundYToWhitePointY { get; }
    public double Aw { get; }
    public double Nbb { get; }
    public double Ncb { get; }
    public double C { get; }
    public double Nc { get; }
    public double[] RgbD { get; }
    public double Fl { get; }
    public double FlRoot { get; }
    public double Z { get; }

    private ViewingConditions(
        double backgroundYToWhitePointY,
        double aw,
        double nbb,
        double ncb,
        double c,
        double nc,
        double[] rgbD,
        double fl,
        double flRoot,
        double z)
    {
        BackgroundYToWhitePointY = backgroundYToWhitePointY;
        Aw = aw;
        Nbb = nbb;
        Ncb = ncb;
        C = c;
        Nc = nc;
        RgbD = rgbD;
        Fl = fl;
        FlRoot = flRoot;
        Z = z;
    }

    private static ViewingConditions Make()
    {
        double[] whitePoint = ColorMath.WhitePointD65;
        double adaptingLuminance = 200.0 / Math.PI * ColorMath.YFromLstar(50.0) / 100.0;
        const double backgroundLstar = 50.0;
        const double surround = 2.0;

        double rW = whitePoint[0] * 0.401288 + whitePoint[1] * 0.650173 + whitePoint[2] * -0.051461;
        double gW = whitePoint[0] * -0.250268 + whitePoint[1] * 1.204414 + whitePoint[2] * 0.045854;
        double bW = whitePoint[0] * -0.002079 + whitePoint[1] * 0.048952 + whitePoint[2] * 0.953127;

        const double f = 0.8 + surround / 10.0;
        double c = f >= 0.9
            ? ColorMath.Lerp(0.59, 0.69, (f - 0.9) * 10.0)
            : ColorMath.Lerp(0.525, 0.59, (f - 0.8) * 10.0);

        double d = f * (1.0 - (1.0 / 3.6) * Math.Exp((-adaptingLuminance - 42.0) / 92.0));
        d = Math.Clamp(d, 0.0, 1.0);
        const double nc = f;

        double[] rgbD =
        {
            d * (100.0 / rW) + 1.0 - d,
            d * (100.0 / gW) + 1.0 - d,
            d * (100.0 / bW) + 1.0 - d
        };

        double k = 1.0 / (5.0 * adaptingLuminance + 1.0);
        double k4 = k * k * k * k;
        double k4F = 1.0 - k4;
        double fl = (k4 * adaptingLuminance) + (0.1 * k4F * k4F * Math.Cbrt(5.0 * adaptingLuminance));
        double n = ColorMath.YFromLstar(backgroundLstar) / whitePoint[1];
        double z = 1.48 + Math.Sqrt(n);
        double nbb = 0.725 / Math.Pow(n, 0.2);
        double ncb = nbb;

        double[] rgbAFactors =
        {
            Math.Pow(fl * rgbD[0] * rW / 100.0, 0.42),
            Math.Pow(fl * rgbD[1] * gW / 100.0, 0.42),
            Math.Pow(fl * rgbD[2] * bW / 100.0, 0.42)
        };

        double[] rgbA =
        {
            400.0 * rgbAFactors[0] / (rgbAFactors[0] + 27.13),
            400.0 * rgbAFactors[1] / (rgbAFactors[1] + 27.13),
            400.0 * rgbAFactors[2] / (rgbAFactors[2] + 27.13)
        };

        double aw = (40.0 * rgbA[0] + 20.0 * rgbA[1] + rgbA[2]) / 20.0 * nbb;

        return new ViewingConditions(
            n, aw, nbb, ncb, c, nc, rgbD, fl, Math.Pow(fl, 0.25), z);
    }
}
