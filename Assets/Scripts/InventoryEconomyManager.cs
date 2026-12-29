using UnityEngine;

public class InventoryEconomyManager : MonoBehaviour
{
    [Header("Inventory")]
    [SerializeField] private int tomatoes;
    [SerializeField] private int carrots;

    [Header("Shipping")]
    [SerializeField] private int shippedTomatoes;
    [SerializeField] private int shippedCarrots;

    [Header("Prices")]
    [SerializeField] private int tomatoPrice = 10;
    [SerializeField] private int carrotPrice = 15;

    [Header("Money")]
    [SerializeField] private int money;

    public int Tomatoes => tomatoes;
    public int Carrots => carrots;

    public int ShippedTomatoes => shippedTomatoes;
    public int ShippedCarrots => shippedCarrots;

    public int Money => money;

    public int PendingSaleValue =>
        shippedTomatoes * tomatoPrice +
        shippedCarrots * carrotPrice;

    public int PendingInventoryValue =>
    tomatoes * tomatoPrice +
    carrots * carrotPrice;


    private int lastSoldTomatoes;
    private int lastSoldCarrots;
    private int lastEarnings;

    public int LastSoldTomatoes => lastSoldTomatoes;
    public int LastSoldCarrots => lastSoldCarrots;
    public int LastEarnings => lastEarnings;

    public void AddHarvest(int newTomatoes, int newCarrots)
    {
        tomatoes += newTomatoes;
        carrots += newCarrots;
    }

    public void ShipAll()
    {
        shippedTomatoes += tomatoes;
        shippedCarrots += carrots;

        tomatoes = 0;
        carrots = 0;
    }

    public int CompleteDaySales()
    {
        lastSoldTomatoes = shippedTomatoes;
        lastSoldCarrots = shippedCarrots;

        lastEarnings = PendingSaleValue;

        money += lastEarnings;

        shippedTomatoes = 0;
        shippedCarrots = 0;

        Debug.Log("Venta del día: " +
            lastSoldTomatoes + " tomates y " +
            lastSoldCarrots + " zanahorias. Ganancias: " +
            lastEarnings + " monedas.");

        return lastEarnings;
    }
}