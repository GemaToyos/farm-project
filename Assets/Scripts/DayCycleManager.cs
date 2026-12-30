using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

public class DayCycleManager : MonoBehaviour
{
    [Header("Farm")]
    [SerializeField] private GameObject abandonedFarm;
    [SerializeField] private GameObject preparedFarm;

    [Header("Calendar")]
    [SerializeField] private TMP_Text calendarText;

    [Header("Crops")]
    [SerializeField] private CropManager cropManager;

    [Header("Economy")]
    [SerializeField] private InventoryEconomyManager inventoryManager;
    [SerializeField] private TMP_Text moneyText;

    [Header("Day Summary")]
    [SerializeField] private GameObject daySummaryPanel;
    [SerializeField] private CanvasGroup summaryCanvasGroup;
    [SerializeField] private TMP_Text dateText;
    [SerializeField] private TMP_Text tomatoesSoldText;
    [SerializeField] private TMP_Text carrotsSoldText;
    [SerializeField] private TMP_Text earningsText;
    [SerializeField] private TMP_Text totalMoneyText;
    [SerializeField] private TMP_Text continueText;

    [Header("Transition")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private float fadeDuration = 1f;

    [Header("HUD")]
    [SerializeField] private GameObject hudPanel;

    [Header("Energy")]
    [SerializeField] private EnergyManager energyManager;

    private const int maxDay = 30;

    private int currentDay = 1;
    private string currentSeason = "Primavera";
    private bool farmPreparationPending = false;
    private bool waitingForContinue = false;

    public int CurrentDay => currentDay;
    public string CurrentSeason => currentSeason;
    public bool IsFarmPrepared => preparedFarm.activeSelf;

    private void Start()
    {
        daySummaryPanel.SetActive(false);

        UpdateCalendar();
        UpdateMoney();
    }

    private void Update()
    {
        if (!waitingForContinue || Keyboard.current == null)
            return;

        if (Keyboard.current.enterKey.wasPressedThisFrame &&
            currentDay < maxDay)
        {
            StartCoroutine(ContinueToNextDay());
        }
    }

    public void RequestFarmPreparation()
    {
        if (farmPreparationPending || preparedFarm.activeSelf)
            return;

        farmPreparationPending = true;
        Debug.Log("El huerto estará preparado mañana.");
    }

    public void Sleep()
    {
        if (waitingForContinue)
            return;

        playerController.SetMovementLocked(true);

        inventoryManager.CompleteDaySales();
        UpdateMoney();

        UpdateDaySummary();

        hudPanel.SetActive(false);

        StartCoroutine(ShowDaySummary());
    }

        private void UpdateDaySummary()
        {
            dateText.text = currentSeason + " · Día " + currentDay;

            tomatoesSoldText.text =
                "Tomates vendidos: " + inventoryManager.LastSoldTomatoes;

            carrotsSoldText.text =
                "Zanahorias vendidas: " + inventoryManager.LastSoldCarrots;

            earningsText.text =
                "Ganancias: " + inventoryManager.LastEarnings + " monedas";

            totalMoneyText.text =
                "Dinero total: " + inventoryManager.Money + " monedas";

            if (currentDay >= maxDay)
            {
                    continueText.text =
                    "¡ENHORABUENA! Has completado Harvestbound.\n\n" +
                    "Has conseguido ganar " +
                    inventoryManager.Money +
                    " monedas.";
            }
            else
            {
                continueText.text = "Pulsa ENTER para continuar";
            }
        }

    private IEnumerator ShowDaySummary()
    {
        daySummaryPanel.SetActive(true);
        summaryCanvasGroup.alpha = 0f;

        yield return Fade(0f, 1f);

        waitingForContinue = true;
    }

    private IEnumerator ContinueToNextDay()
    {
        waitingForContinue = false;

        yield return Fade(1f, 0f);

        daySummaryPanel.SetActive(false);

        if (currentDay >= maxDay)
        {
            Debug.Log("Has llegado al último día de primavera.");
            playerController.SetMovementLocked(false);
            yield break;
        }

        currentDay++;

        Debug.Log("Comienza el día " + currentDay);

        if (farmPreparationPending)
        {
            abandonedFarm.SetActive(false);
            preparedFarm.SetActive(true);

            farmPreparationPending = false;

            Debug.Log("¡El huerto ya está preparado!");
        }

        if (preparedFarm.activeSelf)
        {
            cropManager.AdvanceAllCrops();
        }

        UpdateCalendar();

        
        UpdateMoney();

        hudPanel.SetActive(true);

        energyManager.RestoreEnergy();

        playerController.SetMovementLocked(false);
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            summaryCanvasGroup.alpha =
                Mathf.Lerp(startAlpha, endAlpha,
                elapsed / fadeDuration);

            yield return null;
        }

        summaryCanvasGroup.alpha = endAlpha;
    }

    private void UpdateCalendar()
    {
        if (calendarText != null)
        {
            calendarText.text =
                currentSeason + " · Día " + currentDay;
        }
    }

    private void UpdateMoney()
    {
        if (moneyText != null)
        {
            moneyText.text =
                inventoryManager.Money + " monedas";
        }
    }
}