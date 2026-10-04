using _Project.Scripts.Core.Level.Interface;
using _Project.Scripts.Gameplay.Enums;
using System;
using UnityEngine;

namespace _Project.Scripts.Core.Level {
    public class LevelStateController : MonoBehaviour, ILevelStateSource, ILevelStateController {

        private LevelState state;

        public LevelState CurrentState => state;

        public bool IsGameplayActive =>
            state == LevelState.Playing;

        public event Action<LevelState> StateChanged;
        public event Action LevelCompleted;

        public void StartLevel() {
            SetState(LevelState.Playing);
        }

        public void CompleteLevel() {
            SetState(LevelState.Completed);
        }

        public void PlayerDied() {
            SetState(LevelState.Dead);
        }
        public void PauseLevel() {
            if (state != LevelState.Playing)
                return;

            SetState(LevelState.Paused);
        }

        public void ResumeLevel() {
            if (state != LevelState.Paused)
                return;

            SetState(LevelState.Playing);
        }
        private void SetState(LevelState newState) {
            if (state == newState)
                return;

            state = newState;

            if (newState == LevelState.Completed) {
                LevelCompleted?.Invoke();
            }

            StateChanged?.Invoke(state);
        }


    }
}
