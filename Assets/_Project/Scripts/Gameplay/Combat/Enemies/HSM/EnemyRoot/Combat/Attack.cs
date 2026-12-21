using _Project.Scripts.Actors;
using _Project.Scripts.Combat.BaseEnemy;
using _Project.Scripts.Combat.Weapon;
using _Project.Scripts.Utilities.HSM;
using Assets._Project.Scripts.Level.Services;
using System;
using UnityEngine;
using UnityEngine.AI;

namespace _Project.Scripts.Combat.HSM {
    public class Attack : State {
        private AttackMotor _attackMotor;
        private IPlayerFacade _playerFacade;
        private NavMeshAgent _agent;
        public Attack(StateMachine stateMachine, State parent, Transform source, NavMeshAgent agent, AttackDeps attackDeps, PlayerDetector playerDetector, Animator animator) : base(stateMachine, parent) {
            _attackMotor = new AttackMotor(attackDeps, source, animator);
            _agent = agent;
        }
        protected override void OnEnter() {
            if (!DoesPlayerExist())
                return;
            _agent.isStopped = true;
            _agent.ResetPath();
            _attackMotor.BeginAttck(_playerFacade.Root);
        }

        public bool IsFinished() {
            return _attackMotor.IsFinished;
        }

        private bool DoesPlayerExist() {
            _playerFacade = SceneServiceLocator.Current.Player.PlayerFacade;
            if (_playerFacade is UnityEngine.Object obj && obj == null) {
                return false;
            }
            if (_playerFacade == null) {
                return false;
            }
            return true;
        }

        protected override void OnUpdate(float deltaTime) {
            if (!DoesPlayerExist())
                return;
            _attackMotor.Update(deltaTime);
        }

        protected override void OnExit() {
            _attackMotor.StopFire();
            _agent.isStopped = false;
        }

        protected override State GetTransition() {
            var parent = (Combat)Parent;
            if (IsFinished()) {
                return parent.Reposition;
            }
            return null;
        }
    }
}