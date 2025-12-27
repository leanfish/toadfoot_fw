using System.Collections.Generic; using UnityEngine;
namespace ToadFoot.Core.Tick
{
    public class TickManager : MonoBehaviour, IService
    {
        readonly List<ITickable> _t = new(); readonly List<ILateTick> _lt = new(); readonly List<IFixedTick> _ft = new();
        readonly List<ITickable> _tA = new(), _tR = new(); readonly List<ILateTick> _ltA = new(), _ltR = new(); readonly List<IFixedTick> _ftA = new(), _ftR = new();
        public bool IsPaused { get; set; }
        public void Initialize() => TFLog.Info(TFLog.Category.Core, "TickManager ready");
        public void Register(ITickable t) { if (!_t.Contains(t)) _tA.Add(t); }
        public void Register(ILateTick t) { if (!_lt.Contains(t)) _ltA.Add(t); }
        public void Register(IFixedTick t) { if (!_ft.Contains(t)) _ftA.Add(t); }
        public void Unregister(ITickable t) => _tR.Add(t);
        public void Unregister(ILateTick t) => _ltR.Add(t);
        public void Unregister(IFixedTick t) => _ftR.Add(t);
        void Update() { Proc(_t, _tA, _tR); if (IsPaused) return; float d = Time.deltaTime; for (int i = 0; i < _t.Count; i++) _t[i].Tick(d); }
        void LateUpdate() { Proc(_lt, _ltA, _ltR); if (IsPaused) return; float d = Time.deltaTime; for (int i = 0; i < _lt.Count; i++) _lt[i].LateTick(d); }
        void FixedUpdate() { Proc(_ft, _ftA, _ftR); float d = Time.fixedDeltaTime; for (int i = 0; i < _ft.Count; i++) _ft[i].FixedTick(d); }
        void Proc<T>(List<T> m, List<T> a, List<T> r) { if (a.Count > 0) { m.AddRange(a); a.Clear(); } if (r.Count > 0) { foreach (var x in r) m.Remove(x); r.Clear(); } }
    }
}
