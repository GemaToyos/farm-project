using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class FarmMenuController : MonoBehaviour
{
    [Header("Menu")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private TMP_Text[] menuOptions;

    [Header("Crop Status")]
    [SerializeField] private GameObject cropStatusPanel;
    [SerializeField] private TMP_Text tomatoStatusText;
    [SerializeField] private TMP_Text carrotStatusText;

    [Header("Managers")]
    [SerializeField] private DayCycleManager dayCycleManager;
    [SerializeField] private CropManager cropManager;
    [SerializeField] private PlayerController playerController;

    private int selectedOption = 0;
    private bool justOpened;
    private bool showingCropStatus;

    public bool IsOpen => menuPanel.activeSelf || cropStatusPanel.activeSelf;

    private void Start()
    {
        menuPanel.SetActive(false);
        cropStatusPanel.SetActive(false);
        UpdateSelection();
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

        if (showingCropStatus)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame ||
                Keyboard.current.eKey.wasPressedThisFrame ||
                Keyboard.current.enterKey.wasPressedThisFrame)
            {
                CloseCropStatus();
            }

            return;
        }

        if (Keyboard.current.wKey.wasPressedThisFrame ||
            Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            MoveSelection(-1);
        }

        if (Keyboard.current.sKey.wasPressedThisFrame ||
            Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            MoveSelection(1);
        }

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
        selectedOption = FindFirstAvailableOption();

        showingCropStatus = false;
        cropStatusPanel.SetActive(false);
        menuPanel.SetActive(true);

        playerController.SetMovementLocked(true);

        justOpened = true;

        UpdateSelection();
    }

    public void CloseMenu()
    {
        menuPanel.SetActive(false);
        cropStatusPanel.SetActive(false);
        showingCropStatus = false;

        playerController.SetMovementLocked(false);
    }

    private void OpenCropStatus()
    {
        tomatoStatusText.text = cropManager.GetTomatoStatus();
        carrotStatusText.text = cropManager.GetCarrotStatus();

        menuPanel.SetActive(false);
        cropStatusPanel.SetActive(true);

        showingCropStatus = true;
    }

    private void CloseCropStatus()
    {
        cropStatusPanel.SetActive(false);
        showingCropStatus = false;

        menuPanel.SetActive(true);

        UpdateSelection();
    }

    private bool IsOptionAvailable(int option)
    {
        bool farmPrepared = dayCycleManager.IsFarmPrepared;

        switch (option)
        {
            case 0:
                return !farmPrepared;

            case 1:
                return farmPrepared && cropManager.HasUnplantedTomatoes();

            case 2:
                return farmPrepared && cropManager.HasUnplantedCarrots();

            case 3:
                return farmPrepared && cropManager.HasMatureCrops();

            case 4:
                return farmPrepared;

            case 5:
                return true;

            default:
                return false;
        }
    }

    private void MoveSelection(int direction)
    {
        int nextOption = selectedOption;

        for (int i = 0; i < menuOptions.Length; i++)
        {
            nextOption += direction;

            if (nextOption < 0)
                nextOption = menuOptions.Length - 1;

            if (nextOption >= menuOptions.Length)
                nextOption = 0;

            if (IsOptionAvailable(nextOption))
            {
                selectedOption = nextOption;
                UpdateSelection();
                return;
            }
        }
    }

    private int FindFirstAvailableOption()
    {
        for (int i = 0; i < menuOptions.Length; i++)
        {
            if (IsOptionAvailable(i))
                return i;
        }

        return 0;
    }

    private void UpdateSelection()
    {
        for (int i = 0; i < menuOptions.Length; i++)
        {
            if (!IsOptionAvailable(i))
            {
                menuOptions[i].color = Color.gray;
            }
            else if (i == selectedOption)
            {
                menuOptions[i].color = Color.yellow;
            }
            else
            {
                menuOptions[i].color = Color.white;
            }
        }
    }

    private void ConfirmSelection()
    {
        if (!IsOptionAvailable(selectedOption))
            return;

        switch (selectedOption)
        {
            case 0:
                dayCycleManager.RequestFarmPreparation();
                CloseMenu();
                break;

            case 1:
                cropManager.PlantTomatoes();
                CloseMenu();
                break;

            case 2:
                cropManager.PlantCarrots();
                CloseMenu();
                break;

            case 3:
                cropManager.HarvestAll();
                CloseMenu();
                break;

            case 4:
                OpenCropStatus();
                break;

            case 5:
                CloseMenu();
                break;
        }
    }
}
