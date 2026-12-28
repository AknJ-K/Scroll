
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using osu.Game.Graphics;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Scroll.Objects;
using osu.Game.Rulesets.Scroll.UI;
using osu.Game.Rulesets.UI;
using osuTK;

namespace osu.Game.Rulesets.Scroll.Mods
{
    public class ScrollModAuthentic : Mod, IApplicableToDrawableRuleset<ScrollHitObject>
    {
        public override string Name => "Authentic";

        public override string Acronym => "AU";

        public override LocalisableString Description => "The authentic experience.";

        public override IconUsage? Icon => OsuIcon.ModClassic;

        public override ModType Type => ModType.Fun;

        public void ApplyToDrawableRuleset(DrawableRuleset<ScrollHitObject> drawableRuleset)
        {
            if (drawableRuleset.Playfield is ScrollPlayfield playfield)
            {
                foreach (var character in playfield.Characters)
                {
                    character.OffsetX += 0.1;
                }
            }
        }
    }
}
