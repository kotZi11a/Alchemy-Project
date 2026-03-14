using UnityEngine;
using UnityEngine.UI;

public abstract class WorkStation : MonoBehaviour, IInteractable
{
    public abstract Text _textToInteract { get; }
    public abstract void Interact();

}
