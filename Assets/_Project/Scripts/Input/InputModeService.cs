using UnityEngine;
using UnityEngine.InputSystem;

namespace _Project.Scripts.Input {
    public sealed class InputModeService : MonoBehaviour, IInputModeService {
        [SerializeField] private PlayerInput playerInput;
        [SerializeField] private DeathUiInput deathUiInput;
        [SerializeField] private LevelCompleteUiInput levelCompleteUiInput;
        public IDeathUIIInputEvent DeathUIIInputEvent => deathUiInput;
        public ILevelCompleteUIInputEvent LevelCompleteUIInputEvent => levelCompleteUiInput;
        public void SetGameplay()
        {
            playerInput.SwitchCurrentActionMap("Gameplay");
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void SetDead()
        {
            playerInput.SwitchCurrentActionMap("DeadState");
        }

        public void SetUI() {
            playerInput.SwitchCurrentActionMap("UI");

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        public void SetLevelComplete() {
            playerInput.SwitchCurrentActionMap("LevelComplete");
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}