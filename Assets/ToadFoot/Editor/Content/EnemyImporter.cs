#if UNITY_EDITOR
using System.Collections.Generic; using ToadFoot.Content;
namespace ToadFoot.Editor.Content
{
    public class EnemyImporter : ContentImporter<EnemyData>
    {
        protected override string Folder => "Enemies";
        protected override string[] Required => new[] { "id", "name", "health" };
        protected override void Fill(EnemyData a, Dictionary<string, string> row, ImportResult r)
        { a.enemyId = Get(row, "id"); a.enemyName = Get(row, "name"); a.description = Get(row, "description"); a.type = GetEnum(row, "type", EnemyType.Melee); a.health = GetInt(row, "health", 100); a.damage = GetInt(row, "damage", 10); a.speed = GetFloat(row, "speed", 3); a.xpReward = GetInt(row, "xp_reward", 10); a.lootTableId = Get(row, "loot_table"); a.icon = FindSprite(Get(row, "icon"), "Assets/Game/Art/Icons", r); a.prefab = FindPrefab(Get(row, "prefab"), "Assets/Game/Prefabs/Enemies", r); }
    }
}
#endif
