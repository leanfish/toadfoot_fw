using System.Collections; using System.Collections.Generic; using UnityEngine; using UnityEngine.Audio; using ToadFoot.Core;
namespace ToadFoot.Systems.Audio
{
    public class AudioManager : MonoBehaviour, IService
    {
        [SerializeField] AudioMixer _mix; [SerializeField] AudioMixerGroup _sfx; [SerializeField] AudioSource _mA, _mB; [SerializeField] float _xf = 1; [SerializeField] int _pool = 20;
        Queue<AudioSource> _p = new(); AudioSource _active;
        public void Initialize() { var c = new GameObject("SFX").transform; c.SetParent(transform); for (int i = 0; i < _pool; i++) { var s = new GameObject($"S{i}").AddComponent<AudioSource>(); s.transform.SetParent(c); s.playOnAwake = false; s.outputAudioMixerGroup = _sfx; _p.Enqueue(s); } _active = _mA; TFLog.Info(TFLog.Category.Audio, "AudioManager ready"); }
        public void PlaySFX(SoundEvent snd, Vector3? pos = null) { if (snd == null || _p.Count == 0) return; var s = _p.Dequeue(); s.clip = snd.GetClip(); s.volume = snd.volume; s.pitch = snd.GetPitch(); s.spatialBlend = snd.is3D ? 1 : 0; if (pos.HasValue) s.transform.position = pos.Value; s.outputAudioMixerGroup = snd.mixer ?? _sfx; s.Play(); StartCoroutine(Ret(s, s.clip.length + 0.1f)); }
        IEnumerator Ret(AudioSource s, float d) { yield return new WaitForSeconds(d); s.Stop(); s.clip = null; _p.Enqueue(s); }
        public void PlayMusic(MusicTrack t, bool instant = false) { if (t == null) return; if (instant || !_active.isPlaying) { _active.clip = t.clip; _active.volume = t.volume; _active.loop = t.loop; _active.Play(); } else StartCoroutine(XFade(t)); }
        IEnumerator XFade(MusicTrack t) { var o = _active; var n = _active == _mA ? _mB : _mA; n.clip = t.clip; n.volume = 0; n.loop = t.loop; n.Play(); float e = 0; while (e < _xf) { e += Time.unscaledDeltaTime; o.volume = Mathf.Lerp(o.volume, 0, e / _xf); n.volume = Mathf.Lerp(0, t.volume, e / _xf); yield return null; } o.Stop(); _active = n; }
        public void SetVol(string p, float v) => _mix?.SetFloat(p, v > 0 ? 20 * Mathf.Log10(v) : -80);
    }
}
