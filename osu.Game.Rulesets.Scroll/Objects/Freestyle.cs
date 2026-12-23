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

            for (int i = 0; i < RequiredHits; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                AddNested(new FreestyleTick
                {
                    StartTime = StartTime,
                    Samples = Samples,
                });
            }
        }

        protected override HitWindows CreateHitWindows() => HitWindows.Empty;
    }
}
