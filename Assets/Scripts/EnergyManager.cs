using UnityEngine;
using TMPro;

public class EnergyManager : MonoBehaviour
{
    [Header("Energy")]
    [SerializeField] private int maxEnergy = 100;
    [SerializeField] private int currentEnergy = 100;
    [SerializeField] private TMP_Text energyText;

    [Header("Day Cycle")]
    [SerializeField] private DayCycleManager dayCycleManager;

    public int CurrentEnergy => currentEnergy;
    public int MaxEnergy => maxEnergy;

    private void Start()
    {
        currentEnergy = maxEnergy;
        UpdateHUD();
    }

    public bool TryConsumeEnergy(int amount)
    {
        if (currentEnergy < amount)
            return false;

        currentEnergy -= amount;
        UpdateHUD();

        if (currentEnergy <= 0)
        {
            dayCycleManager.Sleep();
        }

        return true;
    }

    public void RestoreEnergy()
    {
        currentEnergy = maxEnergy;
        UpdateHUD();
    }

    private void UpdateHUD()
    {
        if (energyText != null)
        {
            energyText.text = "Energía: " +
                currentEnergy + "/" + maxEnergy;
        }
    }
}