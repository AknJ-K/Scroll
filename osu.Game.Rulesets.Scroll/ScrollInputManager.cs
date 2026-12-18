// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.ComponentModel;
using osu.Framework.Input.Bindings;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.Scroll
{
    public partial class ScrollInputManager : RulesetInputManager<ScrollAction>
    {
        public ScrollInputManager(RulesetInfo ruleset)
            : base(ruleset, 0, SimultaneousBindingMode.Unique)
        {
        }
    }

    public enum ScrollAction
    {
        [Description("Left symbol")]
        Left,

        [Description("Square symbol")]
        Square,

        [Description("Cross symbol")]
        Cross,

        [Description("Triangle symbol")]
        Triangle,

        [Description("Circle symbol")]
        Circle,

        [Description("Right symbol")]
        Right,
    }
}
