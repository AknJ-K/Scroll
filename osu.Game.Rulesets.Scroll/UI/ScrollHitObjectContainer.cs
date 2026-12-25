using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Layout;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Objects.Types;
using osu.Game.Rulesets.Scroll.Objects;
using osu.Game.Rulesets.Scroll.Objects.Drawables;
using osu.Game.Rulesets.Scroll.Utils;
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

        public override void Add(HitObjectLifetimeEntry entry)
        {
            if (IsLoaded)
                setComputedLifetime(entry);

            base.Add(entry);
        }

        protected override void Update()
        {
            base.Update();

            if (layoutCache.IsValid) return;

            foreach (var entry in Entries)
                setComputedLifetime(entry);
        }

        protected override void UpdateAfterChildrenLife()
        {
            base.UpdateAfterChildrenLife();
            foreach (KeyValuePair<HitObjectLifetimeEntry, DrawableHitObject> aliveEntry in AliveEntries)
            {
                DrawableHitObject value = aliveEntry.Value;

                setPosition(value);
                if (value is DrawableFreestyle)
                {
                    foreach (var nested in value.NestedHitObjects)
                    {
                        setPosition(nested, true, value);
                    }
                }
                setComputedLifetime(aliveEntry.Key);
            }
        }

        private void setPosition(DrawableHitObject drawable, bool isNested = false, DrawableHitObject parent = null)
        {
            double currentMeasure = TimingUtils.GetCurrentBarAtTime(BeatSyncSource.ControlPoints, BeatSyncSource.Clock.CurrentTime + ScrollPlayfield.CLOCK_POSITION_OFFSET);
            double measure = TimingUtils.GetCurrentBarAtTime(BeatSyncSource.ControlPoints, drawable.HitObject.StartTime + ScrollPlayfield.CLOCK_POSITION_OFFSET);
            double measurePosition = MathUtils.Modulo(measure, 1);

            if (drawable is DrawableScrollHitObject drawableScrollHitObject)
                drawableScrollHitObject.MeasurePosition = measurePosition;
            drawable.X = DrawWidth * (float)measurePosition;
            if (isNested)
            {
                double parentMeasure = TimingUtils.GetCurrentBarAtTime(BeatSyncSource.ControlPoints, parent.HitObject.StartTime + ScrollPlayfield.CLOCK_POSITION_OFFSET);
                drawable.Y = ScrollPlayfield.LANE_HEIGHT * ((int)measure - (int)parentMeasure);
            }
            else
            {
                drawable.Y = ScrollPlayfield.LANE_HEIGHT * ((int)measure - (int)currentMeasure);
            }
        }

        private void setComputedLifetime(HitObjectLifetimeEntry entry)
        {
            var timingPoint = BeatSyncSource.ControlPoints.TimingPointAt(entry.HitObject.StartTime);
            entry.LifetimeStart = entry.HitObject.StartTime - (timingPoint.BeatLength * timingPoint.TimeSignature.Numerator * 4);
            entry.LifetimeEnd = entry.HitObject.GetEndTime() + 5000;
        }
    }
}
