namespace _Project.Scripts.Input {
    public interface IInputModeService {
        void SetGameplay();
        void SetUI();
        void SetDead();
        void SetLevelComplete();
        IDeathUIIInputEvent DeathUIIInputEvent { get; }
    }
}