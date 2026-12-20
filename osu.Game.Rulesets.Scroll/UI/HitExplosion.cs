using System;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Colour;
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

        private readonly HitResult result;

        private Sprite symbol;
        private Sprite glow;

        public DrawableScrollHitObject JudgedObject;

        public HitExplosion()
            : this(HitResult.Great)
        {
        }

        public HitExplosion(HitResult result)
        {
            this.result = result;

            Anchor = Anchor.Centre;
            Origin = Anchor.Centre;

            Size = new Vector2(ScrollHitObject.DEFAULT_SIZE);
        }

        [BackgroundDependencyLoader]
        private void load(TextureStore textures)
        {
            AddInternal(symbol = new Sprite
            {
                RelativeSizeAxes = Axes.Both,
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

        public void Apply(DrawableScrollHitObject drawableHitObject, ScrollCharacter character)
        {
            JudgedObject = drawableHitObject;
            Position = character.Position;

            symbol.Texture = drawableHitObject.SymbolSprite.Texture;
            if (JudgedObject.HitActions == ScrollHitObject.ALL_ACTIONS)
                glow.Colour = Color4.Gold;
            else
                glow.Colour = glow_colours[(int)JudgedObject.HitActions[0]];
        }

        protected override void PrepareForUse()
        {
            base.PrepareForUse();
            runAnimation();
        }

        private void runAnimation()
        {
            if (JudgedObject?.Result == null)
                return;

            double resultTime = JudgedObject.Result.TimeAbsolute;

            LifetimeStart = resultTime;

            ApplyTransformsAt(double.MinValue, true);
            ClearTransforms(true);

            glow.Alpha = 2;
            glow.FadeTo(0, 250, Easing.InQuad);

            Scale = new Vector2(3, 3);
            this.ScaleTo(new Vector2(1, 1), 200)
                .Then().ScaleTo(new Vector2(-1, 1), 300)
                .Then().ScaleTo(new Vector2(1, 1), 300)
                .Then(1250).FadeOut(250).Expire();

            symbol.Colour = new Color4(2f, 2f, 2f, 2f);
            symbol.FadeColour(Color4.LightGray, 1000);
        }
    }
}
