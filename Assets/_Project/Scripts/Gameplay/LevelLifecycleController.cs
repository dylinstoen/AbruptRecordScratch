using _Project.Scripts.Actors;
using _Project.Scripts.GameRoot;
using _Project.Scripts.Input;
using _Project.Scripts.UI;
using _Project.Scripts.UI.DeathScreen;
using System;
using System.Collections;
using UnityEditor.MPE;
using UnityEngine;
using UnityEngine.SceneManagement;
using Assets._Project.Scripts.Level.State.Interface;

namespace _Project.Scripts.Gameplay {
    public class LevelLifecycleController : MonoBehaviour {
        [SerializeField] private int levelId = 1;
        [SerializeField] private float deathScreenDelay = 5f;

        private IDeathEvents _deathEvents;
        private IDeathScreen _deathScreen;
        private IInputModeService _inputMode;
        private IDeathUIIInputEvent _deathUiiInputEvent;
        private ILevelStateController _levelStateController;
        private ISceneLoaderService _sceneLoaderService;
        private ILevelCompleteScreen _levelCompleteScreen;
        private ILevelCompleteEvents _levelCompleteEvents;

        private ILevelCompleteUIInputEvent _levelCompleteUIInputEvent;
        private IProgressService _progressService;

        private Coroutine _deathRoutine;
        private bool _isDead;
        private bool _levelCompleted;
        private bool _initialized;
        public void Initialize(IDeathEvents deathEvents, 
            IDeathScreen deathScreen, 
            IInputModeService inputMode, 
            IDeathUIIInputEvent deathUiiInputEvent, 
            ILevelStateController levelStateController, 
            ISceneLoaderService sceneLoaderService, 
            ILevelCompleteEvents levelCompleteEvent, 
            ILevelCompleteScreen levelCompleteScreen,
            ILevelCompleteUIInputEvent levelCompleteUIInputEvent,
            IProgressService progressService) {

            Unsubscribe();
            _initialized = true;
            _deathEvents = deathEvents ?? throw new ArgumentNullException(nameof(deathEvents));
            _deathScreen = deathScreen ?? throw new ArgumentNullException(nameof(deathScreen));
            _inputMode = inputMode ?? throw new ArgumentNullException(nameof(inputMode));
            _deathUiiInputEvent = deathUiiInputEvent ?? throw new ArgumentNullException(nameof(deathUiiInputEvent));
            _levelStateController = levelStateController ?? throw new ArgumentNullException(nameof(levelStateController));
            _sceneLoaderService = sceneLoaderService ?? throw new ArgumentNullException(nameof(sceneLoaderService));
            _levelCompleteScreen = levelCompleteScreen ?? throw new ArgumentNullException(nameof(levelCompleteScreen));
            _levelCompleteEvents = levelCompleteEvent ?? throw new ArgumentNullException(nameof(levelCompleteEvent));
            _levelCompleteUIInputEvent = levelCompleteUIInputEvent ?? throw new ArgumentNullException(nameof(levelCompleteUIInputEvent));
            _progressService = progressService ?? throw new ArgumentNullException(nameof(progressService));

            _isDead = false;
            _levelCompleted = false;

            _deathScreen.Hide();
            _levelCompleteScreen.Hide();
            _inputMode.SetGameplay();
            if (isActiveAndEnabled)
                Subscribe();
        }

        private void OnEnable() {
            if (_initialized)
                Subscribe();
        }

        private void OnDisable() {
            Unsubscribe();
            StopDeathRoutine();
        }

        private void Subscribe() {
            if (_deathEvents != null)
                _deathEvents.Died += OnPlayerDied;

            if (_levelCompleteEvents != null)
                _levelCompleteEvents.LevelCompleted += OnLevelCompleted;

            if (_deathUiiInputEvent != null)
                _deathUiiInputEvent.ContinueRequested += OnDeathContinueRequested;

            if (_levelCompleteUIInputEvent != null)
                _levelCompleteUIInputEvent.ContinueRequested += OnLevelCompleteContinueRequested;
        }
        private void Unsubscribe() {
            if (_deathEvents != null)
                _deathEvents.Died -= OnPlayerDied;

            if (_levelCompleteEvents != null)
                _levelCompleteEvents.LevelCompleted -= OnLevelCompleted;

            if (_deathUiiInputEvent != null)
                _deathUiiInputEvent.ContinueRequested -= OnDeathContinueRequested;

            if (_levelCompleteUIInputEvent != null)
                _levelCompleteUIInputEvent.ContinueRequested -= OnLevelCompleteContinueRequested;
        }

        private void OnLevelCompleteContinueRequested() {
            if (!_levelCompleted)
                return;
            Debug.Log("Level Completed... Load next level");
            // TODO: Use scene loader
        }

        private void OnLevelCompleted() {
            if (_levelCompleted || _isDead)
                return;
            _levelCompleted = true;
            _progressService.CompleteLevel(levelId);
            _levelStateController.CompleteLevel();
            _inputMode.SetLevelComplete();
            _levelCompleteScreen.Show();
        }

        private void OnPlayerDied() {
            if (_isDead || _levelCompleted)
                return;

            _isDead = true;

            _levelStateController.PlayerDied();

            StopDeathRoutine();
            _deathRoutine = StartCoroutine(DeathSequence());
        }

        private IEnumerator DeathSequence() {
            yield return new WaitForSecondsRealtime(deathScreenDelay);

            _deathRoutine = null;

            _inputMode.SetDead();
            _deathScreen.Show();
        }

        private void OnDeathContinueRequested() {
            if (!_isDead)
                return;

            _deathScreen.Hide();
            ReloadActiveScene();
        }

        private void StopDeathRoutine() {
            if (_deathRoutine == null)
                return;

            StopCoroutine(_deathRoutine);
            _deathRoutine = null;
        }

        private void ReloadActiveScene() {
            string sceneName = SceneManager.GetActiveScene().name;
            _sceneLoaderService.LoadScene(sceneName);
        }
    }
}