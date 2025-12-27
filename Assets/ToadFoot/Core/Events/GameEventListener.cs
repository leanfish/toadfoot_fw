using UnityEngine; using UnityEngine.Events;
namespace ToadFoot.Core
{
    public class GameEventListener : MonoBehaviour
    {
        [SerializeField] GameEvent _event;
        [SerializeField] UnityEvent _response;
        void OnEnable() => _event?.Register(this);
        void OnDisable() => _event?.Unregister(this);
        public void OnEventRaised() => _response?.Invoke();
    }
}
