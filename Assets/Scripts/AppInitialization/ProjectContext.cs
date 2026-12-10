using SoloTTRPGGenerator.Modules;
using SoloTTRPGGenerator.Modules.SceneSwitcher;
using VContainer;
using VContainer.Unity;

namespace SoloTTRPGGenerator.AppInitialization
{
    public class ProjectContext : LifetimeScope
    {
        protected override void Awake()
        {
            base.Awake();
            DontDestroyOnLoad(gameObject); 
        }

        protected override void Configure(IContainerBuilder builder)
        {
            IModule[] modules =
            {
                new SceneSwitcherModule(),
            };

            foreach (var module in modules)
                module.Install(builder);

            builder.RegisterEntryPoint<Bootstrapper>();
        }
    }
}
