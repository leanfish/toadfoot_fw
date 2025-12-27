#if UNITY_EDITOR
using System; using System.Collections.Generic; using System.IO; using UnityEngine; using UnityEditor;
namespace ToadFoot.Editor.Content
{
    public class ImportResult { public List<string> Created = new(), Updated = new(), Warnings = new(), Errors = new(); public bool Ok => Errors.Count == 0; }
    public abstract class ContentImporter<T> where T : ScriptableObject
    {
        protected abstract string Folder { get; }
        protected abstract string[] Required { get; }
        public ImportResult Import(string csv)
        {
            var r = new ImportResult(); var rows = CsvParser.Parse(csv); if (rows.Count == 0) { r.Errors.Add("Empty"); return r; }
            foreach (var c in Required) if (!rows[0].ContainsKey(c)) r.Errors.Add($"Missing: {c}"); if (r.Errors.Count > 0) return r;
            foreach (var row in rows) { try { var id = row["id"]; if (string.IsNullOrEmpty(id)) continue; var path = $"Assets/Game/Content/{Folder}/{id}.asset"; var a = AssetDatabase.LoadAssetAtPath<T>(path); bool n = a == null; if (n) a = ScriptableObject.CreateInstance<T>(); Fill(a, row, r); if (n) { Directory.CreateDirectory(Path.GetDirectoryName(path)); AssetDatabase.CreateAsset(a, path); r.Created.Add(id); } else { EditorUtility.SetDirty(a); r.Updated.Add(id); } } catch (Exception e) { r.Errors.Add(e.Message); } }
            AssetDatabase.SaveAssets(); return r;
        }
        protected abstract void Fill(T a, Dictionary<string, string> row, ImportResult r);
        protected string Get(Dictionary<string, string> d, string k, string def = "") => d.TryGetValue(k, out var v) ? v : def;
        protected int GetInt(Dictionary<string, string> d, string k, int def = 0) => int.TryParse(Get(d, k), out var v) ? v : def;
        protected float GetFloat(Dictionary<string, string> d, string k, float def = 0) => float.TryParse(Get(d, k), out var v) ? v : def;
        protected E GetEnum<E>(Dictionary<string, string> d, string k, E def) where E : struct => Enum.TryParse(Get(d, k), true, out E v) ? v : def;
        protected Sprite FindSprite(string n, string f, ImportResult r) { if (string.IsNullOrEmpty(n)) return null; var g = AssetDatabase.FindAssets($"{n} t:Sprite", new[] { f }); if (g.Length == 0) { r.Warnings.Add($"Sprite: {n}"); return null; } return AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(g[0])); }
        protected GameObject FindPrefab(string n, string f, ImportResult r) { if (string.IsNullOrEmpty(n)) return null; var g = AssetDatabase.FindAssets($"{n} t:Prefab", new[] { f }); if (g.Length == 0) { r.Warnings.Add($"Prefab: {n}"); return null; } return AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(g[0])); }
    }
}
#endif
