using System.Threading.Tasks; using UnityEngine; using UnityEngine.UI; using TMPro;
namespace ToadFoot.Systems.Scene
{
    public class LoadingScreen : MonoBehaviour
    {
        [SerializeField] CanvasGroup _cg; [SerializeField] Slider _bar; [SerializeField] TMP_Text _txt; [SerializeField] float _fade = 0.3f;
        void Awake() => gameObject.SetActive(false);
        public async Task Show() { gameObject.SetActive(true); _cg.alpha = 0; float t = 0; while (t < _fade) { t += Time.unscaledDeltaTime; _cg.alpha = t / _fade; await Task.Yield(); } _cg.alpha = 1; }
        public async Task Hide() { float t = 0; while (t < _fade) { t += Time.unscaledDeltaTime; _cg.alpha = 1 - t / _fade; await Task.Yield(); } _cg.alpha = 0; gameObject.SetActive(false); }
        public void SetProgress(float p) { if (_bar) _bar.value = p; if (_txt) _txt.text = $"{Mathf.RoundToInt(p * 100)}%"; }
    }
}
