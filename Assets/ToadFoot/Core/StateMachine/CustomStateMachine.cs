namespace ToadFoot.Core
{
    public abstract class CustomStateMachine<T> : StateMachineBase<T>, IService where T : System.Enum
    {
        public virtual void Initialize() => TFLog.Info(TFLog.Category.Core, $"CustomStateMachine<{typeof(T).Name}> ready");
    }
}
