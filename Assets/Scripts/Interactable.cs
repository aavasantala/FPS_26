using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    //template
    public string promptMessage;
    public void BaseInteract()
    {
        Interact();
    }

    protected virtual void Interact()
    {

    }
}
