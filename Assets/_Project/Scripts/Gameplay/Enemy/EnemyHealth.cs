using _Project.Scripts.Actors;
using _Project.Scripts.Gameplay.Structs;
using System;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Enemy {
    public class EnemyHealth : MonoBehaviour, IDamageable {
        [SerializeField, Min(1)] private float maxHealth;
        public float Current {  get; private set; }
        public bool IsDead => Current <= 0;
        public event Action Hit;
        public event Action Died;
        private void Awake() => Current = maxHealth;
        public void ApplyDamage(in HitContext ctx) {
            if (IsDead || ctx.Damage <= 0) return;
            Current = Mathf.Max(0, Current - ctx.Damage);
            if (IsDead) Died?.Invoke();
            else Hit?.Invoke();
        }
    }
}

