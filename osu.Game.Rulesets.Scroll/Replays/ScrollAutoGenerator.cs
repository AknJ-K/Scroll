// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Replays;
using osu.Game.Rulesets.Scroll.Objects;
using osu.Game.Rulesets.Scroll.UI;

namespace osu.Game.Rulesets.Scroll.Replays
{
    public class ScrollAutoGenerator : AutoGenerator<ScrollReplayFrame>
    {
        public new Beatmap<ScrollHitObject> Beatmap => (Beatmap<ScrollHitObject>)base.Beatmap;

        public ScrollAutoGenerator(IBeatmap beatmap)
            : base(beatmap)
        {
        }

        protected override void GenerateFrames()
        {
            Frames.Add(new ScrollReplayFrame());

            foreach (ScrollHitObject hitObject in Beatmap.HitObjects)
            {
                addFrame(hitObject.StartTime, hitObject.Actions[0]);
            }
        }

        private void addFrame(double time, ScrollAction direction)
        {
            Frames.Add(new ScrollReplayFrame(direction) { Time = time });
            Frames.Add(new ScrollReplayFrame { Time = time + KEY_UP_DELAY }); //Release the keys as well
        }
    }
}
