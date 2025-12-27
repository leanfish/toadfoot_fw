using System.Collections.Generic; using UnityEngine;
namespace ToadFoot.Core
{
    public abstract class GenericGameEvent<T> : ScriptableObject
    {
        readonly List<GenericGameEventListener<T>> _l = new();
        public void Raise(T v) { for (int i = _l.Count - 1; i >= 0; i--) _l[i].OnEventRaised(v); }
        public void Register(GenericGameEventListener<T> l) { if (!_l.Contains(l)) _l.Add(l); }
        public void Unregister(GenericGameEventListener<T> l) => _l.Remove(l);
    }
}
