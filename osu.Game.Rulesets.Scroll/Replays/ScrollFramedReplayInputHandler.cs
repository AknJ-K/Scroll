// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using System.Linq;
using osu.Framework.Input.StateChanges;
using osu.Game.Replays;
using osu.Game.Rulesets.Replays;

namespace osu.Game.Rulesets.Scroll.Replays
{
    public class ScrollFramedReplayInputHandler : FramedReplayInputHandler<ScrollReplayFrame>
    {
        public ScrollFramedReplayInputHandler(Replay replay)
            : base(replay)
        {
        }

        protected override bool IsImportant(ScrollReplayFrame frame) => frame.Actions.Any();

        protected override void CollectReplayInputs(List<IInput> inputs)
        {
            inputs.Add(new ReplayState<ScrollAction>
            {
                PressedActions = CurrentFrame?.Actions ?? new List<ScrollAction>(),
            });
        }
    }
}
