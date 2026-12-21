using System;
using UnityEngine;
// ARCH_KEEP:
namespace Assets._Project.Scripts.Level.Services {
    public static class SceneServiceLocator {
        private static LevelServices _current;
        public static LevelServices Current {
            get {
                if (!_current) {
                    throw new InvalidOperationException("SceneServiceLocator.Current is null." +
                                                        "Ensure a scene service exist in the scene and has awake executed");
                }
                return _current;
            }
        }
        internal static void Bind(LevelServices services) {
            if (!services) throw new ArgumentNullException(nameof(services));
            if (_current != null && _current != services)
                throw new InvalidOperationException($"SceneServiceLocator already bound to '{_current.name}', cannot bind '{services.name}'.");
            _current = services;
        }
        internal static void Unbind(LevelServices services) {
            if(_current == services) _current = null;
        }
    }
}