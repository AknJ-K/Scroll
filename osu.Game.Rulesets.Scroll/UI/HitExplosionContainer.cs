using osu.Framework.Allocation;
using osu.Framework.Graphics.Containers;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Scroll.Utils;

namespace osu.Game.Rulesets.Scroll.UI
{
    internal partial class HitExplosionContainer : Container<HitExplosion>
    {
        [Resolved]
        protected IBeatSyncProvider BeatSyncSource { get; private set; } = null!;

        protected override void UpdateAfterChildrenLife()
        {
            base.UpdateAfterChildrenLife();

            foreach (var child in AliveChildren)
            {
                double currentMeasure = TimingUtils.GetCurrentBarAtTime(BeatSyncSource.ControlPoints, BeatSyncSource.Clock.CurrentTime);
                double measure = TimingUtils.GetCurrentBarAtTime(BeatSyncSource.ControlPoints, child.JudgedObject.HitObject.StartTime);

                child.Y = ScrollPlayfield.LANE_HEIGHT * ((int)measure - (int)currentMeasure);
            }
        }
    }
}
