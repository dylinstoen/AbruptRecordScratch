using _Project.Scripts.Gameplay.Enums;
using System;
using UnityEngine;


// ARCH_NEW: Part of Level State Controller
namespace Assets._Project.Scripts.Level.State {
    public sealed class LevelSession {
        public LevelState State { get; private set; } = LevelState.Loading;
        public event Action<LevelState> Changed;
        public bool TryTransition(LevelState next) {
            // Make sure its a valid transition. For example, playing state can go to to paused, dead, or completed but you cant go from loading to dead
            bool allowed = (State, next) switch {
                (LevelState.Loading, LevelState.Playing) => true,
                (LevelState.Playing, LevelState.Paused or LevelState.Dead or LevelState.Completed) => true,
                (LevelState.Paused, LevelState.Playing) => true,
                _ => false
            };
            if (!allowed) return false;
            State = next;
            Changed?.Invoke(State);
            return true;
        }
    }
}

