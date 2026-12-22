
using System.Collections.Generic;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Scroll.Objects;
using osu.Game.Rulesets.Scroll.Replays;

namespace osu.Game.Rulesets.Scroll.Mods
{
    public class ScrollModCinema : ModCinema<ScrollHitObject>
    {
        public override ModReplayData CreateReplayData(IBeatmap beatmap, IReadOnlyList<Mod> mods)
            => new ModReplayData(new ScrollAutoGenerator(beatmap).Generate(), new ModCreatedUser { Username = "osu!symbol" });
    }
}
