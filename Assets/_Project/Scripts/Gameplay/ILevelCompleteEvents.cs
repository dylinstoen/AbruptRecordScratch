using System;

namespace _Project.Scripts.Gameplay {
    public interface ILevelCompleteEvents {
        public event Action LevelCompleted;
    }
}