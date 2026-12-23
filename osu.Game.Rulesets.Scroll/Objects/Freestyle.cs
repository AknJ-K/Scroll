using System;
using System.Threading;
using osu.Game.Rulesets.Objects.Types;
using osu.Game.Rulesets.Scoring;

namespace osu.Game.Rulesets.Scroll.Objects
{
    public class Freestyle : ScrollHitObject, IHasDuration
    {
        public double EndTime
        {
            get => StartTime + Duration;
            set => Duration = value - StartTime;
        }

        public double Duration { get; set; }

        public int RequiredHits = 10;

        protected override void CreateNestedHitObjects(CancellationToken cancellationToken)
        {
            base.CreateNestedHitObjects(cancellationToken);

            double maxI = Math.Max(1, RequiredHits - 1);
            for (int i = 0; i < RequiredHits; i++)
            {
                double progress = i / maxI;
                cancellationToken.ThrowIfCancellationRequested();
                AddNested(new FreestyleTick
                {
                    StartTime = StartTime + Duration * progress,
                    Samples = Samples,
                    FreestylePosition = progress,
                });
            }
        }

        protected override HitWindows CreateHitWindows() => HitWindows.Empty;
    }
}
