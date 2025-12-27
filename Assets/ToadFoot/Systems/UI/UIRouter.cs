using System.Collections.Generic; using System.Linq; using UnityEngine; using ToadFoot.Core; using ToadFoot.Core.Events;
namespace ToadFoot.Systems.UI
{
    public class UIRouter : MonoBehaviour, IService
    {
        [SerializeField] List<UIScreen> _screens = new(); [SerializeField] string _init;
        Stack<UIScreen> _stack = new(); Dictionary<string, UIScreen> _map = new();
        public void Initialize() { foreach (var s in _screens) { if (s == null) continue; _map[s.ScreenId] = s; s.gameObject.SetActive(false); } if (!string.IsNullOrEmpty(_init)) Push(_init); TFLog.Info(TFLog.Category.UI, "UIRouter ready"); }
        void Update() { if (Input.GetKeyDown(KeyCode.Escape) && _stack.Count > 0) _stack.Peek().OnBack(); }
        public void Push(string id) { if (!_map.TryGetValue(id, out var s)) return; if (_stack.Count > 0) _stack.Peek().OnPause(); _stack.Push(s); s.OnEnter(); if (s.Pauses) Time.timeScale = 0; EventBus.Publish(new ScreenPushedEvent { ScreenId = id }); }
        public void Pop() { if (_stack.Count == 0) return; var s = _stack.Pop(); s.OnExit(); if (s.Pauses && !_stack.Any(x => x.Pauses)) Time.timeScale = 1; if (_stack.Count > 0) _stack.Peek().OnResume(); EventBus.Publish(new ScreenPoppedEvent { ScreenId = s.ScreenId }); }
        public void PopAll() { while (_stack.Count > 0) Pop(); }
    }
}
