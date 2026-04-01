using UnityEngine;

[CreateAssetMenu(menuName = "Items/ItemData", fileName = "NewItemData")]
public class ItemData : ScriptableObject
{
    public string DisplayName;
    public float Weight;
    public Sprite InventorySprite;
}
