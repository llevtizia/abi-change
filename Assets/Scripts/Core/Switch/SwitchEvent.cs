using MoreMountains.Tools;
using UnityEngine;

public enum SwitchEventType
{
    BooleanSet,
    CounterSet,
    CounterIncrease,
    CounterDecrease,
    CounterIncreaseBy,
    CounterDecreaseBy
}

public struct SwitchEvent
{
    public SwitchEventType type;
    public SwitchBooleanState state;
    public int newCounter;
    public string switchID;

    static SwitchEvent e;

    public static void TriggerBooleanSet(string switchID, SwitchBooleanState newState)
    {
        e.type = SwitchEventType.BooleanSet;
        e.switchID = switchID;
        e.state = newState;
        e.newCounter = 0;
        MMEventManager.TriggerEvent(e);
    }

    public static void TriggerCounterSet(string switchID, int newCounter)
    {
        e.type = SwitchEventType.CounterSet;
        e.switchID = switchID;
        e.state = SwitchBooleanState.Off;
        e.newCounter = newCounter;
        MMEventManager.TriggerEvent(e);
    }

    public static void TriggerCounterIncrease(string switchID)
    {
        e.type = SwitchEventType.CounterIncrease;
        e.switchID = switchID;
        e.state = SwitchBooleanState.On;
        e.newCounter = 0;
        MMEventManager.TriggerEvent(e);
    }

    public static void TriggerCounterDecrease(string switchID)
    {
        e.type = SwitchEventType.CounterDecrease;
        e.switchID = switchID;
        e.state = SwitchBooleanState.Off;
        e.newCounter = 0;
        MMEventManager.TriggerEvent(e);
    }

    public static void TriggerCounterIncreaseBy(string switchID, int amount)
    {
        e.type = SwitchEventType.CounterIncreaseBy;
        e.switchID = switchID;
        e.state = SwitchBooleanState.On;
        e.newCounter = amount;
        MMEventManager.TriggerEvent(e);
    }

    public static void TriggerCounterDecreaseBy(string switchID, int amount)
    {
        e.type = SwitchEventType.CounterDecreaseBy;
        e.switchID = switchID;
        e.state = SwitchBooleanState.Off;
        e.newCounter = amount;
        MMEventManager.TriggerEvent(e);
    }
}
