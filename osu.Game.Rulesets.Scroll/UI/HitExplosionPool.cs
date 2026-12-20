using osu.Framework.Graphics.Pooling;
using osu.Game.Rulesets.Scoring;

namespace osu.Game.Rulesets.Scroll.UI
{
    internal partial class HitExplosionPool : DrawablePool<HitExplosion>
    {
        public HitExplosionPool()
            : base(15)
        {
        }

        protected override HitExplosion CreateNewDrawable() => new HitExplosion();
    }
}
