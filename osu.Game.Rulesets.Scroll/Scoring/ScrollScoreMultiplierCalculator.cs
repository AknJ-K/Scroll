using osu.Game.Rulesets.Scoring;
using osu.Game.Rulesets.Scroll.Mods;

namespace osu.Game.Rulesets.Scroll.Scoring
{
    public partial class ScrollScoreMultiplierCalculator : ScoreMultiplierCalculator
    {
        public ScrollScoreMultiplierCalculator(ScoreMultiplierContext context) : base(context)
        {
            #region Difficulty Reduction
            Single<ScrollModNoFail>(hasMultiplier: 0.5);
            Single<ScrollModDaycore>(hasMultiplier: halfTime => rateAdjustMultiplier(halfTime.SpeedChange.Value));
            Single<ScrollModHalfTime>(hasMultiplier: daycore => rateAdjustMultiplier(daycore.SpeedChange.Value));
            #endregion

            #region Difficulty Increase
            Single<ScrollModDoubleTime>(hasMultiplier: doubleTime => rateAdjustMultiplier(doubleTime.SpeedChange.Value));
            Single<ScrollModNightcore>(hasMultiplier: nightcore => rateAdjustMultiplier(nightcore.SpeedChange.Value));
            // Perfect
            // Sudden death
            Single<ScrollModHidden>(hasMultiplier: 1.06);
            Single<ScrollModFlashlight>(hasMultiplier: 1.12);
            // Accuracy challenge
            #endregion

            #region Automation
            // Autoplay
            // Cinema
            Single<ScrollModRelax>(hasMultiplier: 0.1);
            #endregion
        }

        private static double rateAdjustMultiplier(double speedChange)
        {
            // Round to the nearest multiple of 0.1.
            double value = (int)(speedChange * 10) / 10.0;

            // Offset back to 0.
            value -= 1;

            if (speedChange >= 1)
                return 1 + value / 5;
            else
                return 0.6 + value;
        }
    }
}
