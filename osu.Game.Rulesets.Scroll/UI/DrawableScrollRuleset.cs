// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Input;
using osu.Game.Beatmaps;
using osu.Game.Configuration;
using osu.Game.Input.Handlers;
using osu.Game.Replays;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Scroll.Objects;
using osu.Game.Rulesets.Scroll.Objects.Drawables;
using osu.Game.Rulesets.Scroll.Replays;
using osu.Game.Rulesets.UI;
using osu.Game.Rulesets.UI.Scrolling;

namespace osu.Game.Rulesets.Scroll.UI
{
    [Cached]
    public partial class DrawableScrollRuleset : DrawableScrollingRuleset<ScrollHitObject>
    {
        private readonly DifficultyRange approach_rate = new DifficultyRange(10_000, 2000, 1000);

        public DrawableScrollRuleset(ScrollRuleset ruleset, IBeatmap beatmap, IReadOnlyList<Mod> mods = null)
            : base(ruleset, beatmap, mods)
        {
            Direction.Value = ScrollingDirection.Left;
            // TimeRange.Value = 6000;
            TimeRange.Value = IBeatmapDifficultyInfo.DifficultyRange(beatmap.Difficulty.ApproachRate, approach_rate);
            VisualisationMethod = ScrollVisualisationMethod.Constant;
        }

        protected override Playfield CreatePlayfield() => new ScrollPlayfield();

        protected override ReplayInputHandler CreateReplayInputHandler(Replay replay) => new ScrollFramedReplayInputHandler(replay);

        public override DrawableHitObject<ScrollHitObject> CreateDrawableRepresentation(ScrollHitObject h) => new DrawableScrollHitObject(h);

        protected override PassThroughInputManager CreateInputManager() => new ScrollInputManager(Ruleset?.RulesetInfo);
    }
}
