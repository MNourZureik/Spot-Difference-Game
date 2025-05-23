using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpotDifferenceGame.Colors
{
    internal class ColorsComparison
    {
        public static bool DifferenceDeltaE(Color c1, Color c2, double threshold = 20)
        {
            var lab1 = RgbToLab(c1);
            var lab2 = RgbToLab(c2);

            // CIE76: simple Euclidean distance
            double deltaL = lab1.L - lab2.L;
            double deltaA = lab1.A - lab2.A;
            double deltaB = lab1.B - lab2.B;
            double deltaE = Math.Sqrt(deltaL * deltaL + deltaA * deltaA + deltaB * deltaB);

            return deltaE >= threshold;
        }

        /// <summary>
        /// Convert an sRGB Color (0–255) to CIE Lab (L* in 0–100, a*, b* roughly –128–+127)
        /// </summary>
        private static (double L, double A, double B) RgbToLab(Color c)
        {
            // 1) normalize to 0–1
            double r = PivotRgb(c.R / 255.0);
            double g = PivotRgb(c.G / 255.0);
            double b = PivotRgb(c.B / 255.0);

            // 2) linear RGB → XYZ (D65)
            double x = r * 0.4124564 + g * 0.3575761 + b * 0.1804375;
            double y = r * 0.2126729 + g * 0.7151522 + b * 0.0721750;
            double z = r * 0.0193339 + g * 0.1191920 + b * 0.9503041;

            // 3) normalize for D65 white point
            x /= 0.95047;
            y /= 1.00000;
            z /= 1.08883;

            // 4) XYZ → Lab
            x = PivotXyz(x);
            y = PivotXyz(y);
            z = PivotXyz(z);

            double L = Math.Max(0, 116.0 * y - 16.0);
            double A = 500.0 * (x - y);
            double B = 200.0 * (y - z);

            return (L, A, B);
        }

        private static double PivotRgb(double v)
        {
            // sRGB γ-correction inverse
            return (v > 0.04045)
                ? Math.Pow((v + 0.055) / 1.055, 2.4)
                : v / 12.92;
        }
        private static double cbrt(double x) => x >= 0
            ? Math.Pow(x, 1.0 / 3.0)
            : -Math.Pow(-x, 1.0 / 3.0);
        private static double PivotXyz(double v)
        {
            // Lab f(t) function
            const double delta = 6.0 / 29.0;
            if (v > Math.Pow(delta, 3))
                return cbrt(v);
            else
                return v / (3 * delta * delta) + 4.0 / 29.0;
        }
    }
}
