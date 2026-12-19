using UnityEngine;
using UnityEngine.Events;

namespace _Project.Scripts.Gameplay.Player {
    public class EnemyTarget : MonoBehaviour {
        [SerializeField] private Transform aimPoint;
        [SerializeField] private UnityEvent<float> damageReceived = new UnityEvent<float>();
        public Vector3 Position => transform.position;
        public Vector3 AimPoint => aimPoint ? aimPoint.position : transform.position + Vector3.up;
        public bool IsValid => isActiveAndEnabled && !IsDead;
        public bool IsDead { get; private set;  }
        public void SetDead(bool dead) => IsDead = dead;
        public void ReceiveDamage(float amount) {
            // IsValid = is Dead and is Active and enabled
            if (IsValid && amount > 0) damageReceived.Invoke(amount);
        }
    }
}

