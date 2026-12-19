using _Project.Scripts.Gameplay.Player;
using System.Collections.Generic;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Enemy {

    [RequireComponent(typeof(BoxCollider))]
    public class EnemyEncounter : MonoBehaviour {
        private readonly HashSet<EnemyBrain> members = new HashSet<EnemyBrain>();
        private BoxCollider Zone => GetComponent<BoxCollider>();
        public void Register(EnemyBrain enemy) => members.Add(enemy);
        public void Unregister(EnemyBrain enemy) => members.Remove(enemy);

        public void Alert(EnemyBrain source, EnemyTarget target) {

        }
    }
}

