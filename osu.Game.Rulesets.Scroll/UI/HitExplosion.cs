using System;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Pooling;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Scoring;
using osu.Game.Rulesets.Scroll.Objects;
using osu.Game.Rulesets.Scroll.Objects.Drawables;
using osu.Game.Skinning;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Scroll.UI
{
    internal partial class HitExplosion : PoolableDrawable
    {
        private readonly ColourInfo[] glow_colours =
        [
            ColourInfo.SingleColour(Colour4.LightYellow),
            ColourInfo.SingleColour(Colour4.HotPink),
            ColourInfo.SingleColour(Colour4.MediumPurple),
            ColourInfo.SingleColour(Colour4.SeaGreen),
            ColourInfo.SingleColour(Colour4.IndianRed),
            ColourInfo.SingleColour(Colour4.SkyBlue),
        ];

        public override bool RemoveWhenNotAlive => true;
        public override bool RemoveCompletedTransforms => false;

        public double HitTime;
        public bool Incorrect;

        private Sprite symbol;
        private Sprite glow;

        private Texture[] textures;
        private Texture specialTexture;

        public HitExplosion()
        {
            Anchor = Anchor.Centre;
            Origin = Anchor.Centre;

            Size = new Vector2(ScrollHitObject.DEFAULT_SIZE);
        }

        [BackgroundDependencyLoader]
        private void load(TextureStore textures)
        {
            this.textures = Enum.GetValues<ScrollAction>().Select(
                action => textures.Get($"Symbols/Symbol{(int)action}")).ToArray();

            AddInternal(symbol = new Sprite
            {
                RelativeSizeAxes = Axes.Both,
                Texture = specialTexture = textures.Get("Symbols/Symbol")
            });
            AddInternal(glow = new Sprite
            {
                RelativeSizeAxes = Axes.Both,
                Texture = textures.Get("lighting"),
                Alpha = 2.5f,
                Blending = BlendingParameters.Additive,

                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Scale = new Vector2(1.5f),
            });
        }

        public void Apply(ScrollAction[] actions, ScrollCharacter character, bool incorrect)
        {
            HitTime = character.Clock.CurrentTime;
            Incorrect = incorrect;

            if (actions == ScrollHitObject.ALL_ACTIONS)
            {
                glow.Colour = Color4.Gold;
                symbol.Texture = specialTexture;
            }
            else
            {
                glow.Colour = glow_colours[(int)actions[0]];
                symbol.Texture = textures[(int)actions[0]];
            }
        }

        protected override void PrepareForUse()
        {
            base.PrepareForUse();
            runAnimation();
        }

        private void runAnimation()
        {
            LifetimeStart = Clock.CurrentTime;

            ApplyTransformsAt(double.MinValue, true);
            ClearTransforms(true);

            glow.Alpha = 2;
            glow.FadeTo(0, 250, Easing.InQuad);

            Scale = new Vector2(3, 3);
            this.ScaleTo(new Vector2(1, 1), 200)
                .Then().ScaleTo(new Vector2(-1, 1), 300)
                .Then().ScaleTo(new Vector2(1, 1), 300)
                .Then(Incorrect ? 0 : 2200).FadeOut(500).Expire();

            symbol.Colour = new Color4(2f, 2f, 2f, 2f);
            symbol.FadeColour(Color4.LightGray, 1000);
        }
    }
}
