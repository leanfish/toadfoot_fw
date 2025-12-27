using UnityEngine;
namespace ToadFoot.Content
{
    public enum EnemyType { Melee, Ranged, Boss }
    [CreateAssetMenu(menuName = "ToadFoot/Content/Enemy")]
    public class EnemyData : ScriptableObject { public string enemyId, enemyName; [TextArea] public string description; public Sprite icon; public EnemyType type; public int health=100, damage=10, xpReward=10; public float speed=3; public GameObject prefab; public string lootTableId; }
}
