using _Project.Scripts.Core.Level.Interface;
using _Project.Scripts.Gameplay;
using System;
using UnityEngine;

namespace _Project.Scripts.Core.Level {
    public class EndLevelTrigger : MonoBehaviour, ILevelCompleteEvents {

        public event Action LevelCompleted;
        // TODO: End level ALWAYS displays score -> goes to loading screen -> loading screen loads next level -> next level starts -> score is reset to 0. 
        private void OnTriggerEnter(Collider other) {
            if (!other.CompareTag("Player")) {
                return;
            }
            Debug.Log("Level completed!");
            LevelCompleted?.Invoke();
        }
    }
}


