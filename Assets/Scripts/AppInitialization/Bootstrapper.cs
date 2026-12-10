using SoloTTRPGGenerator.Modules.SceneSwitcher;
using UnityEngine;
using VContainer;

namespace SoloTTRPGGenerator.AppInitialization
{
    public class Bootstrapper : MonoBehaviour
    {
        [Inject] private ISceneSwitcher _sceneSwitcher;
        
        private void Awake()
        {
            _sceneSwitcher.SetCancellationToken(destroyCancellationToken);
            _sceneSwitcher.LoadSceneWithId(1);
        }
    }
}