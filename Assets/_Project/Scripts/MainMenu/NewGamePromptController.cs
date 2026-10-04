using _Project.Scripts.GameRoot;
using UnityEngine;

namespace _Project.Scripts.MainMenu {
    public class NewGamePromptController : MonoBehaviour {
        private MainMenuController _mainMenuController;
        public void Initialize(MainMenuController mainMenuController) {
            _mainMenuController = mainMenuController;
        }
        public void OnYes() {
            _mainMenuController.ConfirmNewGame();
        }
        public void OnNo() {
            _mainMenuController.CloseSubmenu();
        }
    }
}

