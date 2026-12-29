
using System;

namespace osu.Game.Rulesets.Scroll.Utils
{
    public static partial class MathUtils
    {
        public static double Floor(double value, double step)
        {
            if (step != 0)
                return Math.Floor(value / step) * step;
            return value;
        }

        public static double Modulo(double x, double y)
        {
            double value = x % y;
            if (value < 0d)
            {
                value += y;
            }
            return value;
        }

        public static float Modulo(float x, float y)
        {
            float value = x % y;
            if (value < 0f)
            {
                value += y;
            }
            return value;
        }
    }
}
