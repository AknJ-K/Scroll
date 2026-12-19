using osu.Framework.Localisation;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Scroll.Objects;
using osu.Game.Rulesets.Scroll.Objects.Drawables;

namespace osu.Game.Rulesets.Scroll.Mods
{
    public class ScrollModRelax : ModRelax, IApplicableToHitObject
    {
        public override LocalisableString Description => @"No need to memorize the symbols!";

        // TODO: apply to DRAWABLE hit object so that this isnt a conversion mod in spirit yk yk
        public void ApplyToHitObject(HitObject ho)
        {
            if (ho is ScrollHitObject scrollHitObject)
                scrollHitObject.Actions = ScrollHitObject.ALL_ACTIONS;
        }
    }
}
