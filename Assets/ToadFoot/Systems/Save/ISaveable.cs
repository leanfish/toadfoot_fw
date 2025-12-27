using UnityEngine;
namespace ToadFoot.Systems.Save
{
    public interface ISaveable { string SaveId { get; } object CaptureState(); void RestoreState(object state); }

    /// <summary>Base class for saveable MonoBehaviours. Handles registration automatically.</summary>
    public abstract class SaveableBehaviour : MonoBehaviour, ISaveable
    {
        public abstract string SaveId { get; }
        public abstract object CaptureState();
        public abstract void RestoreState(object state);

        protected virtual void OnEnable() { if (ToadFoot.Core.ServiceLocator.TryGet<SaveManager>(out var sm)) sm.Register(this); }
        protected virtual void OnDisable() { if (ToadFoot.Core.ServiceLocator.TryGet<SaveManager>(out var sm)) sm.Unregister(this); }
    }
}
