using UnityEngine; using ToadFoot.Core;
namespace ToadFoot.Systems.Settings
{
    public class SettingsManager : MonoBehaviour, IService
    {
        public GameSettings Current { get; private set; }
        public void Initialize() { Current = new GameSettings(); Apply(); TFLog.Info(TFLog.Category.Core, "SettingsManager ready"); }
        public void Apply() { QualitySettings.SetQualityLevel(Current.quality); QualitySettings.vSyncCount = Current.vsync ? 1 : 0; }
        public void Reset() { Current = new GameSettings(); Apply(); }
    }
}
