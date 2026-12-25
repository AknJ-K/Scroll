// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Audio.Track;
using osu.Framework.Bindables;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Game.Beatmaps;
using osu.Game.Beatmaps.ControlPoints;
using osu.Game.Graphics;
using osu.Game.Graphics.Containers;
using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Scoring;
using osu.Game.Rulesets.Scroll.Objects;
using osu.Game.Rulesets.Scroll.Objects.Drawables;
using osu.Game.Rulesets.Scroll.Scoring;
using osu.Game.Rulesets.Scroll.Utils;
using osu.Game.Rulesets.UI;
using osu.Game.Rulesets.UI.Scrolling;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Scroll.UI
{
    [Cached]
    public partial class ScrollPlayfield : Playfield, IKeyBindingHandler<ScrollAction>
    {
        public const float LANE_HEIGHT = 50;
        public const int LANE_COUNT = 6;

        public const double CLOCK_POSITION_OFFSET = 1;

        public ScrollCharacter Character;

        private GameplaySampleTriggerSource sampleTriggerSource;

        private LaneContainer laneContainer = null;
        private BarLinePlayfield barLinePlayfield = null;
        private HitExplosionContainer hitExplosionContainer = null;
        private HitExplosionPool explosionPool = null;

        [Resolved]
        protected IBeatSyncProvider BeatSyncSource { get; private set; } = null!;

        [BackgroundDependencyLoader]
        private void load()
        {
            AddRangeInternal(new Drawable[]
            {
                new Container
                {
                    RelativeSizeAxes = Axes.Both,
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,

                    Masking = true,
                    CornerRadius = 20,

                    Child = laneContainer = new LaneContainer
                    {
                        RelativeSizeAxes = Axes.Both,
                        Child = new Container
                        {
                            RelativeSizeAxes = Axes.X,
                            AutoSizeAxes = Axes.Y,
                            Anchor = Anchor.Centre,
                            Origin = Anchor.Centre,
                            Padding = new MarginPadding
                            {
                                Left = LANE_HEIGHT,
                                Right = LANE_HEIGHT,
                                Top = LANE_HEIGHT,
                                Bottom = LANE_HEIGHT
                            },
                            Children = new Drawable[]
                            {
                                barLinePlayfield = new BarLinePlayfield
                                {
                                    RelativeSizeAxes = Axes.Both,
                                },
                                HitObjectContainer,
                                hitExplosionContainer = new HitExplosionContainer
                                {
                                    RelativeSizeAxes = Axes.Both,
                                    Origin = Anchor.Centre,
                                },
                                sampleTriggerSource = new GameplaySampleTriggerSource(HitObjectContainer),
                                Character = new ScrollCharacter
                                {
                                    Origin = Anchor.Centre,
                                },
                            }
                        },
                    },
                }
            });

            AddInternal(explosionPool = new HitExplosionPool());

            RegisterPool<BarLine, DrawableBarLine>(32);
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();
            NewResult += OnNewResult;
        }

        protected override HitObjectContainer CreateHitObjectContainer()
        {
            return new ScrollHitObjectContainer();
        }

        protected override void Update()
        {
            base.Update();

            double measure = TimingUtils.GetCurrentBarAtTime(BeatSyncSource.ControlPoints, BeatSyncSource.Clock.CurrentTime + CLOCK_POSITION_OFFSET);
            laneContainer.Y = (float)(MathUtils.Modulo(measure, 1) * -LANE_HEIGHT);
        }

        public override void Add(HitObject hitObject)
        {
            switch (hitObject)
            {
                case BarLine barLine:
                    barLinePlayfield.Add(barLine);
                    break;

                default:
                    base.Add(hitObject);
                    break;
            }
        }

        public override bool Remove(HitObject hitObject)
        {
            switch (hitObject)
            {
                case BarLine barLine:
                    return barLinePlayfield.Remove(barLine);

                default:
                    return base.Remove(hitObject);
            }
        }

        public override void Add(DrawableHitObject h)
        {
            switch (h)
            {
                case DrawableBarLine barLine:
                    barLinePlayfield.Add(barLine);
                    break;

                default:
                    base.Add(h);
                    break;
            }
        }

        public override bool Remove(DrawableHitObject h)
        {
            switch (h)
            {
                case DrawableBarLine barLine:
                    return barLinePlayfield.Remove(barLine);

                default:
                    return base.Remove(h);
            }
        }

        private void addExplosion(ScrollAction[] actions, bool incorrect = false)
        {
            hitExplosionContainer.Add(explosionPool
                .Get(explosion => explosion.Apply(actions, Character, incorrect)));
        }

        internal void OnNewResult(DrawableHitObject judgedObject, JudgementResult result)
        {
            switch (judgedObject)
            {
                case DrawableHit hit:
                    if (result.IsHit)
                        addExplosion(hit.HitActions);
                    else if (hit.PressedAction.HasValue && !hit.HitActions.Contains(hit.PressedAction.Value))
                        addExplosion(new ScrollAction[] { hit.PressedAction.Value }, true);
                    break;
                case DrawableFreestyleTick tick:
                    if (tick.PressedAction.HasValue)
                        addExplosion(new ScrollAction[] { tick.PressedAction.Value });
                    break;
            }
        }

        public bool OnPressed(KeyBindingPressEvent<ScrollAction> e)
        {
            addExplosion(new ScrollAction[] { e.Action }, true);
            sampleTriggerSource.Play();
            return false;
        }

        public void OnReleased(KeyBindingReleaseEvent<ScrollAction> e)
        {
        }

        private partial class LaneContainer : BeatSyncedContainer
        {
            private OsuColour colours;
            private FillFlowContainer fill;

            private readonly Container content = new Container
            {
                RelativeSizeAxes = Axes.Both,
            };

            protected override Container<Drawable> Content => content;

            [BackgroundDependencyLoader]
            private void load(OsuColour colours)
            {
                this.colours = colours;

                InternalChildren = new Drawable[]
                {
                    fill = new FillFlowContainer
                    {
                        RelativeSizeAxes = Axes.X,
                        AutoSizeAxes = Axes.Y,
                        Direction = FillDirection.Vertical,
                    },
                    content,
                };

                for (int i = 0; i < LANE_COUNT; i++)
                    fill.Add(new Lane
                    {
                        RelativeSizeAxes = Axes.X,
                        Height = LANE_HEIGHT,
                    });
            }

            private partial class Lane : CompositeDrawable
            {
                public Lane()
                {
                    InternalChildren = new Drawable[]
                    {
                        new Box
                        {
                            Colour = Color4.White.Opacity(0.5f),
                            RelativeSizeAxes = Axes.Both,
                            Anchor = Anchor.Centre,
                            Origin = Anchor.Centre,
                        },
                    };
                }
            }

            protected override void OnNewBeat(int beatIndex, TimingControlPoint timingPoint, EffectControlPoint effectPoint, ChannelAmplitudes amplitudes)
            {
                if (effectPoint.KiaiMode)
                    fill.FlashColour(colours.PinkLight, 800, Easing.In);
            }
        }
    }
}
