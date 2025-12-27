using UnityEngine;
namespace ToadFoot.Core
{
    public abstract class GenericGameEventListener<T> : MonoBehaviour
    {
        [SerializeField] protected GenericGameEvent<T> _event;
        void OnEnable() => _event?.Register(this);
        void OnDisable() => _event?.Unregister(this);
        public abstract void OnEventRaised(T v);
    }
}
