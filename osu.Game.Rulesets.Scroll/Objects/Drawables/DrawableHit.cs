using System;
using System.Collections.Generic;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Scroll.UI;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Scroll.Objects.Drawables
{
    public partial class DrawableHit : DrawableScrollHitObject
    {
        public ScrollAction[] HitActions { get; internal set; }

        public ScrollAction? PressedAction = null;

        public Sprite SymbolSprite;

        private Container<DrawableSampleTick> ticks;

        public DrawableHit(Hit hitObject)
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
            AddInternal(ticks = new Container<DrawableSampleTick>
            {
                RelativeSizeAxes = Axes.Both,
            });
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

        protected override void AddNestedHitObject(DrawableHitObject hitObject)
        {
            base.AddNestedHitObject(hitObject);

            switch (hitObject)
            {
                case DrawableSampleTick tick:
                    ticks.Add(tick);
                    break;
            }
        }

        protected override void ClearNestedHitObjects()
        {
            base.ClearNestedHitObjects();
            ticks.Clear(false);
        }

        protected override DrawableHitObject CreateNestedHitObject(HitObject hitObject)
        {
            switch (hitObject)
            {
                case SampleTick tick:
                    return new DrawableSampleTick(tick);
            }

            return base.CreateNestedHitObject(hitObject);
        }

        protected override void CheckForResult(bool userTriggered, double timeOffset)
        {
            if (!userTriggered)
            {
                if (!HitObject.HitWindows.CanBeHit(timeOffset))
                {
                    ApplyMinResult();
                    propagateMissToTicks();
                }
                return;
            }

            var result = HitObject.HitWindows.ResultFor(timeOffset);
            if (result == Rulesets.Scoring.HitResult.None)
                return;

            if (PressedAction is null || !HitActions.Contains(PressedAction.Value))
            {
                ApplyMinResult();
                propagateMissToTicks();
            }
            else
            {
                ApplyResult(result);
                propagateOffsetToTicks(-timeOffset);
            }
        }

        public override bool OnPressed(KeyBindingPressEvent<ScrollAction> e)
        {
            if (Judged)
                return false;

            PressedAction = e.Action;

            bool result = UpdateResult(true);

            if (!result)
                PressedAction = null;

            return result;
        }

        protected override void UpdateHitStateTransforms(ArmedState state)
        {
            switch (state)
            {
                case ArmedState.Idle:
                    PressedAction = null;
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

        private void propagateOffsetToTicks(double offset)
        {
            foreach (var tick in ticks)
            {
                tick.Offset = offset;
            }
        }

        private void propagateMissToTicks()
        {
            foreach (var tick in ticks)
            {
                tick.TriggerResult(false);
            }
        }
    }
}
