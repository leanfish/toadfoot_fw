using System; using System.Collections.Generic; using System.Linq;
namespace ToadFoot.Core.Events
{
    public static class EventBus
    {
        static readonly Dictionary<Type, List<Delegate>> _s = new();
        public static void Subscribe<T>(Action<T> h) where T : struct, IEvent { var t = typeof(T); if (!_s.ContainsKey(t)) _s[t] = new(); if (!_s[t].Contains(h)) _s[t].Add(h); }
        public static void Unsubscribe<T>(Action<T> h) where T : struct, IEvent { var t = typeof(T); if (_s.ContainsKey(t)) { _s[t].Remove(h); if (_s[t].Count == 0) _s.Remove(t); } }
        public static void Publish<T>(T e) where T : struct, IEvent { if (_s.TryGetValue(typeof(T), out var l)) foreach (var h in l.ToList()) (h as Action<T>)?.Invoke(e); }
        public static void Clear() => _s.Clear();
    }
}
