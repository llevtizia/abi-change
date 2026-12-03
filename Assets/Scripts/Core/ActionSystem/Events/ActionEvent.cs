using MoreMountains.Tools;
using UnityEngine;

public enum ActionEventType
{
    SwitchChanged,
    ItemAdded,
    ItemRemoved,
    GameObjectCreated,
    HealthChanged,
    GameObjectStateChanged
}

public struct ActionEvent
{
    public string switchID;
    public ActionEventType type;
    public GameObject gameObject;
    public InventoryItem item;

    public static ActionEvent e;

    public static void Trigger(ActionEventType type, string switchID = null, GameObject gameObject = null, InventoryItem item = null)
    {
        e.type = type;
        e.gameObject = gameObject;
        e.item = item;
        MMEventManager.TriggerEvent(e);
    }
}
