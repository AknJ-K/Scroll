using System;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Scroll.Objects;
using osu.Game.Rulesets.Scroll.UI;
using osu.Game.Rulesets.UI;
using osuTK;

namespace osu.Game.Rulesets.Scroll.Mods
{
    public partial class ScrollModFlashlight : ModFlashlight<ScrollHitObject>
    {
        public override BindableFloat SizeMultiplier { get; } = new BindableFloat(1)
        {
            MinValue = 0.25f,
            MaxValue = 1.0f,
            Precision = 0.1f
        };

        public override BindableBool ComboBasedSize { get; } = new BindableBool(true);

        public override float DefaultFlashlightSize => 200;

        protected override Flashlight CreateFlashlight() => new ScrollFlashlight(this, playfield);

        private ScrollPlayfield playfield;

        public override void ApplyToDrawableRuleset(DrawableRuleset<ScrollHitObject> drawableRuleset)
        {
            playfield = (ScrollPlayfield)drawableRuleset.Playfield;
            base.ApplyToDrawableRuleset(drawableRuleset);
        }

        private partial class ScrollFlashlight : Flashlight
        {
            private readonly ScrollPlayfield playfield;

            public ScrollFlashlight(ScrollModFlashlight modFlashlight, ScrollPlayfield playfield)
                : base(modFlashlight)
            {
                this.playfield = playfield;

                FlashlightSize = new Vector2(0, GetSize());
                FlashlightSmoothness = 1.4f;
            }

            protected override void Update()
            {
                base.Update();

                FlashlightPosition = playfield.ToSpaceOfOtherDrawable(playfield.Characters[1].DrawPosition, this);
            }

            private const double scale_animation_speed = 1.0 / 1000;

            protected override void UpdateFlashlightSize(float size)
            {
                double relativeDelta = Math.Abs(FlashlightSize.Y - size) / DefaultFlashlightSize;
                double duration = relativeDelta / scale_animation_speed;
                this.TransformTo(nameof(FlashlightSize), new Vector2(0, size), duration);
            }

            protected override string FragmentShader => "CircularFlashlight";
        }
    }
}
