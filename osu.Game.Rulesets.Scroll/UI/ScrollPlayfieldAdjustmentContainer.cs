using System;
using osu.Framework.Graphics;
using osu.Game.Rulesets.Scroll.UI;
using osu.Game.Utils;
using osuTK;

namespace osu.Game.Rulesets.UI.Scrolling
{
    public partial class ScrollPlayfieldAdjustmentContainer : PlayfieldAdjustmentContainer
    {
        public const float ASPECT = 32f / 9f;
        public const float BASE_HEIGHT = 200;

        public ScrollPlayfieldAdjustmentContainer()
        {
            RelativeSizeAxes = Axes.None;

            Anchor = Anchor.Centre;
            Origin = Anchor.Centre;

            Size = new Vector2(BASE_HEIGHT * ASPECT, BASE_HEIGHT);
        }

        protected override void Update()
        {
            base.Update();

            const float base_relative_height = BASE_HEIGHT / 300;

            float relativeHeight = base_relative_height;

            float currentAspect = Parent!.ChildSize.X / Parent!.ChildSize.Y;
            relativeHeight *= currentAspect / ASPECT;

            // relativeHeight = Math.Min(relativeHeight, 1f / 3f);
            Scale = new Vector2(Parent!.ChildSize.Y / 300f * (relativeHeight / base_relative_height));
        }
    }
}
