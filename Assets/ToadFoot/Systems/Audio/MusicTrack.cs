using UnityEngine;
namespace ToadFoot.Systems.Audio { [CreateAssetMenu(menuName = "ToadFoot/Audio/Music Track")] public class MusicTrack : ScriptableObject { public AudioClip clip; [Range(0,1)] public float volume = 1; public bool loop = true; } }
