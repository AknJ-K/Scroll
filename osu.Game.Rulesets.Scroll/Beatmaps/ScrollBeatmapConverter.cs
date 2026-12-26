// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using osu.Game.Audio;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Types;
using osu.Game.Rulesets.Scroll.Objects;
using osu.Game.Rulesets.Scroll.UI;

namespace osu.Game.Rulesets.Scroll.Beatmaps
{
    public class ScrollBeatmapConverter : BeatmapConverter<ScrollHitObject>
    {
        private readonly float minPosition;
        private readonly float maxPosition;

        public ScrollBeatmapConverter(IBeatmap beatmap, Ruleset ruleset)
            : base(beatmap, ruleset)
        {
            if (beatmap.HitObjects.Any())
            {
                minPosition = beatmap.HitObjects.Min(getUsablePosition);
                maxPosition = beatmap.HitObjects.Max(getUsablePosition);
            }
        }

        public override bool CanConvert() => Beatmap.HitObjects.All(h => h is IHasXPosition && h is IHasYPosition);

        protected override Beatmap<ScrollHitObject> CreateBeatmap()
        {
            return new ScrollBeatmap();
        }

        protected override IEnumerable<ScrollHitObject> ConvertHitObject(HitObject original, IBeatmap beatmap, CancellationToken cancellationToken)
        {
            switch (original)
            {
                case IHasPathWithRepeats path:
                    int spanCount = path.SpanCount();
                    var additionalSamples = new Dictionary<double, IList<HitSampleInfo>>();
                    for (int i = 1; i <= spanCount; i++)
                        additionalSamples.Add(path.Duration * ((float)i / spanCount), path.NodeSamples[i]);

                    yield return new Hit
                    {
                        Samples = path.NodeSamples[0],
                        StartTime = original.StartTime,
                        Actions = new ScrollAction[] { getAction(original) },
                        AdditionalSamples = additionalSamples,
                    };
                    break;

                case IHasDuration endTimeData:
                    double hitMultiplier = RequiredFreestyleHitsPerSecond(beatmap.Difficulty.OverallDifficulty);

                    yield return new Freestyle
                    {
                        StartTime = original.StartTime,
                        Samples = original.Samples,
                        Duration = endTimeData.Duration,
                        RequiredHits = (int)Math.Max(1, endTimeData.Duration / 1000 * hitMultiplier)
                    };
                    break;

                default:
                    yield return new Hit
                    {
                        Samples = original.Samples,
                        StartTime = original.StartTime,
                        Actions = new ScrollAction[] { getAction(original) },
                    };
                    break;
            }
        }

        public static double RequiredFreestyleHitsPerSecond(double overallDifficulty)
            => IBeatmapDifficultyInfo.DifficultyRange(overallDifficulty, 6, 10, 15);

        private ScrollAction getAction(HitObject hitObject)
        {
            float position = (getUsablePosition(hitObject) - minPosition) / (maxPosition - minPosition);
            if (position < 0.075f)
                return ScrollAction.Left;
            else if (position > 0.925f)
                return ScrollAction.Right;
            else
                return (ScrollAction)(int)Math.Clamp(
                    (getUsablePosition(hitObject) - minPosition) / (maxPosition - minPosition) * 4 + 1, 1, 4);
        }

        private float getUsablePosition(HitObject h) => (h as IHasYPosition)?.Y ?? ((IHasXPosition)h).X;
    }
}
