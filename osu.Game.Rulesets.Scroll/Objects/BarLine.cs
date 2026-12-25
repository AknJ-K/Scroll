using System;
using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Objects;

namespace osu.Game.Rulesets.Scroll.Objects
{
    public class BarLine : ScrollHitObject, IBarLine
    {
        public bool Major { set; get; } = false;

        public override Judgement CreateJudgement() => new IgnoreJudgement();

        public static explicit operator BarLine(FreestyleTick v) => throw new NotImplementedException();
    }
}
