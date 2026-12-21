using _Project.Scripts.Gameplay.Enums;
using _Project.Scripts.GameRoot;
using _Project.Scripts.Input;
using _Project.Scripts.UI.Navigation;
using System;
using UnityEngine;
using Assets._Project.Scripts.Level.State.Interface;

namespace _Project.Scripts.UI.Pause {
    public class PauseMenuController : MonoBehaviour {
        [SerializeField] private MenuNavigationController navigation;
        [SerializeField] private MenuPage pausePage;
        [SerializeField] private MenuOption mainMenuOption;
        [SerializeField] private MenuPage pauseMenuPromptPage;
        [SerializeField] private PauseMenuPromptController pauseMenuPromptController;

        private ILevelStateController _levelStateController;
        private ILevelStateSource _levelStateSource;
        private IInputModeService _inputMode;
        private GameplayPauseInput _pauseInput;
        private ISceneLoaderService _sceneLoaderService;

        private bool _pauseMenuOpen;

        public void Initialize(
            ILevelStateController levelStateController,
            ILevelStateSource levelStateSource,
            IInputModeService inputMode,
            GameplayPauseInput pauseInput,
            ISceneLoaderService sceneLoaderService
        ) {
            Unsubscribe();
            _levelStateController = levelStateController ?? throw new ArgumentNullException(nameof(levelStateController));
            _levelStateSource = levelStateSource ?? throw new ArgumentNullException(nameof(levelStateSource));
            _inputMode = inputMode ?? throw new ArgumentNullException(nameof(inputMode));
            _pauseInput = pauseInput ?? throw new ArgumentNullException(nameof(pauseInput));
            _sceneLoaderService = sceneLoaderService ?? throw new ArgumentNullException(nameof(sceneLoaderService));
            _pauseMenuOpen = false;
            pauseMenuPromptController.Initialize(this);
            navigation.Close();
            Subscribe();
        }

        private void OnDestroy() {
            Unsubscribe();

            Time.timeScale = 1f;
        }

        private void Subscribe() {
            if (_pauseInput != null)
                _pauseInput.PauseRequested += OnPauseRequested;

            if (_levelStateSource != null)
                _levelStateSource.StateChanged += OnLevelStateChanged;
        }

        private void Unsubscribe() {
            if (_pauseInput != null)
                _pauseInput.PauseRequested -= OnPauseRequested;

            if (_levelStateSource != null)
                _levelStateSource.StateChanged -= OnLevelStateChanged;
        }

        private void OnPauseRequested() {
            _levelStateController.PauseLevel();
        }

        private void OnLevelStateChanged(LevelState state) {
            switch (state) {
                case LevelState.Paused:
                    OpenPauseMenu();
                    break;

                case LevelState.Playing:
                    ClosePauseMenu();
                    _inputMode.SetGameplay();
                    break;

                case LevelState.Dead:
                case LevelState.Completed:
                    ClosePauseMenu();
                    break;
            }
        }

        private void OpenPauseMenu() {
            if (_pauseMenuOpen)
                return;

            _pauseMenuOpen = true;

            Time.timeScale = 0f;

            _inputMode.SetUI();

            navigation.OpenRoot(pausePage);
        }

        private void ClosePauseMenu() {
            if (!_pauseMenuOpen)
                return;

            _pauseMenuOpen = false;

            navigation.RequestBack();

            Time.timeScale = 1f;
        }

        public void Resume() {
            _levelStateController.ResumeLevel();
        }

        public void OnOpenPausePrompt() {
            navigation.OpenSubmenu(pauseMenuPromptPage, mainMenuOption);
        }
        public void GoToMainMenu() {
            _sceneLoaderService.LoadScene("MainMenu");
        }
        public void CloseSubmenu() {
            navigation.RequestBack();
        }
    }
}