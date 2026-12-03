using MoreMountains.Tools;
using UnityEngine;

public enum ItemEventType
{
    Picked
}

public struct ItemEvent
{
    public ItemData itemData;
    public ItemEventType type;

    static ItemEvent e;

    public static void Trigger(ItemData itemData, ItemEventType type)
    {
        e.itemData = itemData;
        e.type = type;
        MMEventManager.TriggerEvent(e);
    }
}