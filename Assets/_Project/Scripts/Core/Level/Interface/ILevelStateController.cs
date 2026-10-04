using _Project.Scripts.Gameplay.Enums;
using UnityEngine;

namespace _Project.Scripts.Core.Level.Interface {
    public interface ILevelStateController {
        public void StartLevel();
        public void CompleteLevel();
        public void PlayerDied();
        void PauseLevel();
        void ResumeLevel();
    }
}

