using System.Collections.Generic;
using System.Linq;
using osu.Game.Beatmaps;
using osu.Game.Beatmaps.ControlPoints;
using osu.Game.Graphics.UserInterface;
using osu.Game.Rulesets.Scroll.Utils;

namespace osu.Game.Rulesets.Scroll.Objects
{
    public class ScrollBarLineGenerator
    {
        public readonly List<BarLine> BarLines = new List<BarLine>();

        public ScrollBarLineGenerator(IBeatmap beatmap)
        {
            if (beatmap.HitObjects.Count == 0)
                return;

            var timingPoints = beatmap.ControlPointInfo.TimingPoints;

            if (timingPoints.Count == 0)
                return;

            double lastHitTime = 1 + beatmap.GetLastObjectTime();

            for (int i = 0; i < timingPoints.Count; i++)
            {
                TimingControlPoint currentTimingPoint = timingPoints[i];

                double endTime = i < timingPoints.Count - 1 ? timingPoints[i + 1].Time : lastHitTime + currentTimingPoint.BeatLength * currentTimingPoint.TimeSignature.Numerator;
                int beatIndex = 0;

                for (double t = currentTimingPoint.Time; t < endTime; t += currentTimingPoint.BeatLength / 4, beatIndex++)
                {
                    BarLines.Add(new BarLine
                    {
                        StartTime = t,
                        Major = beatIndex % 4 == 0,
                    });
                }
            }
        }
    }
}
