using _Project.Scripts.Gameplay.Enums;
using System;
using UnityEngine;
using Assets._Project.Scripts.Level.State.Interface;

// ARCH_MIGRATED: LevelStateController
namespace Assets._Project.Scripts.Level.State {
    public class LevelStateController : MonoBehaviour, ILevelStateSource, ILevelStateController {

        private readonly LevelSession session = new();

        public LevelState CurrentState => session.State;

        public bool IsGameplayActive => CurrentState == LevelState.Playing;

        public event Action<LevelState> StateChanged;
        public event Action LevelCompleted;


        private void OnEnable() {
            session.Changed += OnChanged;
        }


        private void OnDisable() {
            session.Changed -= OnChanged;
            if (CurrentState == LevelState.Paused) Time.timeScale = 1f;
        }
        public void StartLevel() {
            if (CurrentState == LevelState.Loading) session.TryTransition(LevelState.Playing);
        }

        public void CompleteLevel() => session.TryTransition(LevelState.Completed);

        public void PlayerDied() => session.TryTransition(LevelState.Dead);
        public void PauseLevel() => session.TryTransition(LevelState.Paused);

        public void ResumeLevel() {
            if (CurrentState == LevelState.Paused) session.TryTransition(LevelState.Playing);
        }
        private void OnChanged(LevelState state) {
            Time.timeScale = state == LevelState.Paused ? 0f : 1f;
            StateChanged?.Invoke(state);
        }
    }
}
