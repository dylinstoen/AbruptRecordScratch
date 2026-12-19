using System;
using System.Collections.Generic;

namespace _Project.Scripts.Utilities.Sol {
    public sealed class StateMachine {
        public State Root { get; }
        public State ActiveLeaf => Started ? Root.GetActiveLeaf() : null;
        public bool Started { get; private set;  }
        private bool busy;

        public StateMachine(State root) {
            Root = root ?? throw new ArgumentNullException(nameof(root));
            if (root.Parent != null) throw new ArgumentException("Root cannot have a parent");
            Wire(root);
        }

        private void Wire(State state) {
            if (state.Machine != null) throw new InvalidOperationException("State already belongs to a machine");
            state.Machine = this;
            foreach (State child in state.Children) Wire(child);
        }
        public void Start() {
            if (Started) return;
            Started = true;
            Enter(Root);
            EnterDefaults(Root);
        }

        public void Tick(float dt) {
            if (busy) throw new InvalidOperationException("Reentrant tick");
            busy = true;
            try {
                if (!Started) Start();
                for (State s = Root; s != null; s = s.ActiveChild) {
                    State target = s.Transition();
                    if (target != null) {
                        ChangeState(target);
                        return;
                    }
                }
                for (State s = ActiveLeaf; s != null; s = s.Parent) {
                    s.UpdateSelf(dt);
                }
            }
            finally { busy = false; }
        }


        public void Stop() {
            if (!Started) return;
            if (busy) throw new InvalidOperationException("Cannot stop during Tick.");
            for (State s = ActiveLeaf; s != null;) {
                State parent = s.Parent;
                Exit(s);
                s = parent;
            }
            Started = false;
        }

        private void ChangeState(State target) {
            if (target.Machine != this) throw new ArgumentException("Foreign target state.");
            State leaf = ActiveLeaf;
            if (leaf == target) return;
            State lca = Lca(leaf, target);

            for (State s = leaf; s != lca;) {
                State parent = s.Parent;
                Exit(s);
                s = parent;
            }
            var path = new Stack<State>();
            for (State s = target; s != lca; s = s.Parent) path.Push(s);
            while (path.Count > 0) Enter(path.Pop());
            // Only the final target chooses its default descendants.
            EnterDefaults(target);
        }

        // Utilities
        private static State Lca(State a, State b) {
            var ancestors = new HashSet<State>();
            for (State s = a; s != null; s = s.Parent) ancestors.Add(s);
            for (State s = b; s != null; s = s.Parent)
                if (ancestors.Contains(s)) return s;
            throw new InvalidOperationException("States have no common root.");
        }

        // If there is a parent make sure the parents active child is set to this state. Enter state
        private static void Enter(State s) {
            if (s.Parent != null) s.Parent.ActiveChild = s;
            s.EnterSelf();
        }

        // This state is no longer active so remove itself from the active child of its parent
        private static void Exit(State s) {
            s.ExitSelf();
            if (s.Parent != null) s.Parent.ActiveChild = null;
            s.ActiveChild = null;
        }

        private static void EnterDefaults(State s) {
            while(true) {
                State child = s.Initial();
                if (child == null) return;
                if (child.Parent != s || child.Machine != s.Machine)
                    throw new InvalidOperationException("Initial state must be a direct child.");
                Enter(child);
                s = child;
            }
        }

    }
}

