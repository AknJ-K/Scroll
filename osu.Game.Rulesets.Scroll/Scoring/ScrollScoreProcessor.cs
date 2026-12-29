using System;
using System.Collections.Generic;
using System.Linq;
using osu.Game.Beatmaps;
using osu.Game.Extensions;
using osu.Game.Rulesets.Difficulty.Utils;
using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Scoring;
using osu.Game.Rulesets.Scroll.Objects;
using osu.Game.Rulesets.Scroll.Utils;
using osu.Game.Scoring;

namespace osu.Game.Rulesets.Scroll.Scoring
{
    // based on https://docs.google.com/document/d/1au4dYnIV7Uaa3CTdr9RtHxshAt_xsOws0vtJgI489Y8/edit?usp=sharing
    // and https://gist.github.com/TaiAurori/e4b043ba2b127032331d3ece92d4b86b#scoring
    public partial class ScrollScoreProcessor : ScoreProcessor
    {
        private int currentBar = int.MinValue;
        private double score = 0;

        private ProgramEntry[] blueMeter;
        private ProgramEntry[] orangeMeter;
        private ProgramEntry[] purpleMeter;

        #region Teacher Meter
        private int objectCount = 0;
        private IEnumerable<ScrollAction> expectedActions = Array.Empty<ScrollAction>();
        private HashSet<ScrollAction> pressedActions = new HashSet<ScrollAction>();

        private int inputs => hitCount + missCount;
        private int hitCount = 0;
        private int missCount = 0;
        #endregion

        public ScrollScoreProcessor()
            : base(new ScrollRuleset())
        {
            blueMeter = new ProgramEntry[]
            {
                new ProgramEntry { Program = normalAdd, Multiplier = 3 },
                new ProgramEntry { Program = normalSub, Multiplier = 3 },
                // new ProgramEntry { Program = nombarSub, Multiplier = 3 },
                // new ProgramEntry { Program = mbarKeyOut, Multiplier = 3 },
                // new ProgramEntry { Program = mbarTimeOut, Multiplier = 3 },
                new ProgramEntry { Program = mbarNumOut, Multiplier = 2 },
                // new ProgramEntry { Program = allkeyOutNh, Multiplier = 2 },
                new ProgramEntry { Program = rendaOut, Multiplier = 2 },
                new ProgramEntry { Program = manemaneCheckSub, Multiplier = 0.5 },
            };
            orangeMeter = new ProgramEntry[]
            {
                // new ProgramEntry { Program = nombarSub, Multiplier = 3 },
                // new ProgramEntry { Program = mbarKeyOut, Multiplier = 1 },
                // new ProgramEntry { Program = allkeyOut, Multiplier = 3 },
                new ProgramEntry { Program = rendaOut, Multiplier = 3 },
                // new ProgramEntry { Program = yakuOriginal, Multiplier = 1 },
            };
            purpleMeter = new ProgramEntry[]
            {
                // new ProgramEntry { Program = nombarSub, Multiplier = 3 },
                // new ProgramEntry { Program = mbarKeyOut, Multiplier = 1 },
                // new ProgramEntry { Program = allkeyOut, Multiplier = 1 },
                new ProgramEntry { Program = rendaOut, Multiplier = 1 },
                // new ProgramEntry { Program = yakuHane, Multiplier = 1.5 },
            };
        }

        protected override void ApplyScoreChange(JudgementResult result)
        {
            if (result.IsHit) hitCount++;
            else missCount++;
        }

        protected override void RemoveScoreChange(JudgementResult result)
        {
            if (result.IsHit) hitCount--;
            else missCount--;
        }

        protected double EvaluateMeters(bool max = false)
        {
            return evaluateMeter(blueMeter, max) + evaluateMeter(orangeMeter, max) + evaluateMeter(purpleMeter, max);
        }

        private static double evaluateMeter(ProgramEntry[] meter, bool max)
        {
            double accum = 0;
            foreach (var entry in meter)
                accum += entry.Program(max) * entry.Multiplier;
            return accum;
        }

        protected override void Update()
        {
            base.Update();

            if (Beatmap.Value != null)
            {
                double bar = TimingUtils.GetCurrentBarAtTime(Beatmap.Value.ControlPointInfo, Time.Current);
                if ((int)bar != currentBar)
                {
                    setCurrentBar((int)bar);
                }
            }
        }

        private void setCurrentBar(int bar)
        {
            currentBar = bar;
            if (objectCount > 0)
                score += EvaluateMeters();

            double barStart = TimingUtils.GetBarStartAtTime(Beatmap.Value.ControlPointInfo, Time.Current);
            double barEnd = barStart + TimingUtils.GetBarLengthAtTime(Beatmap.Value.ControlPointInfo, Time.Current);

            objectCount = Beatmap.Value.HitObjects.Count(h => h.StartTime >= barStart && h.StartTime < barEnd);
            hitCount = 0;
            missCount = 0;
        }

        protected override double ComputeTotalScore(double comboProgress, double accuracyProgress, double bonusPortion)
        {
            return score;
        }

        private double normalAdd(bool max) => max ? objectCount : hitCount;
        private double normalSub(bool max) => max ? 0 : -missCount;
        private double nombarSub(bool max) => throw new NotImplementedException();
        private double mbarKeyOut(bool max) => throw new NotImplementedException();
        private double mbarTimeOut(bool max) => throw new NotImplementedException();
        private double mbarNumOut(bool max) => max ? 0 : -Math.Abs(inputs - objectCount);
        private double allkeyOutNh(bool max) => throw new NotImplementedException();
        private double allkeyOut(bool max) => throw new NotImplementedException();
        private double rendaOut(bool max)
        {
            if (max) return 0;
            if (Beatmap.Value == null) return 0;

            int beats = Beatmap.Value.ControlPointInfo.TimingPointAt(Time.Current).TimeSignature.Numerator;
            int dots = beats * 4;

            if (inputs + 2 >= dots)
                return -1;
            return 0;
        }
        private double manemaneCheckSub(bool max) => max ? objectCount : hitCount * 2 - inputs;
        private double manemaneCheck(bool max) => manemaneCheckSub(max) - (max ? 0 : inputs - objectCount);

        private struct ProgramEntry
        {
            public Func<bool, double> Program;
            public double Multiplier;
        }
    }
}
