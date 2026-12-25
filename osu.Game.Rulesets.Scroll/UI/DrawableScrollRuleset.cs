// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using JetBrains.Annotations;
using osu.Framework.Allocation;
using osu.Framework.Input;
using osu.Game.Beatmaps;
using osu.Game.Configuration;
using osu.Game.Input.Handlers;
using osu.Game.Replays;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Scroll.Objects;
using osu.Game.Rulesets.Scroll.Objects.Drawables;
using osu.Game.Rulesets.Scroll.Replays;
using osu.Game.Rulesets.UI;
using osu.Game.Rulesets.UI.Scrolling;
using osu.Game.Screens.Play;

namespace osu.Game.Rulesets.Scroll.UI
{
    [Cached]
    public partial class DrawableScrollRuleset : DrawableRuleset<ScrollHitObject>
    {
        public DrawableScrollRuleset(ScrollRuleset ruleset, IBeatmap beatmap, IReadOnlyList<Mod> mods = null)
            : base(ruleset, beatmap, mods)
        {
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            new ScrollBarLineGenerator(Beatmap).BarLines.ForEach(bar => Playfield.Add(bar));
        }

        protected new ScrollPlayfieldAdjustmentContainer PlayfieldAdjustmentContainer => (ScrollPlayfieldAdjustmentContainer)base.PlayfieldAdjustmentContainer;

        protected override Playfield CreatePlayfield() => new ScrollPlayfield();

        public override PlayfieldAdjustmentContainer CreatePlayfieldAdjustmentContainer() => new ScrollPlayfieldAdjustmentContainer();

        protected override ReplayInputHandler CreateReplayInputHandler(Replay replay) => new ScrollFramedReplayInputHandler(replay);

        public override DrawableHitObject<ScrollHitObject> CreateDrawableRepresentation(ScrollHitObject h)
        {
            switch (h)
            {
                case Freestyle freestyle:
                    return new DrawableFreestyle(freestyle);

                default:
                    return new DrawableHit((Hit)h);
            }
        }

        protected override PassThroughInputManager CreateInputManager() => new ScrollInputManager(Ruleset?.RulesetInfo);
    }
}
