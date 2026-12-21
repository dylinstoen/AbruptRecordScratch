using Assets._Project.Scripts.Level.State.Interface;
using _Project.Scripts.Gameplay;
using System;
using UnityEngine;

// ARCH_KEEP:
namespace Assets._Project.Scripts.Level.State {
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


