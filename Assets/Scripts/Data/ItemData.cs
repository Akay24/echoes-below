using UnityEngine;
using EchoesBelow.Core;

namespace EchoesBelow.Data
{
    [CreateAssetMenu(fileName = "NewItem", menuName = "Echoes Below/Item Data")]
    public class ItemData : ScriptableObject
    {
        public string itemId;
        public string displayName;
        public ItemCategory category;
        [TextArea(2, 5)] public string description;
        public int salvageValue = 100;
        public bool isKeyItem;
        public Sprite icon;

        public static ItemData CreateRuntime(string id, string name, ItemCategory cat, string desc, int value = 100, bool keyItem = false)
        {
            var data = CreateInstance<ItemData>();
            data.itemId = id;
            data.displayName = name;
            data.category = cat;
            data.description = desc;
            data.salvageValue = value;
            data.isKeyItem = keyItem;
            return data;
        }
    }
}
