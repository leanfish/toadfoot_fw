using System.Collections.Generic; using UnityEngine;
namespace ToadFoot.Core
{
    [CreateAssetMenu(menuName = "ToadFoot/Events/Game Event")]
    public class GameEvent : ScriptableObject
    {
        readonly List<GameEventListener> _l = new();
        public void Raise() { for (int i = _l.Count - 1; i >= 0; i--) _l[i].OnEventRaised(); }
        public void Register(GameEventListener l) { if (!_l.Contains(l)) _l.Add(l); }
        public void Unregister(GameEventListener l) => _l.Remove(l);
        #if UNITY_EDITOR
        public int ListenerCount => _l.Count;
        #endif
    }
}
