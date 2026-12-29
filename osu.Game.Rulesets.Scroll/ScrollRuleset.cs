// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using osu.Framework.Graphics;
using osu.Framework.Input.Bindings;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Difficulty;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Scoring;
using osu.Game.Rulesets.Scroll.Beatmaps;
using osu.Game.Rulesets.Scroll.Mods;
using osu.Game.Rulesets.Scroll.Scoring;
using osu.Game.Rulesets.Scroll.UI;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.Scroll
{
    public class ScrollRuleset : Ruleset
    {
        public override string Description => "osu!scroll";

        public override DrawableRuleset CreateDrawableRulesetWith(IBeatmap beatmap, IReadOnlyList<Mod> mods = null) => new DrawableScrollRuleset(this, beatmap, mods);

        public override ScoreProcessor CreateScoreProcessor() => new ScrollScoreProcessor();

        public override HealthProcessor CreateHealthProcessor(double drainStartTime) => new ScrollHealthProcessor(drainStartTime);

        public override IBeatmapConverter CreateBeatmapConverter(IBeatmap beatmap) => new ScrollBeatmapConverter(beatmap, this);

        public override DifficultyCalculator CreateDifficultyCalculator(IWorkingBeatmap beatmap) => new ScrollDifficultyCalculator(RulesetInfo, beatmap);

        public override IEnumerable<Mod> GetModsFor(ModType type)
        {
            switch (type)
            {
                case ModType.DifficultyReduction:
                    return new Mod[]
                    {
                        new ScrollModNoFail(),
                        new MultiMod(new ScrollModHalfTime(), new ScrollModDaycore()),
                    };

                case ModType.DifficultyIncrease:
                    return new Mod[]
                    {
                        new MultiMod(new ScrollModSuddenDeath(), new ScrollModPerfect()),
                        new MultiMod(new ScrollModDoubleTime(), new ScrollModNightcore()),
                        new ScrollModHidden(),
                        new ScrollModFlashlight(),
                        new ScrollModAccuracyChallenge(),
                    };

                case ModType.Automation:
                    return new Mod[] {
                        new MultiMod(new ScrollModAutoplay(), new ScrollModCinema()),
                        new ScrollModRelax(),
                    };

                case ModType.Fun:
                    return new Mod[] {
                        new ScrollModAuthentic(),
                    };

                default:
                    return Array.Empty<Mod>();
            }
        }

        public override ScoreMultiplierCalculator CreateScoreMultiplierCalculator(ScoreMultiplierContext context) => new ScrollScoreMultiplierCalculator(context);

        public override string ShortName => "scroll";

        public override IEnumerable<KeyBinding> GetDefaultKeyBindings(int variant = 0) => new[]
        {
            new KeyBinding(InputKey.S, ScrollAction.Left),
            new KeyBinding(InputKey.D, ScrollAction.Square),
            new KeyBinding(InputKey.F, ScrollAction.Cross),
            new KeyBinding(InputKey.J, ScrollAction.Triangle),
            new KeyBinding(InputKey.K, ScrollAction.Circle),
            new KeyBinding(InputKey.L, ScrollAction.Right),
        };

        public override Drawable CreateIcon() => new ScrollRulesetIcon(this);

        // Leave this line intact. It will bake the correct version into the ruleset on each build/release.
        public override string RulesetAPIVersionSupported => CURRENT_RULESET_API_VERSION;
    }
}
