#if UNITY_EDITOR
using System.Collections.Generic; using System.IO; using System.Text;
namespace ToadFoot.Editor.Content
{
    public static class CsvParser
    {
        public static List<Dictionary<string, string>> Parse(string path)
        {
            var r = new List<Dictionary<string, string>>(); var lines = File.ReadAllLines(path); if (lines.Length < 2) return r;
            var h = Line(lines[0]); for (int i = 1; i < lines.Length; i++) { if (string.IsNullOrWhiteSpace(lines[i])) continue; var v = Line(lines[i]); var row = new Dictionary<string, string>(); for (int j = 0; j < h.Length && j < v.Length; j++) row[h[j]] = v[j]; r.Add(row); } return r;
        }
        static string[] Line(string l) { var r = new List<string>(); var c = new StringBuilder(); bool q = false; foreach (char x in l) { if (x == '"') q = !q; else if (x == ',' && !q) { r.Add(c.ToString().Trim()); c.Clear(); } else c.Append(x); } r.Add(c.ToString().Trim()); return r.ToArray(); }
    }
}
#endif
