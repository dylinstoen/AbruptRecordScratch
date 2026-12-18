using _Project.Scripts.Utilities.HSM;
using UnityEngine;

namespace _Project.Scripts.Combat.HSM {
    public class Dead : State {
        Animator _animator;
        public Dead(StateMachine stateMachine, State parent, Animator animator) : base(stateMachine, parent) {
            _animator = animator;
        }
        bool isDead = false;
        protected override void OnEnter() {
            if (isDead)
                return;
            isDead = true;
            _animator.SetTrigger("Die");
            base.OnEnter();

        }
        protected override void OnExit() {
            base.OnExit();
            isDead = false;
        }
        protected override State GetTransition() {
            return null;
        }
    }
}