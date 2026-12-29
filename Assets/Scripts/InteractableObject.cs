using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [SerializeField] private string interactionMessage = "Retirar tronco";
    [SerializeField] private bool destroyOnInteract = true;
    [SerializeField] private bool opensFarmMenu = false;
    [SerializeField] private bool isSleepPoint = false;
    [SerializeField] private bool opensShippingMenu = false;

    public string InteractionMessage => interactionMessage;
    public bool OpensFarmMenu => opensFarmMenu;
    public bool IsSleepPoint => isSleepPoint;
    public bool OpensShippingMenu => opensShippingMenu;

    public void Interact()
    {
        if (isSleepPoint)
        {
            Debug.Log("Ir a dormir");
        }
        else if (opensFarmMenu)
        {
            Debug.Log("Abrir menú del huerto");
        }
        else if (destroyOnInteract)
        {
            Destroy(gameObject);
        }
    }
}
