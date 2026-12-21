using _Project.Scripts.Actors;
using _Project.Scripts.Combat.BaseEnemy;
using _Project.Scripts.Utilities;
using _Project.Scripts.Utilities.HSM;
using Assets._Project.Scripts.Level.Services;
using UnityEngine;
using UnityEngine.AI;

namespace _Project.Scripts.Combat.HSM {
    public class Reposition : State {
        private PlayerDetector _playerDetector;
        private IPlayerFacade _playerFacade;
        private readonly RepositionMotor _repositionMotor;
        private readonly NavMeshAgent _agent;

        float _timeTillYouJustTryToAttackAnywaysMin = 0f;
        float _timeTillYouJustTryToAttackAnywaysMax = 2f;


        private bool _startedReposition;
        private CountdownTimer _timeToLiveTimer;
        public Reposition(StateMachine stateMachine, State parent, Transform source, RepositionDeps repositionDeps, NavMeshAgent agent, PlayerDetector playerDetector, Animator animator) : base(stateMachine, parent) {
            _playerDetector = playerDetector;
            var type = repositionDeps.repositionType;
            _repositionMotor = type == RepositionDeps.RepositionType.Melee
                ? new MeleeRepositionMotor(repositionDeps, source, agent, animator)
                : new RangedRepositionMotor(repositionDeps, source, agent, animator);
            _agent = agent;
            _timeTillYouJustTryToAttackAnywaysMin = repositionDeps.timeTillYouJustTryToAttackAnyWays.x;
            _timeTillYouJustTryToAttackAnywaysMax = repositionDeps.timeTillYouJustTryToAttackAnyWays.y;
            _timeToLiveTimer = new CountdownTimer(Random.Range(_timeTillYouJustTryToAttackAnywaysMin, _timeTillYouJustTryToAttackAnywaysMax));
        }

        protected override void OnEnter() {
            _playerFacade = SceneServiceLocator.Current.Player.PlayerFacade;
            if (_playerFacade is UnityEngine.Object obj && obj == null) {
                return;
            }
            if (_playerFacade == null) {
                return;
            }
            _startedReposition = false;
            _repositionMotor.OnEnter();
            _agent.isStopped = false;
            _agent.ResetPath();
            _timeToLiveTimer.Reset(Random.Range(_timeTillYouJustTryToAttackAnywaysMin, _timeTillYouJustTryToAttackAnywaysMax));
            _timeToLiveTimer.Start();
        }

        protected override void OnUpdate(float deltaTime) {
            if (_playerFacade == null) {
                _playerFacade = SceneServiceLocator.Current.Player.PlayerFacade;
                if( _playerFacade is UnityEngine.Object obj && obj == null) {
                    return;
                }
                if (_playerFacade == null) {
                    return;
                }
                return;
            }
            if (!_startedReposition) {
                _repositionMotor.BeginReposition(_playerFacade.Root);
                _startedReposition = true;
            }
            _timeToLiveTimer.Tick(deltaTime);
            _repositionMotor.Update(deltaTime);
        }

        protected override void OnExit() {
            _startedReposition = false;
            _repositionMotor.StopReposition();
        }

        protected override State GetTransition() {
            var parent = (Combat)Parent;
            if (_startedReposition && (_repositionMotor.IsFinished() || _timeToLiveTimer.IsFinished)) {
                return parent.Attack;
            }
            return null;
        }
    }
}