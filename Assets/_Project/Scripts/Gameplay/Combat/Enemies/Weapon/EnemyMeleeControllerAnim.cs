using System;
using System.Collections;
using _Project.Scripts.Combat.HSM;
using _Project.Scripts.Utilities;
using KBCore.Refs;
using UnityEngine;

namespace _Project.Scripts.Combat.Weapon {
    public class EnemyMeleeControllerAnim : EnemyWeaponController {
        [Header("Enemy Melee Controller Anim")]
        [SerializeField] EnemyMeleeAnimEventCallback enemyMeleeAnimEventCallback;
        [SerializeField] Collider damageCollider;
        private bool firing = false;
        public static int AttackToHash = Animator.StringToHash("Attack");
        private void Start() {
            firing = false;
        }
        private void OnEnable() {
            enemyMeleeAnimEventCallback.OnStartDamaging += HandleStartDamaging;
            enemyMeleeAnimEventCallback.OnFinishedDamaging += HandleFinishedDamaging;
            enemyMeleeAnimEventCallback.OnFinishedAttacking += HandleFinishedAttacking;

        }
        private void OnDisable() {
            enemyMeleeAnimEventCallback.OnStartDamaging -= HandleStartDamaging;
            enemyMeleeAnimEventCallback.OnFinishedDamaging -= HandleFinishedDamaging;
            enemyMeleeAnimEventCallback.OnFinishedAttacking -= HandleFinishedAttacking;
        }
        private void HandleStartDamaging() {
            damageCollider.enabled = true;
        }

        private void HandleFinishedDamaging() {
            damageCollider.enabled = false;
        }

        private void HandleFinishedAttacking() {
            firing = false;
            InvokeFinishedAttack();
        }
        public override bool CanAttack() => !firing;

        public override void StartFire() {
            firing = true;
            animator.SetTrigger(AttackToHash);
        }

        public override void StopFire() {
            firing = false;
        }


        public override void Tick() {
            return;
        }
    }
}