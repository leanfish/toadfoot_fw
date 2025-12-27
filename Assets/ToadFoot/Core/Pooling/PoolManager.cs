using System.Collections; using System.Collections.Generic; using UnityEngine;
namespace ToadFoot.Core.Pooling
{
    public class PoolManager : MonoBehaviour, IService
    {
        [SerializeField] List<PoolConfig> _cfgs = new();
        readonly Dictionary<string, ObjectPool> _p = new(); Transform _c;
        public void Initialize() { _c = new GameObject("=== POOLS ===").transform; _c.SetParent(transform); foreach (var cfg in _cfgs) CreatePool(cfg); TFLog.Info(TFLog.Category.Core, $"PoolManager: {_p.Count} pools"); }
        public void CreatePool(PoolConfig cfg) { if (string.IsNullOrEmpty(cfg.poolId) || cfg.prefab == null || _p.ContainsKey(cfg.poolId)) return; _p[cfg.poolId] = new ObjectPool(cfg, _c); }
        public void CreatePool(GameObject prefab, int init = 10, int max = 50) => CreatePool(new PoolConfig { poolId = prefab.name, prefab = prefab, initialSize = init, maxSize = max });
        public GameObject Spawn(string id, Vector3 pos, Quaternion rot) => _p.TryGetValue(id, out var p) ? p.Spawn(pos, rot) : null;
        public GameObject Spawn(string id, Vector3 pos) => Spawn(id, pos, Quaternion.identity);
        public GameObject Spawn(string id) => Spawn(id, Vector3.zero, Quaternion.identity);
        public void Despawn(GameObject o) { if (o == null) return; var h = o.GetComponent<PoolHandle>(); if (h != null && h.Pool != null) { h.Pool.Despawn(o); return; } Destroy(o); }
        public void Despawn(GameObject o, float d) => StartCoroutine(Del(o, d));
        IEnumerator Del(GameObject o, float d) { yield return new WaitForSeconds(d); Despawn(o); }
        public void DespawnAll(string id) { if (_p.TryGetValue(id, out var p)) p.DespawnAll(); }
        public void DespawnAll() { foreach (var p in _p.Values) p.DespawnAll(); }
    }
}
