using MoreMountains.Tools;
using UnityEngine;

public enum LevelEventType { Start, Completed, Failed, End }

public struct LevelEvent
{
    public LevelEventType type;

    static LevelEvent e;

    public static void Trigger(LevelEventType type)
    {
        e.type = type;
        MMEventManager.TriggerEvent(e);
    }
}
