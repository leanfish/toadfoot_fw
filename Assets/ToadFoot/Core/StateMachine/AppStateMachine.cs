namespace ToadFoot.Core
{
    public class AppStateMachine : StateMachineBase<AppState>, IService
    {
        public void Initialize() { SetInitialState(AppState.Boot); TFLog.Info(TFLog.Category.Core, "AppStateMachine ready"); }
        public bool IsPlaying => IsState(AppState.Gameplay);
        public bool IsPaused => IsState(AppState.Paused);
    }
}
