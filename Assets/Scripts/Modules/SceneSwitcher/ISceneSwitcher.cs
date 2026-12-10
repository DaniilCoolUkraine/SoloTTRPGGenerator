using System.Threading;
using Cysharp.Threading.Tasks;

namespace SoloTTRPGGenerator.Modules.SceneSwitcher
{
    public interface ISceneSwitcher
    {
        // initialization
        void SetCancellationToken(CancellationToken token);

        // scene management
        UniTask LoadSceneWithId(int id);
    }
}