#if UNITY_EDITOR
using System.Collections.Generic; using ToadFoot.Content;
namespace ToadFoot.Editor.Content
{
    public class WeaponImporter : ContentImporter<WeaponData>
    {
        protected override string Folder => "Weapons";
        protected override string[] Required => new[] { "id", "name", "type", "damage" };
        protected override void Fill(WeaponData a, Dictionary<string, string> row, ImportResult r)
        { a.weaponId = Get(row, "id"); a.weaponName = Get(row, "name"); a.description = Get(row, "description"); a.type = GetEnum(row, "type", WeaponType.Melee); a.damage = GetFloat(row, "damage"); a.fireRate = GetFloat(row, "fire_rate", 1); a.range = GetFloat(row, "range", 1); a.clipSize = GetInt(row, "clip_size"); a.icon = FindSprite(Get(row, "icon"), "Assets/Game/Art/Icons", r); a.projectile = FindPrefab(Get(row, "projectile_prefab"), "Assets/Game/Prefabs/Projectiles", r); }
    }
}
#endif
