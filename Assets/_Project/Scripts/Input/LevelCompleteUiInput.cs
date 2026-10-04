using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Project.Scripts.Input {
    public class LevelCompleteUiInput : MonoBehaviour, ILevelCompleteUIInputEvent {
        [SerializeField] private PlayerInput playerInput;
        public event Action ContinueRequested;
        private InputAction _continueAction;
        private void Awake() {
            _continueAction = playerInput.actions.FindAction("Continue");
        }
        private void OnEnable() {
            _continueAction.performed += OnContinuePerformed;
        }

        private void OnDisable() {
            _continueAction.performed -= OnContinuePerformed;
        }
        private void OnContinuePerformed(InputAction.CallbackContext _) {
            if (playerInput.currentActionMap is { name: "LevelComplete" }) {
                Debug.Log("Continue Requested");
                ContinueRequested?.Invoke();
            }
        }
    }
}