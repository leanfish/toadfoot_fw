using UnityEngine;
using ToadFoot.Core.Tick;
using ToadFoot.Core.Pooling;
namespace ToadFoot.Core
{
    public static class Bootstrapper
    {
        static bool _init;
        static GameObject _root;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Boot()
        {
            if (_init) return; _init = true;
            var cfg = Resources.Load<BootstrapConfig>("ToadFoot/BootstrapConfig");
            if (cfg) TFLog.SetVerbose(cfg.verboseLogging);
            _root = new GameObject("=== TOADFOOT ===");
            Object.DontDestroyOnLoad(_root);
            ServiceLocator.Register(_root.AddComponent<TickManager>());
            ServiceLocator.Register(_root.AddComponent<PoolManager>());
            ServiceLocator.Register(_root.AddComponent<AppStateMachine>());
            TFLog.Info(TFLog.Category.Core, "Bootstrap complete");
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { _init = false; _root = null; ServiceLocator.Reset(); }
    }
}
