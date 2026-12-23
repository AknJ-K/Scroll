using JetBrains.Annotations;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Game.Rulesets.Scroll.UI;

namespace osu.Game.Rulesets.Scroll.Objects.Drawables
{
    public partial class DrawableFreestyleTick : DrawableScrollHitObject<FreestyleTick>
    {
        public override bool DisplayResult => false;

        public DrawableFreestyleTick()
            : this(null)
        {
        }

        public DrawableFreestyleTick([CanBeNull] FreestyleTick hitObject)
            : base(hitObject)
        {
        }

        [BackgroundDependencyLoader]
        private void load(ScrollPlayfield playfield, TextureStore textures)
        {
            AddInternal(new Sprite
            {
                RelativeSizeAxes = Axes.Both,
                Texture = textures.Get("Symbols/Symbol"),
            });
        }

        public void TriggerResult(bool hit)
        {
            HitObject.StartTime = Time.Current;

            if (hit)
                ApplyMaxResult();
            else
                ApplyMinResult();
        }

        protected override void CheckForResult(bool userTriggered, double timeOffset)
        {
        }
    }
}
