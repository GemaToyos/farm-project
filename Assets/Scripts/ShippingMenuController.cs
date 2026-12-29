using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ShippingMenuController : MonoBehaviour
{
    [Header("Menu")]
    [SerializeField] private GameObject shippingPanel;
    [SerializeField] private TMP_Text tomatoText;
    [SerializeField] private TMP_Text carrotText;
    [SerializeField] private TMP_Text valueText;
    [SerializeField] private TMP_Text sellAllText;

    [Header("Managers")]
    [SerializeField] private InventoryEconomyManager inventoryManager;
    [SerializeField] private PlayerController playerController;

   
    private bool justOpened;

    public bool IsOpen => shippingPanel.activeSelf;

    private void Start()
    {
        shippingPanel.SetActive(false);
    }

    private void Update()
    {
        if (!IsOpen)
            return;

        if (justOpened)
        {
            justOpened = false;
            return;
        }

        if (Keyboard.current == null)
            return;


        if (Keyboard.current.enterKey.wasPressedThisFrame ||
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            ConfirmSelection();
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseMenu();
        }
    }

    public void OpenMenu()
    {

        UpdateInventoryText();

        shippingPanel.SetActive(true);
        playerController.SetMovementLocked(true);

        justOpened = true;
        UpdateSelection();
    }

    public void CloseMenu()
    {
        shippingPanel.SetActive(false);
        playerController.SetMovementLocked(false);
    }

    private void UpdateInventoryText()
    {
        tomatoText.text = "Tomates: " + inventoryManager.Tomatoes;
        carrotText.text = "Zanahorias: " + inventoryManager.Carrots;

        if (!HasProducts())
        {
            valueText.text = "No tienes productos para enviar";
        }
        else
        {
            valueText.text = "Valor de los productos: " +
                inventoryManager.PendingInventoryValue + " monedas";
        }
    }

    private bool HasProducts()
    {
        return inventoryManager.Tomatoes > 0 ||
            inventoryManager.Carrots > 0;
    }

    private void UpdateSelection()
    {
        if (!HasProducts())
        {
            sellAllText.color = Color.gray;
            return;
        }

        sellAllText.color = Color.yellow;
    }

    private void ConfirmSelection()
    {
        if (!HasProducts())
            return;

        inventoryManager.ShipAll();
        UpdateInventoryText();
        UpdateSelection();
    }
}