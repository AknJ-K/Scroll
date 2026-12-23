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
                switch (hitObject)
                {
                    case Hit hit:
                        addFrame(hitObject.StartTime, hit.Actions[0]);
                        break;
                    case Freestyle freestyle:
                        int d = 0;
                        int count = 0;
                        int req = freestyle.RequiredHits;
                        double hitRate = Math.Min(100, freestyle.Duration / req);

                        for (double j = hitObject.StartTime; j < freestyle.EndTime; j += hitRate)
                        {
                            addFrame(j, (ScrollAction)d);
                            d = (d + 1) % 6;
                            if (++count == req)
                                break;
                        }

                        break;
                }
            }
        }

        private void addFrame(double time, ScrollAction direction)
        {
            Frames.Add(new ScrollReplayFrame(direction) { Time = time });
            Frames.Add(new ScrollReplayFrame { Time = time + KEY_UP_DELAY }); //Release the keys as well
        }
    }
}
