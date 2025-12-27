using System; using System.Collections.Generic;
namespace ToadFoot.Core
{
    public static class ServiceLocator
    {
        static readonly Dictionary<Type, IService> _s = new();
        public static void Register<T>(T svc) where T : IService { _s[typeof(T)] = svc; svc.Initialize(); }
        public static T Get<T>() where T : IService => _s.TryGetValue(typeof(T), out var s) ? (T)s : throw new Exception($"Missing: {typeof(T).Name}");
        public static bool TryGet<T>(out T svc) where T : IService { if (_s.TryGetValue(typeof(T), out var s)) { svc=(T)s; return true; } svc=default; return false; }
        public static void Reset() => _s.Clear();
    }
}
