using System.Threading.Tasks; using UnityEngine; using UnityEngine.SceneManagement; using ToadFoot.Core; using ToadFoot.Core.Events;
namespace ToadFoot.Systems.Scene
{
    public class SceneRouter : MonoBehaviour, IService
    {
        [SerializeField] LoadingScreen _ls;
        public string CurrentScene { get; private set; } public bool IsLoading { get; private set; }
        public void Initialize() { CurrentScene = SceneManager.GetActiveScene().name; TFLog.Info(TFLog.Category.Scene, "SceneRouter ready"); }
        public async void LoadScene(string name, bool showLoading = true)
        {
            if (IsLoading) return; IsLoading = true;
            if (showLoading && _ls) await _ls.Show();
            var op = SceneManager.LoadSceneAsync(name); op.allowSceneActivation = false;
            while (op.progress < 0.9f) { _ls?.SetProgress(op.progress); await Task.Yield(); }
            op.allowSceneActivation = true; while (!op.isDone) await Task.Yield();
            CurrentScene = name; if (showLoading && _ls) await _ls.Hide();
            IsLoading = false; EventBus.Publish(new LevelLoadedEvent { LevelName = name });
        }
    }
}
