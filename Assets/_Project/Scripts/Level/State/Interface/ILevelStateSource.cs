using _Project.Scripts.Gameplay.Enums;
using System;
using UnityEngine;

// ARCH_KEEP:
namespace Assets._Project.Scripts.Level.State.Interface {
    public interface ILevelStateSource
    {
        public LevelState CurrentState { get; }
        public event Action LevelCompleted;
        event Action<LevelState> StateChanged;
    }
}
