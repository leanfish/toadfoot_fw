using System; using UnityEngine;
namespace ToadFoot.Core
{
    public abstract class StateMachineBase<T> : MonoBehaviour where T : Enum
    {
        public T CurrentState { get; private set; }
        public T PreviousState { get; private set; }
        public event Action<T, T> OnStateChanged;
        bool _init;
        public void SetInitialState(T s) { if (_init) return; CurrentState = PreviousState = s; _init = true; }
        public void ChangeState(T s) { if (!_init) { SetInitialState(s); return; } if (CurrentState.Equals(s)) return; PreviousState = CurrentState; CurrentState = s; OnStateChanged?.Invoke(PreviousState, CurrentState); }
        public bool IsState(T s) => CurrentState.Equals(s);
    }
}
