using UnityEngine; using ToadFoot.Core;
namespace ToadFoot.Systems.UI
{
    public abstract class UIScreen : MonoBehaviour
    {
        [SerializeField] string _id; [SerializeField] bool _pauses; [SerializeField] CanvasGroup _cg;
        public string ScreenId => _id; public bool Pauses => _pauses;
        public virtual void OnEnter() => gameObject.SetActive(true);
        public virtual void OnExit() => gameObject.SetActive(false);
        public virtual void OnPause() { if (_cg) _cg.interactable = false; }
        public virtual void OnResume() { if (_cg) _cg.interactable = true; }
        public virtual void OnBack() => ServiceLocator.Get<UIRouter>().Pop();
    }
}
