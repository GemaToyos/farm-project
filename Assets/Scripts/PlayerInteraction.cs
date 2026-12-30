
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private TMP_Text interactionPrompt;
    [SerializeField] private FarmMenuController farmMenu;
    [SerializeField] private DayCycleManager dayCycleManager;
    [SerializeField] private ShippingMenuController shippingMenu;
    [SerializeField] private EnergyManager energyManager;

    private InteractableObject nearbyObject;

    private void Start()
    {
        interactionPrompt.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (farmMenu.IsOpen)
            return;

        if (nearbyObject == null)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (nearbyObject.IsSleepPoint)
            {
                dayCycleManager.Sleep();
                nearbyObject = null;
            }
            else if (nearbyObject.OpensFarmMenu)
            {
                farmMenu.OpenMenu();
            }
            else if (nearbyObject.OpensShippingMenu)
            {
                shippingMenu.OpenMenu();
            }
            else
            {
                if (energyManager.TryConsumeEnergy(nearbyObject.EnergyCost))
                {
                    nearbyObject.Interact();
                    nearbyObject = null;
                }
                else
                {
                    Debug.Log("No tienes energía suficiente.");
                }
            }

            interactionPrompt.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        InteractableObject interactable =
            other.GetComponentInParent<InteractableObject>();

        if (interactable != null)
        {
            nearbyObject = interactable;

            interactionPrompt.text =
                "E · " + interactable.InteractionMessage;

            interactionPrompt.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        InteractableObject interactable =
            other.GetComponentInParent<InteractableObject>();

        if (interactable != null && nearbyObject == interactable)
        {
            nearbyObject = null;
            interactionPrompt.gameObject.SetActive(false);
        }
    }
}
