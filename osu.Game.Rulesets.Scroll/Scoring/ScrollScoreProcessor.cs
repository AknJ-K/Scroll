using System;
using System.Collections.Generic;
using System.Linq;
using osu.Framework.Logging;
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
        private Dictionary<int, double> scores = new Dictionary<int, double>();

        private ProgramEntry[] blueMeter;
        private ProgramEntry[] orangeMeter;
        private ProgramEntry[] purpleMeter;

        private int objectCount = 0;
        private IEnumerable<ScrollAction> expectedActions = Array.Empty<ScrollAction>();
        private HashSet<ScrollAction> pressedActions = new HashSet<ScrollAction>();

        private int getInputs(double time)
        {
            return getHitCount(time);
        }

        private int getHitCount(double time)
        {
            double barStart = TimingUtils.GetBarStartAtTime(Beatmap.Value.ControlPointInfo, time);
            double barEnd = barStart + TimingUtils.GetBarLengthAtTime(Beatmap.Value.ControlPointInfo, time);

            return judgements.Count(j => j.Type.IsHit() && j.HitObject is Hit && j.HitObject.StartTime >= barStart && j.HitObject.StartTime < barEnd);
        }
        private int getMissCount(double time)
        {
            double barStart = TimingUtils.GetBarStartAtTime(Beatmap.Value.ControlPointInfo, time);
            double barEnd = barStart + TimingUtils.GetBarLengthAtTime(Beatmap.Value.ControlPointInfo, time);

            return judgements.Count(j => j.Type.IsMiss() && j.HitObject is Hit && j.HitObject.StartTime >= barStart && j.HitObject.StartTime < barEnd);
        }

        private List<JudgementResult> judgements = new List<JudgementResult>();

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
            judgements.Add(result);
        }

        protected override void RemoveScoreChange(JudgementResult result)
        {
            judgements.Remove(result);
        }

        protected double EvaluateMeters(bool max = false)
        {
            double blue = evaluateMeter(blueMeter, max);
            double orange = evaluateMeter(orangeMeter, max);
            double purple = evaluateMeter(purpleMeter, max);
            Logger.Log($"{objectCount} -- {getInputs(Time.Current - 1)}, {getHitCount(Time.Current - 1)}, {getMissCount(Time.Current - 1)}");
            Logger.Log($"{blue}, {orange}, {purple}");
            return blue + orange + purple;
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
            if (bar > currentBar && objectCount > 0)
                scores[bar] = EvaluateMeters();
            currentBar = bar;

            double barStart = TimingUtils.GetBarStartAtTime(Beatmap.Value.ControlPointInfo, Time.Current);
            double barEnd = barStart + TimingUtils.GetBarLengthAtTime(Beatmap.Value.ControlPointInfo, Time.Current);

            objectCount = Beatmap.Value.HitObjects.Count(h => h is Hit && h.StartTime >= barStart && h.StartTime < barEnd);
        }

        protected override double ComputeTotalScore(double comboProgress, double accuracyProgress, double bonusPortion)
        {
            double finalScore = 0;
            foreach (var score in scores)
            {
                if (score.Key < currentBar)
                    finalScore += score.Value;
            }
            return finalScore;
        }

        private double normalAdd(bool max) => max ? objectCount : getHitCount(Time.Current - 100);
        private double normalSub(bool max) => max ? 0 : -getMissCount(Time.Current - 100);
        private double nombarSub(bool max) => throw new NotImplementedException();
        private double mbarKeyOut(bool max) => throw new NotImplementedException();
        private double mbarTimeOut(bool max) => throw new NotImplementedException();
        private double mbarNumOut(bool max) => max ? 0 : -Math.Abs(getInputs(Time.Current - 100) - objectCount);
        private double allkeyOutNh(bool max) => throw new NotImplementedException();
        private double allkeyOut(bool max) => throw new NotImplementedException();
        private double rendaOut(bool max)
        {
            if (max) return 0;
            if (Beatmap.Value == null) return 0;

            int beats = Beatmap.Value.ControlPointInfo.TimingPointAt(Time.Current).TimeSignature.Numerator;
            int dots = beats * 4;

            if (getInputs(Time.Current - 100) + 2 >= dots)
                return -1;
            return 0;
        }
        private double manemaneCheckSub(bool max) => max ? objectCount : getHitCount(Time.Current - 100) * 2 - getInputs(Time.Current - 100);
        private double manemaneCheck(bool max) => manemaneCheckSub(max) - (max ? 0 : getInputs(Time.Current - 100) - objectCount);

        private struct ProgramEntry
        {
            public Func<bool, double> Program;
            public double Multiplier;
        }
    }
}
