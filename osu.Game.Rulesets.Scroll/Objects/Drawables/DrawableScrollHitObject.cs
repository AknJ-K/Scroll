// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Game.Audio;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Scroll.UI;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Scroll.Objects.Drawables
{
    public partial class DrawableScrollHitObject : DrawableHitObject<ScrollHitObject>, IKeyBindingHandler<ScrollAction>
    {
        public ScrollAction HitAction { get; internal set; }

        private bool validActionPressed;

        public DrawableScrollHitObject(ScrollHitObject hitObject)
            : base(hitObject)
        {
            Size = new Vector2(40);

            Origin = Anchor.Centre;
            Y = 0;

            HitAction = hitObject.Action;
        }

        [BackgroundDependencyLoader]
        private void load(ScrollPlayfield playfield, TextureStore textures)
        {
            AddInternal(new Sprite
            {
                RelativeSizeAxes = Axes.Both,
                Texture = textures.Get($"Symbols/Symbol{(int)HitAction}"),
            });
        }

        protected override void CheckForResult(bool userTriggered, double timeOffset)
        {
            if (!userTriggered)
            {
                if (!HitObject.HitWindows.CanBeHit(timeOffset))
                    ApplyMinResult();
                return;
            }

            var result = HitObject.HitWindows.ResultFor(timeOffset);
            if (result == Rulesets.Scoring.HitResult.None)
                return;

            if (!validActionPressed)
                ApplyMinResult();
            else
                ApplyResult(result);
        }

        public bool OnPressed(KeyBindingPressEvent<ScrollAction> e)
        {
            if (Judged)
                return false;

            validActionPressed = HitAction == e.Action;

            bool result = UpdateResult(true);
            // if (IsHit)
            //     HitAction = e.Action;

            return result;
        }

        public void OnReleased(KeyBindingReleaseEvent<ScrollAction> e)
        {
        }

        protected override void UpdateHitStateTransforms(ArmedState state)
        {
            switch (state)
            {
                case ArmedState.Idle:
                    validActionPressed = false;
                    break;

                case ArmedState.Hit:
                    Scale = new Vector2(3, 3);
                    this.ScaleTo(new Vector2(-1, 1), 250, Easing.InQuad)
                        .Then().ScaleTo(new Vector2(1, 1), 250)
                        .Then().ScaleTo(new Vector2(-1, 1), 250)
                        .Then().ScaleTo(new Vector2(1, 1), 250)
                        .Then().FadeOut(500).Expire();
                    break;

                case ArmedState.Miss:

                    const double duration = 1000;

                    this.ScaleTo(0.8f, duration, Easing.OutQuint);
                    this.MoveToOffset(new Vector2(0, 10), duration, Easing.In);
                    this.FadeColour(Color4.Red, duration / 2, Easing.OutQuint).Then().FadeOut(duration / 2, Easing.InQuint).Expire();
                    break;
            }
        }
    }
}
