using UnityEngine;
namespace ToadFoot.Core
{
    [CreateAssetMenu(menuName = "ToadFoot/Core/Bootstrap Config")]
    public class BootstrapConfig : ScriptableObject
    {
        public string firstScene = "";
        public bool verboseLogging = false;
    }
}
