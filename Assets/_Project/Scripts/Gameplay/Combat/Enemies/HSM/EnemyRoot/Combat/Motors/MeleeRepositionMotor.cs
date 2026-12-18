using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

namespace _Project.Scripts.Combat.HSM {
    public class MeleeRepositionMotor : RepositionMotor {
        // Melee will reposition around the target
        // Lets say there is a radius of 1 around the source and i want to travel 2 units around the source, convert units to travel to radiants?
        private readonly float _repositionRadiusAroundTarget;
        private readonly Transform _source;
        private readonly RepositionDeps.RepositionDirection _repositionDirection;
        private readonly Vector2 _repositionRange;

        float prevMag = 0f;
        private int _steps = 10;
        private int _currentStep = 0;
        Vector3 candidatePosition;
        private int currentSampleAmountNavmesh = 0;
        private int navmeshSampleLimit = 10;
        private Vector3 _initialDirection;
        private float _totalAngleDeg;

        public MeleeRepositionMotor(RepositionDeps repositionDeps, Transform source, NavMeshAgent agent, Animator animator) : base(animator, agent) {
            _source = source;
            _repositionRadiusAroundTarget =  repositionDeps.repositionRadiusAroundTarget;
            _repositionDirection = repositionDeps.repositionDirection;
            _repositionRange = repositionDeps.repositionRange;
        }


        protected override void TryPickDestination() {
            if (!HasReachedDestination())
                return;

            if (_currentStep >= _steps) {

                StopReposition();
                return;
            }

            candidatePosition = GetCandidatePosition();

            if (!NavMesh.SamplePosition(candidatePosition, out NavMeshHit hit, _repositionRadiusAroundTarget, NavMesh.AllAreas)) {
                if (currentSampleAmountNavmesh > navmeshSampleLimit) {
                    StopReposition();
                }
                currentSampleAmountNavmesh++;
            }
            _agent.SetDestination(hit.position);
            _hasDestination = true;
            currentSampleAmountNavmesh = 0;
            _currentStep++;
        }

        private Vector3 GetCandidatePosition() {
            float progress = (float)(_currentStep + 1) / _steps;
            float angle = _totalAngleDeg * progress;
            Quaternion rotation = Quaternion.AngleAxis(angle,Vector3.up);
            Vector3 newDir = rotation * _initialDirection;
            return _target.position + newDir * (_repositionRadiusAroundTarget + 0.2f);
        }

        protected override void TryFinishReposition() {
            if (!HasReachedDestination()) {
                if(prevMag != _agent.velocity.normalized.magnitude && _agent.velocity.normalized.magnitude > 0f) {
                    _animator.SetFloat(EnemyRoot.VelocityHash, _agent.velocity.normalized.magnitude);
                    prevMag = _agent.velocity.normalized.magnitude;
                }
                
                return;
            }

            _hasDestination = false;
            if(_currentStep < _steps) {
                return;
            }
            
            StopReposition();
        }
        public override void BeginReposition(Transform target) {
            base.BeginReposition(target);
            _agent.autoBraking = false;
            _currentStep = 0;

            CalculateEndDestination();
        }

        private void CalculateEndDestination() {
            Vector3 fromTargetToEnemy = _source.position - _target.position;
            fromTargetToEnemy.y = 0f;

            // skip if enemy overlaps player
            if (fromTargetToEnemy.sqrMagnitude < 0.001f)
                return;

            _initialDirection = fromTargetToEnemy.normalized;
            float totalAngleRad = Random.Range(_repositionRange.x, _repositionRange.y) / _repositionRadiusAroundTarget;
            _totalAngleDeg = totalAngleRad * Mathf.Rad2Deg;
            if (_repositionDirection == RepositionDeps.RepositionDirection.Right)
                _totalAngleDeg = -_totalAngleDeg;
        }
    }
}