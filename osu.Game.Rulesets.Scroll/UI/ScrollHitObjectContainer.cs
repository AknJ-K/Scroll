using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Layout;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Scroll.Objects;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.Scroll.UI
{
    internal partial class ScrollHitObjectContainer : HitObjectContainer
    {
        private readonly LayoutValue layoutCache = new LayoutValue(Invalidation.RequiredParentSizeToFit | Invalidation.DrawInfo);
        
        [Resolved]
        protected IBeatSyncProvider BeatSyncSource { get; private set; } = null!;

        public ScrollHitObjectContainer()
        {
            RelativeSizeAxes = Axes.Both;
            AddLayout(layoutCache);
        }

        protected override void UpdateAfterChildrenLife()
        {
            base.UpdateAfterChildrenLife();
            foreach (KeyValuePair<HitObjectLifetimeEntry, DrawableHitObject> aliveEntry in AliveEntries)
            {
                DrawableHitObject value = aliveEntry.Value;
                var timingPoint = BeatSyncSource.ControlPoints.TimingPointAt(value.HitObject.StartTime);
                double beat = (value.HitObject.StartTime - timingPoint.Time) / timingPoint.BeatLength;
                double measure = beat / timingPoint.TimeSignature.Numerator;
                value.X = DrawWidth * ((float)measure % 1);
                value.Y = ScrollPlayfield.LANE_HEIGHT * ((int)measure % ScrollPlayfield.LANE_COUNT);
                value.LifetimeStart = value.HitObject.StartTime - timingPoint.BeatLength * timingPoint.TimeSignature.Numerator;
            }
        }

        
    }
}