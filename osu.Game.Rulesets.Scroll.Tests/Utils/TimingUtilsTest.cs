using NUnit.Framework;
using NUnit.Framework.Legacy;
using osu.Game.Beatmaps.ControlPoints;
using osu.Game.Beatmaps.Timing;
using osu.Game.Rulesets.Scroll.Utils;

namespace osu.Game.Rulesets.Scroll.Tests.Utils
{
    [TestFixture]
    public class TimingUtilsTest
    {
        [Test]
        public void GetBarLengthAtTime()
        {
            const double delta = 0.001;
            var controlPoints = new ControlPointInfo();
            controlPoints.Add(0100, new TimingControlPoint
            {
                BeatLength = 1000,
                TimeSignature = TimeSignature.SimpleQuadruple
            }); // bar length 4000
            controlPoints.Add(8100, new TimingControlPoint
            {
                BeatLength = 500,
                TimeSignature = TimeSignature.SimpleQuadruple
            }); // bar length 2000... cut off by next control point
            controlPoints.Add(9100, new TimingControlPoint
            {
                BeatLength = 1000,
                TimeSignature = TimeSignature.SimpleQuadruple
            }); // bar length 4000

            ClassicAssert.AreEqual(4000, TimingUtils.GetBarLengthAtTime(controlPoints, 0000), delta);
            ClassicAssert.AreEqual(4000, TimingUtils.GetBarLengthAtTime(controlPoints, 0100), delta);
            ClassicAssert.AreEqual(4000, TimingUtils.GetBarLengthAtTime(controlPoints, 1600), delta);
            ClassicAssert.AreEqual(4000, TimingUtils.GetBarLengthAtTime(controlPoints, 4600), delta);
            ClassicAssert.AreEqual(1000, TimingUtils.GetBarLengthAtTime(controlPoints, 8600), delta); // cut off
            ClassicAssert.AreEqual(4000, TimingUtils.GetBarLengthAtTime(controlPoints, 9600), delta);
        }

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

            ClassicAssert.Negative(TimingUtils.GetCurrentBeatAtTime(controlPoints, -50));
            ClassicAssert.AreEqual(0, TimingUtils.GetCurrentBeatAtTime(controlPoints, 50), delta);
            ClassicAssert.AreEqual(2, TimingUtils.GetCurrentBeatAtTime(controlPoints, 2050), delta);
            ClassicAssert.AreEqual(4, TimingUtils.GetCurrentBeatAtTime(controlPoints, 4050), delta);
            ClassicAssert.AreEqual(5, TimingUtils.GetCurrentBeatAtTime(controlPoints, 5550), delta);
            ClassicAssert.AreEqual(6, TimingUtils.GetCurrentBeatAtTime(controlPoints, 7050), delta);
        }
    }
}
