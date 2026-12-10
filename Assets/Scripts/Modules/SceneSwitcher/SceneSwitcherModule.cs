using SoloTTRPGGenerator.Modules.SceneSwitcher.Impl;
using VContainer;

namespace SoloTTRPGGenerator.Modules.SceneSwitcher
{
    public class SceneSwitcherModule : IModule
    {
        public void Install(IContainerBuilder builder)
        {
            builder.Register<ISceneSwitcher, LazySceneSwitcher>(Lifetime.Singleton);
        }
    }
}