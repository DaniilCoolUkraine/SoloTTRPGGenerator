using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace SoloTTRPGGenerator.Modules.SceneSwitcher.Impl
{
    public class LazySceneSwitcher : ISceneSwitcher
    {
        private static readonly Dictionary<string, int> SceneIds = new()
        {
            {"BootstrapScene", 0},
            {"PlayScene", 1}
        };

        private CancellationToken _defaultCancellationToken;
        
        // initialization
        public void SetCancellationToken(CancellationToken token)
        {
            _defaultCancellationToken = token;
        }

        // scene management
        public UniTask LoadSceneWithId(int id)
        {
            return SceneManager.LoadSceneAsync(id).ToUniTask(cancellationToken: _defaultCancellationToken);
        }
    }
}