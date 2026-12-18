using System.Collections.Generic;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Scoring;

namespace osu.Game.Rulesets.Scroll.Scoring
{
    public partial class ScrollHealthProcessor : LegacyDrainingHealthProcessor
    {
        public ScrollHealthProcessor(double drainStartTime)
            : base(drainStartTime)
        {
        }

        protected override IEnumerable<HitObject> EnumerateTopLevelHitObjects() => Beatmap.HitObjects;

        protected override IEnumerable<HitObject> EnumerateNestedHitObjects(HitObject hitObject) => hitObject.NestedHitObjects;

        protected override double GetHealthIncreaseFor(HitObject hitObject, HitResult result)
        {
            double increase = 0;

            switch (result)
            {
                case HitResult.Miss:
                    return -(Beatmap.Difficulty.DrainRate + 1) * 0.03;
                case HitResult.Ok:
                    increase = 0.03 - Beatmap.Difficulty.DrainRate * 0.002;
                    break;

                case HitResult.Great:
                    increase = 0.03 - Beatmap.Difficulty.DrainRate * 0.0005;
                    break;
            }

            return HpMultiplierNormal * increase;
        }
    }
}
