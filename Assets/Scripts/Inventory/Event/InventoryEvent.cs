using MoreMountains.Tools;

public enum InventoryEventType
{
    Add,
    Changed,
    Equipped,
    Remove
}

public struct InventoryEvent
{
    public InventoryItem inventoryItem;
    public InventoryEventType type;

    static InventoryEvent e;

    public static void Trigger(InventoryItem inventoryItem, InventoryEventType type)
    {
        e.inventoryItem = inventoryItem;
        e.type = type;
        MMEventManager.TriggerEvent(e);
    }
}
