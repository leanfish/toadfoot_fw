using UnityEngine; using ToadFoot.Systems.Audio;
namespace ToadFoot.Content
{
    public enum WeaponType { Melee, Ranged }
    [CreateAssetMenu(menuName = "ToadFoot/Content/Weapon")]
    public class WeaponData : ScriptableObject { public string weaponId, weaponName; [TextArea] public string description; public Sprite icon; public WeaponType type; public float damage, fireRate, range; public int clipSize; public GameObject projectile; public SoundEvent sfxFire, sfxReload; }
}
