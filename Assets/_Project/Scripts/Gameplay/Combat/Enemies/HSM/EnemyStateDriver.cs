using System;
using System.Linq;
using _Project.Scripts.Combat.BaseEnemy;
using _Project.Scripts.Combat.HSM.Structs;
using _Project.Scripts.Combat.Weapon;
using UnityEngine;
using _Project.Scripts.Utilities.HSM;
using UnityEngine.AI;
using Assets._Project.Scripts.Level.State.Interface;
using _Project.Scripts.Actors;

namespace _Project.Scripts.Combat.HSM {
    public class EnemyStateDriver : MonoBehaviour {
        [SerializeField] private AttackDeps attackDeps;
        [SerializeField] private RepositionDeps repositionDeps;
        [SerializeField] private WanderDeps wanderDeps;
        [SerializeField] private ChaseDeps chaseDeps;
        [SerializeField] private NavMeshAgent navMeshAgent;
        [SerializeField] private PlayerDetector playerDetector;
        [SerializeField] private EnemyWeaponController enemyWeaponController;
        [SerializeField] private Animator animator;
        [SerializeField] private Health health;
        [SerializeField] private EnemyMeleeAnimEventCallback enemyMeleeAnimEventCallback;
        
        private string lastPath;
        private StateMachine machine;
        EnemyRoot root;
        public bool IsPaused => isPaused;
        private bool isPaused = false;
        public void SetPaused(bool paused) {
            isPaused = paused;
            navMeshAgent.isStopped = paused;
            animator.speed = paused ? 0f : 1f;
        }
        private void Awake() {
            // StateMachine stateMachine, Transform source, AttackDeps attackDeps, RepositionDeps repositionDeps, WanderDeps wanderDeps, ChaseDeps chaseDeps, NavMeshAgent agent, PlayerDetector playerDetector
            root = new EnemyRoot(null, transform, attackDeps, repositionDeps, wanderDeps, chaseDeps, navMeshAgent, playerDetector, animator); 
            machine = new StateMachine(root);
            var builder = new StateMachineBuilder(root);
            machine = builder.Build();
            
        }
        private void OnEnable() {
            if (health == null)
                return;
            health.InternalDied += OnDeath;
            health.TakenDamage += OnHit;
            enemyMeleeAnimEventCallback.OnFinishedHit += OnFinishedHit;
            root.SwitchToAliveState();
        }

        private void OnFinishedHit() {
            root.FinishedGettingHit();
        }

        private void OnHit() {
            root.SwitchToHitState();
        }

        private void OnDisable() {
            if (health == null)
                return;
            health.InternalDied -= OnDeath;
            health.TakenDamage -= OnHit;
        }

        private void OnDeath() {
            root.SwitchToDeadState();
        }

        public void Tick() {
            if(isPaused) {
                return;
            }
            machine.Tick(Time.deltaTime);
            var path = StatePath(machine.Root.Leaf());
            if (lastPath != null && path != lastPath) {
                
                lastPath = path;
            }
        }

        static string StatePath(State s) {
            return string.Join(" > ", s.PathToRoot().AsEnumerable().Reverse().Select(n => n.GetType().Name));
        }
    }
}