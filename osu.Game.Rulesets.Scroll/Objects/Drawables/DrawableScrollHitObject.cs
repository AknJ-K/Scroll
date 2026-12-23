using JetBrains.Annotations;
using osu.Framework.Graphics;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Game.Rulesets.Objects.Drawables;

namespace osu.Game.Rulesets.Scroll.Objects.Drawables
{
    public abstract partial class DrawableScrollHitObject : DrawableHitObject<ScrollHitObject>, IKeyBindingHandler<ScrollAction>
    {
        protected override float SamplePlaybackPosition => (float)MeasurePosition;
        public double MeasurePosition = 0.5f;

        public DrawableScrollHitObject(ScrollHitObject hitObject)
            : base(hitObject)
        {
        }

        public virtual bool OnPressed(KeyBindingPressEvent<ScrollAction> e) => false;
        public virtual void OnReleased(KeyBindingReleaseEvent<ScrollAction> e)
        {
        }
    }

    public abstract partial class DrawableScrollHitObject<TObject> : DrawableScrollHitObject
        where TObject : ScrollHitObject
    {
        public new TObject HitObject => (TObject)base.HitObject;

        protected DrawableScrollHitObject([CanBeNull] TObject hitObject)
            : base(hitObject)
        {
        }
    }
}
