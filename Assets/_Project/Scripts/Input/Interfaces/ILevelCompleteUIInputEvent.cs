using System;

namespace _Project.Scripts.Input {
    public interface ILevelCompleteUIInputEvent {
        event Action ContinueRequested;
    }
}