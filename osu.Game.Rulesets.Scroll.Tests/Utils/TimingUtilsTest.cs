using NUnit.Framework;
using osu.Game.Beatmaps.ControlPoints;
using osu.Game.Rulesets.Scroll.Utils;

namespace osu.Game.Rulesets.Scroll.Tests.Utils
{
    [TestFixture]
    public class TimingUtilsTest
    {
        [Test]
        public void GetCurrentBeatAtTime()
        {
            const double delta = 0.001;
            var controlPoints = new ControlPointInfo();
            controlPoints.Add(50, new TimingControlPoint
            {
                BeatLength = 1000,
            });
            controlPoints.Add(4050, new TimingControlPoint
            {
                BeatLength = 1500,
            });
            controlPoints.Add(7050, new TimingControlPoint
            {
                BeatLength = 1000,
            });

            // Assert.Negative(TimingUtils.GetCurrentBeatAtTime(controlPoints, -50));
            Assert.AreEqual(0, TimingUtils.GetCurrentBeatAtTime(controlPoints, 50), delta);
            Assert.AreEqual(2, TimingUtils.GetCurrentBeatAtTime(controlPoints, 2050), delta);
            Assert.AreEqual(4, TimingUtils.GetCurrentBeatAtTime(controlPoints, 4050), delta);
            // Assert.AreEqual(5, TimingUtils.GetCurrentBeatAtTime(controlPoints, 5550), delta);
            Assert.AreEqual(6, TimingUtils.GetCurrentBeatAtTime(controlPoints, 7050), delta);
        }
    }
}
