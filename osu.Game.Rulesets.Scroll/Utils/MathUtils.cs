
namespace osu.Game.Rulesets.Scroll.Utils
{
    public static partial class MathUtils
    {
        public static double Modulo(double x, double y)
        {
            double value = x % y;
            if (value < 0d)
            {
                value += y;
            }
            value += 0d;
            return value;
        }

        public static float Modulo(float x, float y)
        {
            float value = x % y;
            if (value < 0f)
            {
                value += y;
            }
            value += 0f;
            return value;
        }
    }
}
