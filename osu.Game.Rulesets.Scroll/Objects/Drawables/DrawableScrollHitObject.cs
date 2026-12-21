using osu.Game.Rulesets.Objects.Drawables;

namespace osu.Game.Rulesets.Scroll.Objects.Drawables
{
    public abstract partial class DrawableScrollHitObject : DrawableHitObject<ScrollHitObject>
    {
        public DrawableScrollHitObject(ScrollHitObject hitObject)
            : base(hitObject)
        {

        }
    }
}
