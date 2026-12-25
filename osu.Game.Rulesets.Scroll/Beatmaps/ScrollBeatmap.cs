
using System;
using System.Collections.Generic;
using System.Linq;
using osu.Game.Beatmaps;
using osu.Game.Localisation;
using osu.Game.Rulesets.Scroll.Objects;

namespace osu.Game.Rulesets.Scroll.Beatmaps
{
    public class ScrollBeatmap : Beatmap<ScrollHitObject>
    {
        public override IEnumerable<BeatmapStatistic> GetStatistics()
        {
            int hits = HitObjects.Count(s => s is Hit);
            int freestyles = HitObjects.Count(s => s is Freestyle);
            int sum = Math.Max(1, hits + freestyles);

            return new[]
            {
                new BeatmapStatistic
                {
                    Name = BeatmapStatisticStrings.Hits,
                    CreateIcon = () => new BeatmapStatisticIcon(BeatmapStatisticsIconType.Circles),
                    Content = hits.ToString(),
                    BarDisplayLength = hits / (float)sum,
                },
                new BeatmapStatistic
                {
                    Name = "Freestyles",
                    CreateIcon = () => new BeatmapStatisticIcon(BeatmapStatisticsIconType.Spinners),
                    Content = freestyles.ToString(),
                    BarDisplayLength = freestyles / (float)sum,
                }
            };
        }
    }
}
