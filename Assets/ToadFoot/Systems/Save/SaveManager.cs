using System; using System.IO; using System.Collections.Generic; using UnityEngine; using ToadFoot.Core; using ToadFoot.Core.Events;
namespace ToadFoot.Systems.Save
{
    public class SaveManager : MonoBehaviour, IService
    {
        [SerializeField] int _ver = 1, _slots = 3; [SerializeField] bool _encrypt;
        readonly List<ISaveable> _registered = new();
        int _cur = -1; string Root => Path.Combine(Application.persistentDataPath, "Saves");

        public void Initialize() { Directory.CreateDirectory(Root); TFLog.Info(TFLog.Category.Save, $"SaveManager: {Root}"); }
        public void Register(ISaveable s) { if (!_registered.Contains(s)) _registered.Add(s); }
        public void Unregister(ISaveable s) => _registered.Remove(s);

        string GetPath(int i) => Path.Combine(Root, $"save_{i}.json");
        public SaveSlot[] GetSlots() { var s = new SaveSlot[_slots]; for (int i = 0; i < _slots; i++) { s[i] = new SaveSlot { index = i }; var p = GetPath(i); if (File.Exists(p)) try { var d = JsonUtility.FromJson<SaveData>(Read(p)); s[i].isEmpty = false; s[i].timestamp = d.timestamp; } catch { } } return s; }

        public void Save(int slot) {
            var d = new SaveData { version = _ver, timestamp = DateTime.Now.ToString("g") };
            foreach (var s in _registered) d.entries.Add(new SaveEntry { id = s.SaveId, json = JsonUtility.ToJson(s.CaptureState()) });
            Write(GetPath(slot), JsonUtility.ToJson(d));
            _cur = slot; EventBus.Publish(new GameSavedEvent { SlotIndex = slot });
            TFLog.Info(TFLog.Category.Save, $"Saved slot {slot}: {_registered.Count} objects");
        }

        public bool Load(int slot) {
            var p = GetPath(slot); if (!File.Exists(p)) return false;
            var d = JsonUtility.FromJson<SaveData>(Read(p));
            var lookup = new Dictionary<string, string>();
            foreach (var e in d.entries) lookup[e.id] = e.json;
            foreach (var s in _registered) if (lookup.TryGetValue(s.SaveId, out var json)) s.RestoreState(JsonUtility.FromJson<object>(json));
            _cur = slot; EventBus.Publish(new GameLoadedEvent { SlotIndex = slot });
            TFLog.Info(TFLog.Category.Save, $"Loaded slot {slot}");
            return true;
        }

        public void Delete(int slot) { var p = GetPath(slot); if (File.Exists(p)) File.Delete(p); }
        string Read(string p) { var t = File.ReadAllText(p); return _encrypt ? System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(t)) : t; }
        void Write(string p, string t) => File.WriteAllText(p, _encrypt ? Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(t)) : t);
    }
}
