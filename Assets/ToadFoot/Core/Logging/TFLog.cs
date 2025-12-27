using UnityEngine;
namespace ToadFoot.Core
{
    public static class TFLog
    {
        public enum Category { Core, Audio, Save, UI, Input, Scene, Combat, Dialogue, Inventory, Quest, AI, Game }
        private static bool _verbose;
        public static void SetVerbose(bool v) => _verbose = v;
        public static void Info(Category c, string m) => Debug.Log($"<color={Color(c)}><b>[{c}]</b></color> {m}");
        public static void Warning(Category c, string m) => Debug.LogWarning($"<color={Color(c)}><b>[{c}]</b></color> {m}");
        public static void Error(Category c, string m) => Debug.LogError($"<color={Color(c)}><b>[{c}]</b></color> {m}");
        public static void Verbose(Category c, string m) { if (_verbose) Info(c, m); }
        static string Color(Category c) => c switch { Category.Core=>"#FF6B35", Category.Audio=>"#4ECDC4", Category.Save=>"#45B7D1", Category.Combat=>"#FF6B6B", _=>"#FFFFFF" };
    }
}
