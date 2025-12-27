using UnityEngine; using UnityEngine.Events;
namespace ToadFoot.Core
{
    [CreateAssetMenu(menuName = "ToadFoot/Events/Int Event")] public class IntEvent : GenericGameEvent<int> { }
    public class IntEventListener : GenericGameEventListener<int> { [SerializeField] UnityEvent<int> _r; public override void OnEventRaised(int v) => _r?.Invoke(v); }
    [CreateAssetMenu(menuName = "ToadFoot/Events/Float Event")] public class FloatEvent : GenericGameEvent<float> { }
    public class FloatEventListener : GenericGameEventListener<float> { [SerializeField] UnityEvent<float> _r; public override void OnEventRaised(float v) => _r?.Invoke(v); }
    [CreateAssetMenu(menuName = "ToadFoot/Events/String Event")] public class StringEvent : GenericGameEvent<string> { }
    public class StringEventListener : GenericGameEventListener<string> { [SerializeField] UnityEvent<string> _r; public override void OnEventRaised(string v) => _r?.Invoke(v); }
    [CreateAssetMenu(menuName = "ToadFoot/Events/Bool Event")] public class BoolEvent : GenericGameEvent<bool> { }
    public class BoolEventListener : GenericGameEventListener<bool> { [SerializeField] UnityEvent<bool> _r; public override void OnEventRaised(bool v) => _r?.Invoke(v); }
}
