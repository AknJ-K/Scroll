using System.Collections.Generic;
using System.Threading;
using osu.Game.Audio;

namespace osu.Game.Rulesets.Scroll.Objects
{
    public class Hit : ScrollHitObject
    {
        public ScrollAction[] Actions;

        public IDictionary<double, IList<HitSampleInfo>> AdditionalSamples = new Dictionary<double, IList<HitSampleInfo>>();

        protected override void CreateNestedHitObjects(CancellationToken cancellationToken)
        {
            base.CreateNestedHitObjects(cancellationToken);

            foreach (var sample in AdditionalSamples)
            {
                cancellationToken.ThrowIfCancellationRequested();
                AddNested(new SampleTick
                {
                    StartTime = StartTime + sample.Key,
                    Samples = sample.Value
                });
            }
        }
    }
}
