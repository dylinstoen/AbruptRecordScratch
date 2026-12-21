using _Project.Scripts.Gameplay.Enums;
using UnityEngine;

// ARCH_KEEP:
namespace Assets._Project.Scripts.Level.State.Interface {
    public interface ILevelStateController {
        public void StartLevel();
        public void CompleteLevel();
        public void PlayerDied();
        void PauseLevel();
        void ResumeLevel();
    }
}

