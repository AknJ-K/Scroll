
using System.Linq;
using JetBrains.Annotations;
using OpenTabletDriver.Native.Windows;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Input.Events;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Scroll.UI;
using osuTK;

namespace osu.Game.Rulesets.Scroll.Objects.Drawables
{
    public partial class DrawableFreestyle : DrawableScrollHitObject<Freestyle>
    {
        public override bool DisplayResult => false;

        public ScrollAction? PressedAction = null;

        private readonly Container<DrawableFreestyleTick> ticks;

        public DrawableFreestyle()
            : this(null)
        {
        }

        public DrawableFreestyle([CanBeNull] Freestyle hitObject)
            : base(hitObject)
        {
            Size = new Vector2(40);

            Origin = Anchor.Centre;
            Y = 0;

            AddInternal(ticks = new Container<DrawableFreestyleTick> { RelativeSizeAxes = Axes.Both });
        }

        protected override void Update()
        {
            base.Update();

            X = 0;
        }

        protected override void AddNestedHitObject(DrawableHitObject hitObject)
        {
            base.AddNestedHitObject(hitObject);

            switch (hitObject)
            {
                case DrawableFreestyleTick tick:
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
                case FreestyleTick tick:
                    return new DrawableFreestyleTick(tick);
            }

            return base.CreateNestedHitObject(hitObject);
        }

        protected override void CheckForResult(bool userTriggered, double timeOffset)
        {
            if (userTriggered)
            {
                DrawableFreestyleTick nextTick = null;

                foreach (var t in ticks)
                {
                    if (!t.Result.HasResult)
                    {
                        nextTick = t;
                        break;
                    }
                }

                nextTick?.TriggerResult(true, PressedAction);

                int numHits = ticks.Count(r => r.IsHit);

                if (numHits == HitObject.RequiredHits)
                    ApplyMaxResult();
            }
            else
            {
                if (timeOffset < 0)
                    return;

                int numHits = 0;

                foreach (var tick in ticks)
                {
                    if (tick.IsHit)
                    {
                        numHits++;
                        continue;
                    }

                    if (!tick.Result.HasResult)
                        tick.TriggerResult(false);
                }

                if (numHits == HitObject.RequiredHits)
                    ApplyMaxResult();
                else
                    ApplyMinResult();
            }
        }

        public override bool OnPressed(KeyBindingPressEvent<ScrollAction> e)
        {
            if (Time.Current < HitObject.StartTime)
                return false;

            if (AllJudged)
                return false;

            PressedAction = e.Action;

            UpdateResult(true);

            return true;
        }
    }
}
