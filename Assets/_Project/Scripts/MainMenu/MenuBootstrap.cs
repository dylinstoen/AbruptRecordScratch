using NUnit.Framework;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using _Project.Scripts.GameRoot;
using _Project.Scripts.UI.Navigation;
namespace _Project.Scripts.MainMenu {
    public class MenuBootstrap : MonoBehaviour {

        
        [SerializeField] private MenuInputModeTracker inputModeTracker;
        [SerializeField] private MenuNavigationController navigation;
        [Header("Level Select")]
        [SerializeField] private LevelSelectController levelSelectController;

        [Header("Menu Page")]
        [SerializeField] private MainMenuController mainMenuController;
        [SerializeField] private MenuPage[] menuPages;


        [Header("Settings")]
        [SerializeField] private SettingsService settingsService;
        [SerializeField] private SettingsMenuController settingsMenuController;
        [SerializeField] private SettingsSessionController settingsSessionController;
        [SerializeField] private KeybindMenuController keybindMenuController;
        [SerializeField] private InputBindingController inputBindingController;
        [SerializeField] private KeybindSessionController keybindSessionController;
        [SubHeader("Keybind")]
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private ActionContainer actionContainer;

       
        //[SerializeField] private MenuPage audioMenu;
        //[SerializeField] private MenuPage videoMenu;

        private void Start() {
            keybindSessionController.Initialize(inputBindingController, navigation);
            settingsSessionController.Initialize(settingsService, navigation);
            mainMenuController.Initialize(settingsSessionController, GameRoot.GameRoot.Instance.Progress, GameRoot.GameRoot.Instance.SceneLoader);
            settingsMenuController.Initialize(keybindSessionController, navigation);
            levelSelectController.Initialize(GameRoot.GameRoot.Instance.Progress, GameRoot.GameRoot.Instance.SceneLoader);

            actionContainer.Initialize(actions.FindActionMap("Gameplay"), keybindMenuController);
            keybindMenuController.Initialize(navigation);

            foreach(MenuPage page in menuPages) {
                page.Initialize(inputModeTracker);
                page.gameObject.SetActive(false);
            }
            
            //audioMenu.Initialize(inputModeTracker);
            //videoMenu.Initialize(inputModeTracker);
        }
    }
}
