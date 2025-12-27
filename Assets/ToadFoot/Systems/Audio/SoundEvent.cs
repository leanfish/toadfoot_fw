using UnityEngine; using UnityEngine.Audio;
namespace ToadFoot.Systems.Audio
{
    [CreateAssetMenu(menuName = "ToadFoot/Audio/Sound Event")]
    public class SoundEvent : ScriptableObject
    {
        public AudioClip[] clips; [Range(0,1)] public float volume = 1; [Range(0.1f,3)] public float pitchMin = 1, pitchMax = 1;
        public AudioMixerGroup mixer; public bool is3D; public float minDist = 1, maxDist = 50;
        public AudioClip GetClip() => clips?.Length > 0 ? clips[Random.Range(0, clips.Length)] : null;
        public float GetPitch() => Random.Range(pitchMin, pitchMax);
    }
}
