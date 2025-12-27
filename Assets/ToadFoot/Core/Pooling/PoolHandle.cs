using UnityEngine;
namespace ToadFoot.Core.Pooling
{
    /// <summary>Added automatically to pooled objects. Enables O(1) despawn.</summary>
    public class PoolHandle : MonoBehaviour
    {
        public ObjectPool Pool { get; internal set; }
    }
}
