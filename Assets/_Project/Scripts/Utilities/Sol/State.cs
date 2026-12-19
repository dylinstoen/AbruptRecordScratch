using System.Collections.Generic;

namespace _Project.Scripts.Utilities.Sol {
    public class State {
        public StateMachine Machine { get; internal set; }
        public State Parent;
        public State ActiveChild;
        internal readonly List<State> Children = new List<State>();
        public bool IsActive { get; internal set;  }

        protected State(State parent = null) {
            Parent = parent;
            parent?.Children.Add(this);
        }
        protected virtual State GetInitialState() => null;
        protected virtual State GetTransition() => null;
        protected virtual void OnEnter() { }
        protected virtual void OnExit() { }
        protected virtual void OnUpdate(float dt) { }

        // Only affect this node. Machine owns the actual traversal
        internal void EnterSelf() { IsActive = true; OnEnter(); }
        internal void ExitSelf() { OnExit(); IsActive = false; }
        internal State Initial() => GetInitialState();
        internal State Transition() => GetTransition();
        internal void UpdateSelf(float dt) => OnUpdate(dt);

        public State GetActiveLeaf() {
            State s = this;
            while (s.ActiveChild != null) s = s.ActiveChild;
            return s;
        }
    }
}

