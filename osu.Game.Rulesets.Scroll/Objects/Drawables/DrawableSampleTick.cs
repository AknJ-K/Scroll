
using JetBrains.Annotations;
using osu.Game.Rulesets.Objects.Drawables;

namespace osu.Game.Rulesets.Scroll.Objects.Drawables
{
    public partial class DrawableSampleTick : DrawableScrollHitObject<SampleTick>
    {
        public double Offset = double.NegativeInfinity;

        public DrawableSampleTick()
            : this(null)
        {
        }

        public DrawableSampleTick([CanBeNull] SampleTick hitObject)
            : base(hitObject)
        {
        }

        public void TriggerResult(bool hit)
        {
            if (hit)
                ApplyMaxResult();
            else
                ApplyMinResult();
        }

        protected override void CheckForResult(bool userTriggered, double timeOffset)
        {
            if ((timeOffset + Offset) > 0)
                TriggerResult(true);
        }
    }
}
