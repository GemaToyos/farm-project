using UnityEngine;

public class DayCycleManager : MonoBehaviour
{
    [Header("Farm")]
    [SerializeField] private GameObject abandonedFarm;
    [SerializeField] private GameObject preparedFarm;

    private int currentDay = 1;
    private bool farmPreparationPending = false;

    public int CurrentDay => currentDay;

    public void RequestFarmPreparation()
    {
        if (farmPreparationPending || preparedFarm.activeSelf)
            return;

        farmPreparationPending = true;
        Debug.Log("El huerto estará preparado mañana.");
    }

    public void Sleep()
    {
        currentDay++;

        Debug.Log("Comienza el día " + currentDay);

        if (farmPreparationPending)
        {
            abandonedFarm.SetActive(false);
            preparedFarm.SetActive(true);

            farmPreparationPending = false;

            Debug.Log("¡El huerto ya está preparado!");
        }
    }
}
