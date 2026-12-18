using _Project.Scripts.Combat.BaseEnemy;
using _Project.Scripts.Utilities.HSM;
using System;
using UnityEngine;

namespace _Project.Scripts.Combat.HSM {
    public class HitState : State {
        EnemyRoot enemyRoot;
        private Animator _animator;
        private bool _hitFinished = false;
        PlayerDetector _playerDetector;

        bool _hitRequested = false;

        public HitState(StateMachine stateMachine, State parent, Animator animator, PlayerDetector playerDetector) : base(stateMachine, parent) {
            enemyRoot = (EnemyRoot)parent;
            _playerDetector = playerDetector;
            _animator = animator;
            _hitFinished = false;
        }

        private void OnHitFinished() {
            _hitFinished = true;
        }

        protected override void OnEnter() {
            if(_hitRequested) {
                return;
            }
            _hitRequested = true;
            enemyRoot.HitFinished += OnHitFinished;
            _hitFinished = false;
            _animator.SetTrigger("Hit");
        }
        protected override void OnExit() {
            _hitRequested = false;
            enemyRoot.HitFinished -= OnHitFinished;
        }
        public State DetermineNextState() {
            if (_playerDetector.ShouldEnterCombat()) {
                return enemyRoot.CombatState;
            }
            return enemyRoot.WanderState;
        }
        protected override State GetTransition() {
            if(_hitFinished) {
                return DetermineNextState();
            }
            return null;
        }

    }
}