// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Audio.Track;
using osu.Framework.Bindables;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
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

        public Container<ScrollCharacter> Characters;

        private GameplaySampleTriggerSource sampleTriggerSource;

        private Container scrollingContainer = null;
        private BarLinePlayfield barLinePlayfield = null;
        private HitExplosionContainer hitExplosionContainer = null;
        private HitExplosionPool explosionPool = null;

        [Resolved]
        protected IBeatSyncProvider BeatSyncSource { get; private set; } = null!;

        [BackgroundDependencyLoader]
        private void load(TextureStore textures)
        {
            AddRangeInternal(new Drawable[]
            {
                new Container
                {
                    RelativeSizeAxes = Axes.Both,
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,

                    Masking = true,
                    CornerRadius = 50,
                    CornerExponent = 4,

                    Children = new Drawable[]
                    {
                        new PlayfieldBackground
                        {
                            RelativeSizeAxes = Axes.Both,
                        },
                        scrollingContainer = new Container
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
                                    Characters = new Container<ScrollCharacter>
                                    {
                                        RelativeSizeAxes = Axes.Both,
                                        Children = new ScrollCharacter[]
                                        {
                                            new ScrollCharacter
                                            {
                                                Origin = Anchor.Centre,
                                                Y = -LANE_HEIGHT,
                                                Index = ScrollCharacter.PositionIndex.Previous
                                            },
                                            new ScrollCharacter
                                            {
                                                Origin = Anchor.Centre,
                                                Y = 0,
                                                Index = ScrollCharacter.PositionIndex.Current
                                            },
                                            new ScrollCharacter
                                            {
                                                Origin = Anchor.Centre,
                                                Y = LANE_HEIGHT,
                                                Index = ScrollCharacter.PositionIndex.Next
                                            }
                                        }
                                    }
                                }
                            },
                        },
                    }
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
            scrollingContainer.Y = (float)(MathUtils.Modulo(measure, 1) * -LANE_HEIGHT);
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
                .Get(explosion => explosion.Apply(actions, Time.Current, incorrect)));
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

        private partial class PlayfieldBackground : BeatSyncedContainer
        {
            private static readonly Color4 background_color = Color4.White.Opacity(0.5f);

            private OsuColour colours;

            [BackgroundDependencyLoader]
            private void load(TextureStore textures, OsuColour colours)
            {
                this.colours = colours;

                Child = new Sprite
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = background_color,
                    Texture = textures.Get("vignette", WrapMode.ClampToEdge, WrapMode.ClampToEdge),
                };
            }

            protected override void OnNewBeat(int beatIndex, TimingControlPoint timingPoint, EffectControlPoint effectPoint, ChannelAmplitudes amplitudes)
            {
                if (effectPoint.KiaiMode)
                    Child.FlashColour(colours.PinkLighter, 800, Easing.In);
                else
                    Child.FadeColour(background_color, 800, Easing.Out);
            }
        }
    }
}
