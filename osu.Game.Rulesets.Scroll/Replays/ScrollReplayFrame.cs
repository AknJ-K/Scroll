// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using System.Linq;
using osu.Game.Rulesets.Replays;

namespace osu.Game.Rulesets.Scroll.Replays
{
    public class ScrollReplayFrame : ReplayFrame
    {
        public List<ScrollAction> Actions = new List<ScrollAction>();

        public ScrollReplayFrame(ScrollAction? button = null)
        {
            if (button.HasValue)
                Actions.Add(button.Value);
        }

        public override bool IsEquivalentTo(ReplayFrame other)
            => other is ScrollReplayFrame scrollFrame && Time == scrollFrame.Time && Actions.SequenceEqual(scrollFrame.Actions);
    }
}
