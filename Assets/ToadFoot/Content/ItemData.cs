using UnityEngine;
namespace ToadFoot.Content
{
    public enum ItemCategory { Consumable, Equipment, KeyItem, Material }
    [CreateAssetMenu(menuName = "ToadFoot/Content/Item")]
    public class ItemData : ScriptableObject { public string itemId, itemName; [TextArea] public string description; public Sprite icon; public ItemCategory category; public int maxStack=99, value; public bool canDrop=true, canSell=true; public GameObject worldPrefab; }
}
