using osu.Framework.Allocation;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Scroll.UI;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Scroll.Objects.Drawables
{
    public partial class DrawableBarLine : DrawableHitObject<BarLine>
    {
        public new BarLine HitObject => base.HitObject;

        private Texture starTexture;
        private Texture dotTexture;

        private Sprite sprite;

        public DrawableBarLine()
            : this(null)
        {
        }

        public DrawableBarLine(BarLine barLine)
            : base(barLine)
        {
            Size = new Vector2(20);

            Origin = Anchor.Centre;
            Y = 0;
        }

        [BackgroundDependencyLoader]
        private void load(ScrollPlayfield playfield, TextureStore textures)
        {
            starTexture = textures.Get("Star");
            dotTexture = textures.Get("Dot");

            AddInternal(sprite = new Sprite
            {
                RelativeSizeAxes = Axes.Both,
                Texture = dotTexture,
                Colour = Color4.White
            });
        }

        protected override void OnApply()
        {
            base.OnApply();

            if (sprite != null && HitObject != null)
                sprite.Texture = HitObject.Major ? starTexture : dotTexture;
        }

        protected override void UpdateHitStateTransforms(ArmedState state)
        {
            using (BeginAbsoluteSequence(HitObject.StartTime))
                this.FlashColour(new Color4(1.5f, 1.5f, 1.5f, 1), 1000);
        }
    }
}
