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

        private ScrollCharacter character;

        private LaneContainer laneContainer = null;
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
                        // RelativePositionAxes = Axes.Y,
                        Child = new Container
                        {
                            RelativeSizeAxes = Axes.X,
                            AutoSizeAxes = Axes.Y,
                            Padding = new MarginPadding
                            {
                                Left = LANE_HEIGHT,
                                Right = LANE_HEIGHT,
                                Top = LANE_HEIGHT,
                                Bottom = LANE_HEIGHT
                            },
                            Children = new Drawable[]
                            {
                                HitObjectContainer,
                                hitExplosionContainer = new HitExplosionContainer
                                {
                                    RelativeSizeAxes = Axes.Both,
                                    Origin = Anchor.Centre,
                                },
                                character = new ScrollCharacter
                                {
                                    Origin = Anchor.Centre,
                                },
                            }
                        },
                    },
                }
            });

            AddInternal(explosionPool = new HitExplosionPool());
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

            // var timingPoint = BeatSyncSource.ControlPoints.TimingPointAt(BeatSyncSource.Clock.CurrentTime);
            // float barBeat = (float)(BeatSyncSource.Clock.CurrentTime / timingPoint.BeatLength) % timingPoint.TimeSignature.Numerator;
            // float barProgress = barBeat / timingPoint.TimeSignature.Numerator;
            laneContainer.Y = (float)(TimingUtils.GetCurrentBarAtTime(BeatSyncSource.ControlPoints, BeatSyncSource.Clock.CurrentTime) % 1 * -LANE_HEIGHT);
        }

        private void addExplosion(ScrollAction[] actions)
        {
            hitExplosionContainer.Add(explosionPool
                .Get(explosion => explosion.Apply(actions, character)));
        }

        internal void OnNewResult(DrawableHitObject judgedObject, JudgementResult result)
        {
            if (result.IsHit && judgedObject is DrawableHit scrollHitObject)
                addExplosion(scrollHitObject.HitActions);
        }

        public bool OnPressed(KeyBindingPressEvent<ScrollAction> e)
        {
            addExplosion(new ScrollAction[] { e.Action });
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
