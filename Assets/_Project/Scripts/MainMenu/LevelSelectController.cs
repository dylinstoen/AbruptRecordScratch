using _Project.Scripts.GameRoot;
using _Project.Scripts.UI.Navigation;
using UnityEngine;
namespace _Project.Scripts.MainMenu {
    public class LevelSelectController : MonoBehaviour {
        [SerializeField] private LevelSelectOption[] levelOptions;
        [SerializeField] private MenuNavigationController navigation;

        private IProgressService _progressService;
        private ISceneLoaderService _sceneLoaderService;
        public void Initialize(IProgressService progressService, ISceneLoaderService sceneLoaderService) {
            _progressService = progressService;
            _sceneLoaderService = sceneLoaderService;

            Refresh();
        }

        private void Refresh() {
            foreach (LevelSelectOption option in levelOptions) {
                bool playable =
                    _progressService.IsLevelUnlocked(option.LevelNumber);

                option.SetPlayable(playable);
            }
        }

        public void LoadLevel(int level) {
            if (!_progressService.IsLevelUnlocked(level))
                return;

            _sceneLoaderService.LoadLevel(level);
        }

        public void OnReturnPressed() {
            navigation.RequestBack();
        }
    }
}
