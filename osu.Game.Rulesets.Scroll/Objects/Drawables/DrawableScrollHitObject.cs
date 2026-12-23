using osu.Game.Rulesets.Objects.Drawables;

namespace osu.Game.Rulesets.Scroll.Objects.Drawables
{
    public abstract partial class DrawableScrollHitObject : DrawableHitObject<ScrollHitObject>
    {
        protected override float SamplePlaybackPosition => (float)MeasurePosition;
        public double MeasurePosition = 0.5f;

        public DrawableScrollHitObject(ScrollHitObject hitObject)
            : base(hitObject)
        {

        }
    }
}
