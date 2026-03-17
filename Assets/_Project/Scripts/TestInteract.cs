using UnityEngine;
using UnityEngine.UI;

public class TestInteract : WorkStation, IInteractable
{
    public override string _textToInteract => "Use test station";

    public override void Interact()
    {
        Debug.Log("Using");
    }
}
