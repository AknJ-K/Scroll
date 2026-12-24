using System;
using osu.Game.Beatmaps;
using osu.Game.Beatmaps.ControlPoints;
using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Types;
using osu.Game.Rulesets.Scoring;
using osu.Game.Rulesets.Scroll.Judgements;
using osu.Game.Rulesets.Scroll.Scoring;

namespace osu.Game.Rulesets.Scroll.Objects
{
    public abstract class ScrollHitObject : HitObject
    {
        public static readonly DifficultyRange PREEMPT_RANGE = new DifficultyRange(1800, 1200, 450);
        public static readonly ScrollAction[] ALL_ACTIONS = Enum.GetValues<ScrollAction>();

        public const float DEFAULT_SIZE = 40;

        public override Judgement CreateJudgement() => new ScrollJudgement();

        protected override HitWindows CreateHitWindows() => new ScrollHitWindows();
    }
}
