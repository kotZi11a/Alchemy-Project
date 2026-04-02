using UnityEngine;

public class Item : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData data;
    [SerializeField] private int count = 1;

    public ItemData Data => data;

    public virtual Sprite InventorySprite => data != null ? data.InventorySprite : null;

    public void Interact(PlayerUnit interactor)
    {
        interactor.Inventory.AddToPouch(this);
    }

    public void SetData(ItemData newData) => data = newData;
}
