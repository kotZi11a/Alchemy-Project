using UnityEngine;

public class TestIInventory : Item, IInteractable
{
    public void Interact(PlayerUnit interactor)
    {
        throw new System.NotImplementedException();
    }
}
