using UnityEngine;
using _Project.Scripts.UI.Navigation;
using _Project.Scripts.GameRoot;
namespace _Project.Scripts.MainMenu {
    public class MainMenuController : MonoBehaviour {
        [SerializeField] private int firstLevelIndex = 1;
        [SerializeField] private MenuNavigationController navigation;

        [Header("Pages")]
        [SerializeField] private MenuPage settingsPage;
        [SerializeField] private MenuPage levelSelectPage;

        [Header("Options")]
        [SerializeField] private MenuOption newGameOption;
        [SerializeField] private MenuOption levelSelectOption;
        [SerializeField] private MenuOption settingsOption;
        [SerializeField] private MenuOption continueButton;
        [Header("Prompt")]
        [SerializeField] private MenuPage newGamePromptPage;
        [SerializeField] private NewGamePromptController newGamePromptController;
        

        private SettingsSessionController _settingsSessionController;
        private IProgressService _progressService;
        private ISceneLoaderService _sceneLoaderService;

        public void Initialize(SettingsSessionController settingsSessionController, IProgressService progressService, ISceneLoaderService sceneLoaderService) {
            _settingsSessionController = settingsSessionController;
            _sceneLoaderService = sceneLoaderService;
            _progressService = progressService;
            continueButton.gameObject.SetActive(progressService.HasProgress);
            newGamePromptController.Initialize(this);
        }

        public void OnNewGame() {
            if (_progressService == null)
                return;
            if (_progressService.HasProgress) {
                navigation.OpenSubmenu(newGamePromptPage, newGameOption);
                return;
            }
            ConfirmNewGame();
        }
        public void ConfirmNewGame() {
            _progressService.ResetProgress();
            _sceneLoaderService.LoadLevel(firstLevelIndex);
        }

        public void CloseSubmenu() {
            navigation.RequestBack();
        }

        public void OnContinueButtonPressed() {
            _sceneLoaderService.LoadLevel(_progressService.CurrentLevel);
        }

        public void OpenSettings() {
            _settingsSessionController.Open(settingsOption);
        }

        public void OnLevelSelectPressed() {
            navigation.OpenSubmenu(levelSelectPage, levelSelectOption);
        }

        public void OnQuit() {
            Application.Quit();
        }

    }
}
