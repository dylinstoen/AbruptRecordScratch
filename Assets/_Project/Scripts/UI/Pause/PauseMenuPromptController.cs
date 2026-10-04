using UnityEngine;

namespace _Project.Scripts.UI.Pause {
    public class PauseMenuPromptController : MonoBehaviour {
        private PauseMenuController _pauseMenuController;
        public void Initialize(PauseMenuController pauseMenuController) {
            _pauseMenuController = pauseMenuController;
        }
        public void OnYes() {
            _pauseMenuController.GoToMainMenu();
        }
        public void OnNo() {
            _pauseMenuController.CloseSubmenu();
        }
    }
}