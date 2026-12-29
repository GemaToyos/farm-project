
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class FarmMenuController : MonoBehaviour
{
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private DayCycleManager dayCycleManager;
    [SerializeField] private TMP_Text[] menuOptions;
    [SerializeField] private PlayerController playerController;

    private int selectedOption = 0;
    private bool justOpened;
    public bool IsOpen => menuPanel.activeSelf;

    private void Start(){
        menuPanel.SetActive(false);
        UpdateSelection();
    }

    private void Update(){

        if (justOpened){
            justOpened = false;
            return;
        }

        if (!IsOpen)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.wKey.wasPressedThisFrame ||
            Keyboard.current.upArrowKey.wasPressedThisFrame){
            selectedOption--;
            if (selectedOption < 0)
                selectedOption = menuOptions.Length - 1;

            UpdateSelection();
        }

        if (Keyboard.current.sKey.wasPressedThisFrame ||
            Keyboard.current.downArrowKey.wasPressedThisFrame){

            selectedOption++;
            if (selectedOption >= menuOptions.Length)
                selectedOption = 0;

            UpdateSelection();
        }

        if (Keyboard.current.enterKey.wasPressedThisFrame ||
            Keyboard.current.eKey.wasPressedThisFrame){
            ConfirmSelection();
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame){
            CloseMenu();
        }
    }

    public void OpenMenu(){
        selectedOption = 0;
        menuPanel.SetActive(true);
        playerController.SetMovementLocked(true);
        justOpened = true;
        UpdateSelection();
    }

    public void CloseMenu(){
        menuPanel.SetActive(false);
        playerController.SetMovementLocked(false);
    }

    private void UpdateSelection(){
        for (int i = 0; i < menuOptions.Length; i++){
            menuOptions[i].color =
                i == selectedOption ? Color.yellow : Color.white;
        }
    }

   private void ConfirmSelection()
{
    switch (selectedOption)
    {
        case 0:
            dayCycleManager.RequestFarmPreparation();
            CloseMenu();
            break;

        case 1:
            Debug.Log("Plantar tomates");
            break;

        case 2:
            Debug.Log("Plantar patatas");
            break;

        case 3:
            Debug.Log("Consultar cultivos");
            break;

        case 4:
            CloseMenu();
            break;
    }
}
}
