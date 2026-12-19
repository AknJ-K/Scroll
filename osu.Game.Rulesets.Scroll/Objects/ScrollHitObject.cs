// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Scoring;
using osu.Game.Rulesets.Scroll.Judgements;
using osu.Game.Rulesets.Scroll.Scoring;

namespace osu.Game.Rulesets.Scroll.Objects
{
    public class ScrollHitObject : HitObject
    {
        public static readonly ScrollAction[] ALL_ACTIONS = Enum.GetValues<ScrollAction>();
        public const float DEFAULT_SIZE = 40;

        public ScrollAction[] Actions;

        public override Judgement CreateJudgement() => new ScrollJudgement();

        protected override HitWindows CreateHitWindows() => new ScrollHitWindows();
    }
}
