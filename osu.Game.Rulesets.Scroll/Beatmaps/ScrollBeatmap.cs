
using System.Collections.Generic;
using osu.Game.Beatmaps;
using osu.Game.Localisation;
using osu.Game.Rulesets.Scroll.Objects;

namespace osu.Game.Rulesets.Scroll.Beatmaps
{
    public class ScrollBeatmap : Beatmap<ScrollHitObject>
    {
        public override IEnumerable<BeatmapStatistic> GetStatistics()
        {
            int notes = HitObjects.Count;

            return new[]
            {
                new BeatmapStatistic
                {
                    Name = BeatmapStatisticStrings.Notes,
                    CreateIcon = () => new BeatmapStatisticIcon(BeatmapStatisticsIconType.Circles),
                    Content = notes.ToString(),
                    BarDisplayLength = 1
                }
            };
        }
    }
}
