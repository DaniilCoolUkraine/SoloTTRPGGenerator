using VContainer;

namespace SoloTTRPGGenerator.Modules
{
    public interface IModule
    {
        void Install(IContainerBuilder builder);
    }
}