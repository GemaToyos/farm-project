using UnityEngine;
using UnityEngine.InputSystem;

public class InstructionsController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject instructionsPanel;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerInteraction playerInteraction;

    private void Start()
    {
        instructionsPanel.SetActive(true);

        playerController.SetMovementLocked(true);
        playerInteraction.enabled = false;
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            StartGame();
        }
    }

    private void StartGame()
    {
        instructionsPanel.SetActive(false);

        playerController.SetMovementLocked(false);
        playerInteraction.enabled = true;

        enabled = false;
    }
}