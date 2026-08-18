using System.Collections.Generic;

public static class ShopInventory
{
    private static readonly HashSet<string> PurchasedItems = new HashSet<string>();
    private static readonly HashSet<string> ConsumedItemsThisLife = new HashSet<string>();
    private static bool _resetConsumablesOnNextLife;

    public static void Purchase(string itemID)
    {
        if (string.IsNullOrEmpty(itemID))
            return;

        PurchasedItems.Add(itemID);
        ConsumedItemsThisLife.Remove(itemID);
    }

    public static bool Has(string itemID)
    {
        return !string.IsNullOrEmpty(itemID)
               && PurchasedItems.Contains(itemID)
               && !ConsumedItemsThisLife.Contains(itemID);
    }

    public static void Consume(string itemID)
    {
        if (!string.IsNullOrEmpty(itemID) && PurchasedItems.Contains(itemID))
            ConsumedItemsThisLife.Add(itemID);
    }

    public static void MarkRespawnResetPending()
    {
        _resetConsumablesOnNextLife = true;
    }

    public static void ApplyRespawnResetIfNeeded()
    {
        if (!_resetConsumablesOnNextLife)
            return;

        ResetConsumablesForLife();
        _resetConsumablesOnNextLife = false;
    }

    public static void ResetConsumablesForLife()
    {
        ConsumedItemsThisLife.Clear();
    }

    public static void Clear()
    {
        PurchasedItems.Clear();
        ConsumedItemsThisLife.Clear();
        _resetConsumablesOnNextLife = false;
    }
}

