using UnityEngine;

public class CropManager : MonoBehaviour
{
    [Header("Farm Plots")]
    [SerializeField] private CropPlot[] tomatoPlots;
    [SerializeField] private CropPlot[] carrotPlots;

    [Header("Economy")]
    [SerializeField] private InventoryEconomyManager inventoryEconomyManager;

    public void PlantTomatoes()
    {
        PlantCrops(tomatoPlots);
    }

    public void PlantCarrots()
    {
        PlantCrops(carrotPlots);
    }

    private void PlantCrops(CropPlot[] plots)
    {
        foreach (CropPlot plot in plots)
        {
            if (plot != null && !plot.IsPlanted)
                plot.Plant();
        }
    }

    public bool HasUnplantedTomatoes()
    {
        return HasUnplantedPlots(tomatoPlots);
    }

    public bool HasUnplantedCarrots()
    {
        return HasUnplantedPlots(carrotPlots);
    }

    private bool HasUnplantedPlots(CropPlot[] plots)
    {
        foreach (CropPlot plot in plots)
        {
            if (plot != null && !plot.IsPlanted)
                return true;
        }

        return false;
    }

    public void AdvanceAllCrops()
    {
        AdvanceCrops(tomatoPlots);
        AdvanceCrops(carrotPlots);
    }

    private void AdvanceCrops(CropPlot[] plots)
    {
        foreach (CropPlot plot in plots)
        {
            if (plot != null)
                plot.AdvanceDay();
        }
    }

    public int GetMatureTomatoes()
    {
        return CountMature(tomatoPlots);
    }

    public int GetMatureCarrots()
    {
        return CountMature(carrotPlots);
    }

    private int CountMature(CropPlot[] plots)
    {
        int count = 0;

        foreach (CropPlot plot in plots)
        {
            if (plot != null && plot.IsMature)
                count++;
        }

        return count;
    }

    public bool HasMatureCrops()
    {
        return GetMatureTomatoes() > 0 ||
               GetMatureCarrots() > 0;
    }

    public int HarvestAll()
    {
        int tomatoes = HarvestCrops(tomatoPlots);
        int carrots = HarvestCrops(carrotPlots);

        inventoryEconomyManager.AddHarvest(tomatoes, carrots);

        Debug.Log("Cosecha realizada: " +
            tomatoes + " tomates y " +
            carrots + " zanahorias.");

        return tomatoes + carrots;
    }

    private int HarvestCrops(CropPlot[] plots)
    {
        int harvested = 0;

        foreach (CropPlot plot in plots)
        {
            if (plot != null && plot.Harvest())
                harvested++;
        }

        return harvested;
    }

    public string GetCropStatus(CropPlot[] plots, string cropName)
    {
        int planted = 0;
        int growing = 0;
        int mature = 0;
        int daysRemaining = 0;

        foreach (CropPlot plot in plots)
        {
            if (plot == null || !plot.IsPlanted)
                continue;

            planted++;

            if (plot.IsMature)
            {
                mature++;
            }
            else
            {
                growing++;
                daysRemaining = plot.DaysRemaining;
            }
        }

        string status = cropName + "\n\n";
        status += "Plantados: " + planted + "\n";
        status += "En crecimiento: " + growing + "\n";
        status += "Maduros: " + mature + "\n";

        if (growing > 0)
            status += "Días restantes: " + daysRemaining;
        else if (mature > 0)
            status += "Listos para cosechar";

        return status;
    }

    public string GetTomatoStatus()
    {
        return GetCropStatus(tomatoPlots, "TOMATES");
    }

    public string GetCarrotStatus()
    {
        return GetCropStatus(carrotPlots, "ZANAHORIAS");
    }
}
