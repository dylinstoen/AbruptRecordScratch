using _Project.Scripts.Actors;
using _Project.Scripts.Combat.BaseEnemy;
using _Project.Scripts.Combat.HSM.Structs;
using _Project.Scripts.Utilities.HSM;
using System;
using UnityEngine;
using UnityEngine.AI;

namespace _Project.Scripts.Combat.HSM {
    public class EnemyRoot : State {
        // States
        public readonly Combat CombatState;
        public readonly Chase ChaseState;
        public readonly Wander WanderState;
        public readonly Dead DeadState;
        public readonly HitState HitState;

        // Dependencies
        private readonly PlayerDetector _playerDetector;

        // Animator Hashes
        public static readonly int IdleHash =
            Animator.StringToHash("Idle");

        public static readonly int AttackHash =
            Animator.StringToHash("Attack");

        public static readonly int WalkHash =
            Animator.StringToHash("Walk");

        public static readonly int DieHash =
            Animator.StringToHash("DeadState");

        public static readonly int VelocityHash =
            Animator.StringToHash("Velocity");

        // State Requests
        private bool _isDead;
        private bool _hitRequested;
        private bool _reviveRequested;

        // Detection Tracking
        private bool _wasPlayerDetected;

        public event Action HitFinished;

        public EnemyRoot(
            StateMachine stateMachine,
            Transform source,
            AttackDeps attackDeps,
            RepositionDeps repositionDeps,
            WanderDeps wanderDeps,
            ChaseDeps chaseDeps,
            NavMeshAgent agent,
            PlayerDetector playerDetector,
            Animator animator
        ) : base(stateMachine, null) {
            _playerDetector = playerDetector;

            CombatState = new Combat(stateMachine,
                this,
                source,
                attackDeps,
                repositionDeps,
                agent,
                playerDetector,
                animator
            );

            ChaseState = new Chase(
                stateMachine,
                this,
                agent,
                chaseDeps,
                playerDetector,
                animator
            );

            WanderState = new Wander(
                stateMachine,
                this,
                wanderDeps,
                agent,
                playerDetector,
                animator
            );

            HitState = new HitState(
                stateMachine,
                this,
                animator,
                playerDetector
            );

            DeadState = new Dead(stateMachine, this, animator);

            _isDead = false;
            _hitRequested = false;
            _reviveRequested = false;

            _wasPlayerDetected = playerDetector.PlayerExist();
        }

        protected override State GetInitialState() {
            return WanderState;
        }

        protected override State GetTransition() {
            // Priority 1: Death
            if (_isDead) {
                return DeadState;
            }
            // Priority 2: Revival
            if (_reviveRequested) {
                _reviveRequested = false;
                return WanderState;
            }

            // Priority 3: Hit interruption
            if (_hitRequested) {
                _hitRequested = false;
                return HitState;
            }

            // Priority 4: Player detection
            bool playerDetected = _playerDetector.PlayerExist();

            if (_wasPlayerDetected && !playerDetected) {
                _wasPlayerDetected = false;
                return WanderState;
            }

            _wasPlayerDetected = playerDetected;

            return null;
        }
        public void SwitchToDeadState() {
            _isDead = true;
            // Death overrides pending interruptions
            _hitRequested = false;
            _reviveRequested = false;
        }

        public void SwitchToAliveState() {
            if (!_isDead)
                return;

            _isDead = false;
            _reviveRequested = true;
            _hitRequested = false;
            _wasPlayerDetected = _playerDetector.PlayerExist();
        }
        internal void SwitchToHitState() {
            // Ignore hit reactions while dead
            if (_isDead || _reviveRequested) {
                Debug.Log("Cant hit");
                return;
            }
            _hitRequested = true;
        }

        internal void FinishedGettingHit() {
            HitFinished?.Invoke();
        }
    }
}