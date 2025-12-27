using System.Collections.Generic; using UnityEngine;
namespace ToadFoot.Core.Pooling
{
    public class ObjectPool
    {
        public string Id { get; } public int Available => _a.Count; public int InUse => _u.Count;
        readonly GameObject _p; readonly Transform _c; readonly int _max; readonly bool _exp;
        readonly Queue<GameObject> _a = new(); readonly HashSet<GameObject> _u = new();
        public ObjectPool(PoolConfig cfg, Transform parent) { Id = cfg.poolId; _p = cfg.prefab; _max = cfg.maxSize; _exp = cfg.autoExpand; _c = new GameObject($"Pool_{cfg.poolId}").transform; _c.SetParent(parent); for (int i = 0; i < cfg.initialSize; i++) Create(); }
        GameObject Create() { var o = Object.Instantiate(_p, _c); o.SetActive(false); var h = o.GetComponent<PoolHandle>() ?? o.AddComponent<PoolHandle>(); h.Pool = this; _a.Enqueue(o); return o; }
        public GameObject Spawn(Vector3 pos, Quaternion rot)
        {
            GameObject o; if (_a.Count > 0) o = _a.Dequeue(); else if (_exp && (_max < 0 || Available + InUse < _max)) { o = Create(); _a.Dequeue(); } else return null;
            o.transform.SetPositionAndRotation(pos, rot); o.transform.SetParent(null); o.SetActive(true); _u.Add(o);
            foreach (var p in o.GetComponents<IPoolable>()) p.OnSpawn(); return o;
        }
        public bool Despawn(GameObject o) { if (!_u.Contains(o)) return false; foreach (var p in o.GetComponents<IPoolable>()) p.OnDespawn(); o.SetActive(false); o.transform.SetParent(_c); _u.Remove(o); _a.Enqueue(o); return true; }
        public void DespawnAll() { foreach (var o in new List<GameObject>(_u)) Despawn(o); }
    }
}
