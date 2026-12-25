using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Rulesets.Scroll.Objects;
using osu.Game.Rulesets.Scroll.Objects.Drawables;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.Scroll.UI
{
    public partial class BarLinePlayfield : Playfield
    {
        [BackgroundDependencyLoader]
        private void load()
        {
            AddInternal(new Container
            {
                RelativeSizeAxes = Axes.Both,
                Child = HitObjectContainer
            });

            RegisterPool<BarLine, DrawableBarLine>(50);
        }

        protected override HitObjectContainer CreateHitObjectContainer()
        {
            return new ScrollHitObjectContainer();
        }
    }
}
