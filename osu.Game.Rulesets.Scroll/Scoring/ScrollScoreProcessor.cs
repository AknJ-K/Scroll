using System;
using System.Collections.Generic;
using osu.Game.Rulesets.Difficulty.Utils;
using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Scoring;
using osu.Game.Rulesets.Scroll.Objects;
using osu.Game.Scoring;

namespace osu.Game.Rulesets.Scroll.Scoring
{
    public partial class ScrollScoreProcessor : ScoreProcessor
    {
        private const double combo_base = 4;

        public ScrollScoreProcessor()
            : base(new ScrollRuleset())
        {
        }
    }
}
