using UnityEngine;
namespace ToadFoot.Core.Pooling
{
    [System.Serializable] public class PoolConfig { public string poolId; public GameObject prefab; public int initialSize = 10, maxSize = 50; public bool autoExpand = true; }
}
