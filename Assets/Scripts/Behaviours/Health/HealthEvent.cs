using MoreMountains.Tools;
using UnityEngine;

public enum HealthEventType
{
    Damage,
    Heal,
    Death
}

public struct HealthEvent
{
    public HealthEventType type;
    public float amount;

    public Health target;
    public IDamager source;

    static HealthEvent e;

    public static void Trigger(HealthEventType type, float amount, Health target, IDamager source)
    {
        e.type = type;
        e.amount = amount;
        e.target = target;
        e.source = source;
        MMEventManager.TriggerEvent(e);
    }
}
