using UnityEngine;

public class CropPlot : MonoBehaviour
{
    public enum CropType
    {
        Tomato,
        Carrot
    }

    [Header("Crop Settings")]
    [SerializeField] private CropType cropType;

    [Header("Visuals")]
    [SerializeField] private GameObject sprout;
    [SerializeField] private GameObject mature;

    private int growthDays;
    private int daysGrown;

    private bool isPlanted;
    private bool isMature;

    public CropType Type => cropType;
    public bool IsPlanted => isPlanted;
    public bool IsMature => isMature;
    public int GrowthDays => growthDays;

    public int DaysRemaining =>
        isPlanted ? Mathf.Max(0, growthDays - daysGrown) : 0;

    private void Awake()
    {
        growthDays = cropType == CropType.Tomato ? 3 : 5;
        UpdateVisuals();
    }

    public void Plant()
    {
        if (isPlanted)
            return;

        isPlanted = true;
        isMature = false;
        daysGrown = 0;

        UpdateVisuals();

        Debug.Log(cropType + " plantado.");
    }

    public void AdvanceDay()
    {
        if (!isPlanted || isMature)
            return;

        daysGrown++;

        if (daysGrown >= growthDays)
        {
            isMature = true;
            Debug.Log(cropType + " listo para cosechar.");
        }

        UpdateVisuals();
    }

    public bool Harvest()
    {
        if (!isMature)
            return false;

        isPlanted = false;
        isMature = false;
        daysGrown = 0;

        UpdateVisuals();

        Debug.Log(cropType + " cosechado.");

        return true;
    }

    private void UpdateVisuals()
    {
        if (sprout != null)
            sprout.SetActive(isPlanted && !isMature);

        if (mature != null)
            mature.SetActive(isMature);
    }
}
