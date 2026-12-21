using System;
using System.Linq;
using osu.Game.Beatmaps.ControlPoints;

namespace osu.Game.Rulesets.Scroll.Utils
{
    public static partial class TimingUtils
    {
        public static double GetCurrentBeatAtTime(ControlPointInfo controlPoints, double time) =>
            accumulateAtTime(
                controlPoints,
                time,
                static (diff, point) => diff / point.BeatLength,
                true
            );

        public static double GetCurrentBarAtTime(ControlPointInfo controlPoints, double time) =>
            accumulateAtTime(
                controlPoints,
                time,
                static (diff, point) => diff / point.BeatLength / point.TimeSignature.Numerator,
                true
            );

        private static double accumulateAtTime(
            ControlPointInfo controlPoints,
            double time,
            Func<double, TimingControlPoint, double> accumulateFunc,
            bool floorBefore = false)
        {
            var timingPoints = controlPoints.TimingPoints;

            double remainingTime = time;
            double accumulation = 0;

            var firstPoint = timingPoints.FirstOrDefault(TimingControlPoint.DEFAULT);
            remainingTime -= firstPoint.Time;

            if (time < firstPoint.Time)
                accumulation -= 1;

            TimingControlPoint lastPoint = firstPoint;
            foreach (var timingPoint in timingPoints)
            {
                double timeDifference = Math.Min(timingPoint.Time - lastPoint.Time, remainingTime);
                if (floorBefore) accumulation = Math.Ceiling(accumulation);
                accumulation += accumulateFunc.Invoke(timeDifference, lastPoint);
                remainingTime -= timeDifference;

                lastPoint = timingPoint;

                if (remainingTime <= 0)
                    break;
            }

            if (remainingTime > 0)
            {
                if (floorBefore) accumulation = Math.Ceiling(accumulation);
                accumulation += accumulateFunc.Invoke(remainingTime, lastPoint);
            }

            return accumulation;
        }
    }
}
