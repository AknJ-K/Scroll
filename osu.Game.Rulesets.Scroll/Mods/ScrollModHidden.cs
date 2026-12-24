
using osu.Framework.Graphics;
using osu.Framework.Localisation;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Scroll.Objects;
using osu.Game.Rulesets.Scroll.Objects.Drawables;
using osu.Game.Rulesets.Scroll.UI;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.Scroll.Mods
{
    public class ScrollModHidden : ModHidden, IApplicableToDrawableRuleset<ScrollHitObject>
    {
        public override LocalisableString Description => @"Play with fading symbols.";

        private DrawableScrollRuleset drawableRuleset = null;

        public void ApplyToDrawableRuleset(DrawableRuleset<ScrollHitObject> drawableRuleset)
        {
            this.drawableRuleset = (DrawableScrollRuleset)drawableRuleset;
        }

        protected override void ApplyIncreasedVisibilityState(DrawableHitObject hitObject, ArmedState state)
        {
        }

        protected override void ApplyNormalVisibilityState(DrawableHitObject hitObject, ArmedState state)
        {
            switch (hitObject)
            {
                case DrawableFreestyleTick:
                case DrawableHit:
                    double beatLength = drawableRuleset.Beatmap.ControlPointInfo.TimingPointAt(hitObject.HitObject.StartTime).BeatLength;
                    double duration = beatLength * 2;
                    double offset = duration * 2;

                    using (hitObject.BeginAbsoluteSequence(hitObject.HitObject.StartTime - offset))
                        hitObject.FadeOut(duration);
                    break;
            }
        }
    }
}
