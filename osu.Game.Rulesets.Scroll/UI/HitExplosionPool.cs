using osu.Framework.Graphics.Pooling;
using osu.Game.Rulesets.Scoring;

namespace osu.Game.Rulesets.Scroll.UI
{
    internal partial class HitExplosionPool : DrawablePool<HitExplosion>
    {
        private readonly HitResult hitResult;

        public HitExplosionPool(HitResult hitResult)
            : base(15)
        {
            this.hitResult = hitResult;
        }

        protected override HitExplosion CreateNewDrawable() => new HitExplosion(hitResult);
    }
}
