using JetBrains.Annotations;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Scroll.UI;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Scroll.Objects.Drawables
{
    public partial class DrawableFreestyleTick : DrawableScrollHitObject<FreestyleTick>
    {
        public override bool DisplayResult => false;

        public ScrollAction? PressedAction = null;

        public Sprite SymbolSprite;

        public DrawableFreestyleTick()
            : this(null)
        {
        }

        public DrawableFreestyleTick([CanBeNull] FreestyleTick hitObject)
            : base(hitObject)
        {
            RelativeSizeAxes = Axes.Both;
        }

        [BackgroundDependencyLoader]
        private void load(ScrollPlayfield playfield, TextureStore textures)
        {
            var color = Color4.FromHsv(
                new Vector4(
                    (float)HitObject.FreestylePosition,
                    0.1f,
                    0.8f,
                    1
                )
            );
            AddInternal(SymbolSprite = new Sprite
            {
                RelativeSizeAxes = Axes.Both,
                Texture = textures.Get("Symbols/FreestyleSymbol"),
                Colour = color,
            });
        }

        public void TriggerResult(bool hit, ScrollAction? pressedAction = null)
        {
            PressedAction = pressedAction;

            if (hit)
                ApplyMaxResult();
            else
                ApplyMinResult();
        }

        protected override void CheckForResult(bool userTriggered, double timeOffset)
        {
        }

        protected override void UpdateHitStateTransforms(ArmedState state)
        {
            switch (state)
            {
                case ArmedState.Idle:
                    PressedAction = null;
                    SymbolSprite.Alpha = 1.0f;
                    break;

                case ArmedState.Hit:
                case ArmedState.Miss:
                    SymbolSprite.FadeOut(100);
                    break;
            }
        }
    }
}
