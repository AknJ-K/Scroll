// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Scroll.UI;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Scroll.Objects.Drawables
{
    public partial class DrawableScrollHitObject : DrawableHitObject<ScrollHitObject>, IKeyBindingHandler<ScrollAction>
    {
        public ScrollAction[] HitActions { get; internal set; }

        private bool validActionPressed;

        public Sprite SymbolSprite;

        public DrawableScrollHitObject(ScrollHitObject hitObject)
            : base(hitObject)
        {
            Size = new Vector2(40);

            Origin = Anchor.Centre;
            Y = 0;

            HitActions = hitObject.Actions;
        }

        [BackgroundDependencyLoader]
        private void load(ScrollPlayfield playfield, TextureStore textures)
        {
            Texture texture;
            if (HitActions.Length == 1)
                texture = textures.Get($"Symbols/Symbol{(int)HitActions[0]}");
            else
                texture = textures.Get("Symbols/Symbol");
            AddInternal(SymbolSprite = new Sprite
            {
                RelativeSizeAxes = Axes.Both,
                Texture = texture,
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

            validActionPressed = HitActions.Contains(e.Action);

            bool result = UpdateResult(true);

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
                    SymbolSprite.Colour = Color4.LightGray;
                    SymbolSprite.Alpha = 1.0f;
                    break;

                case ArmedState.Hit:
                case ArmedState.Miss:
                    SymbolSprite.Colour = Color4.White;
                    SymbolSprite.Alpha = 0.5f;
                    break;
            }
        }
    }
}
