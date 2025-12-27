#if UNITY_EDITOR
using System.Collections.Generic; using ToadFoot.Content;
namespace ToadFoot.Editor.Content
{
    public class ItemImporter : ContentImporter<ItemData>
    {
        protected override string Folder => "Items";
        protected override string[] Required => new[] { "id", "name", "category" };
        protected override void Fill(ItemData a, Dictionary<string, string> row, ImportResult r)
        { a.itemId = Get(row, "id"); a.itemName = Get(row, "name"); a.description = Get(row, "description"); a.category = GetEnum(row, "category", ItemCategory.Material); a.maxStack = GetInt(row, "max_stack", 99); a.value = GetInt(row, "value"); a.canDrop = Get(row, "can_drop", "true").ToLower() == "true"; a.canSell = Get(row, "can_sell", "true").ToLower() == "true"; a.icon = FindSprite(Get(row, "icon"), "Assets/Game/Art/Icons", r); a.worldPrefab = FindPrefab(Get(row, "prefab"), "Assets/Game/Prefabs/Items", r); }
    }
}
#endif
