using System;
using _Project.Scripts.Actors;
using _Project.Scripts.Utilities;
using Assets._Project.Scripts.Level.Services;
using UnityEngine;

namespace _Project.Scripts.Combat.BaseEnemy {
    public class PlayerDetector : MonoBehaviour {
        [SerializeField] private float detectionCooldown = 1f;
        [SerializeField] private float detectionAngle = 60f;
        [SerializeField] private float detectionRadius = 10f;
        [SerializeField] private float innerDetectionRadius = 5f;
        [SerializeField] private float attackRange = 2f;
        [SerializeField] private LayerMask attackLayerMask;
        private CountdownTimer _detectionTimer;
        private IDetectionStrategy _detectionStrategy;
        [SerializeField] private EnemyEncounter encounter;


        private void Start() {
            _detectionTimer = new CountdownTimer(detectionCooldown);
            _detectionStrategy = new ConeDetectionStrategy(detectionAngle, detectionRadius, innerDetectionRadius);
        }

        private void OnEnable() {
            if(encounter == null) {
                return;
            }
            encounter.Register(this);
        }

        private void OnDisable() {
            if (encounter == null) {
                return;
            }
            encounter.Unregister(this);
        }

        public bool PlayerExist() {
            var playerFacade = SceneServiceLocator.Current.Player.PlayerFacade;
            if (playerFacade is UnityEngine.Object obj && obj == null) {
                return false;
            }
            if (playerFacade == null) {
                return false;
            }
            return true;
        }
        
        public bool ShouldEnterCombat() {
            if(encounter != null && encounter.IsActive) {
                return true;
            }
            if(!CanDetectPlayer()) {
                return false;
            }
            encounter?.Activate();
            return true;
        }

        public bool CanDetectPlayer() {
            if (!TryGetPlayerTarget(out Transform target)) {
                return false;
            }
            bool detectPlayer = _detectionStrategy.Execute(target, transform, _detectionTimer);
            return _detectionTimer.IsRunning || detectPlayer;
        }

        private bool TryGetPlayerTarget(out Transform target) {
            target = null;

            var playerFacade = SceneServiceLocator.Current.Player.PlayerFacade;

            if (playerFacade is UnityEngine.Object obj && obj == null)
                return false;

            if (playerFacade == null)
                return false;

            target = playerFacade.Root;
            return target != null;
        }

        void Update() => _detectionTimer.Tick(Time.deltaTime);

        
        public bool CanAttackPlayer() {
            if (!TryGetPlayerTarget(out Transform target)) {
                return false;
            }
            bool canDetectPlayer = Physics.CheckSphere(transform.position, attackRange, attackLayerMask, QueryTriggerInteraction.Ignore);
            Debug.Log("Can Attack Player: " + canDetectPlayer);
            return canDetectPlayer;
        }

        public void SetDetectionStrategy(IDetectionStrategy detectionStrategy) => _detectionStrategy = detectionStrategy;


        private void OnDrawGizmos() {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, innerDetectionRadius);
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}