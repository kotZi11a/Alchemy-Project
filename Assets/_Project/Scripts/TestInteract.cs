using UnityEngine;
using UnityEngine.UI;

public class TestInteract : MonoBehaviour, IWorkStation, IInteractable
{
    public void Interact(PlayerUnit interactor)
    {
        OpenWorkStationMenu(interactor);
    }

    public void OpenWorkStationMenu(PlayerUnit interactor)
    {
        //Сменить слой управления на другой
        Debug.Log("Opening WorkStation Menu");
    }
}
