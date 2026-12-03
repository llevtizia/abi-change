using System;
using MoreMountains.Tools;
using NUnit.Framework;
using UnityEngine;

public enum SwitchType
{
    Boolean,
    Counter
}

public enum SwitchBooleanState
{
    On,
    Off
}

public enum SwitchCounterOperator
{
    Equal,
    NotEqual,
    GreaterThan,
    GreaterEqual,
    LessThan,
    LessEqual
}

[Serializable]
public class Switch
{
    [field: SerializeField]
    public string ID { get; private set; }

    [field: SerializeField]
    public SwitchType Type { get; private set; }

    public bool IsOn { get; private set; }
    public int Counter { get; private set; }

    public Switch(string id, SwitchType type)
    {
        ID = id;
        Type = type;
    }
    public bool Compare(SwitchBooleanState state)
    {
        if (Type != SwitchType.Boolean)
        {
            Debug.LogWarning("Switch " + ID + " is not a boolean switch");
            return false;
        }

        return state == SwitchBooleanState.On == IsOn;
    }

    public bool Compare(SwitchCounterOperator op, int value)
    {
        if (Type != SwitchType.Counter)
        {
            Debug.LogWarning("Switch " + ID + " is not a counter switch");
            return false;
        }

        switch (op)
        {
            case SwitchCounterOperator.Equal:
                return Counter == value;
            case SwitchCounterOperator.NotEqual:
                return Counter != value;
            case SwitchCounterOperator.GreaterThan:
                return Counter > value;
            case SwitchCounterOperator.GreaterEqual:
                return Counter >= value;
            case SwitchCounterOperator.LessThan:
                return Counter < value;
            case SwitchCounterOperator.LessEqual:
                return Counter <= value;
            default:
                return false;
        }
    }

    public void HandleEvent(SwitchEvent e)
    {
        if (e.switchID != ID) return;

        if (e.type == SwitchEventType.BooleanSet && Type != SwitchType.Boolean)
        {
            Debug.LogWarning("Switch " + ID + " is not a boolean switch");
            return;
        }

        if (e.type != SwitchEventType.BooleanSet && Type == SwitchType.Boolean)
        {
            Debug.LogWarning("Switch " + ID + " is not a counter switch");
            return;
        }

        switch (e.type)
        {
            case SwitchEventType.CounterSet:
                Counter = e.newCounter;
                break;
            case SwitchEventType.BooleanSet:
                IsOn = e.state == SwitchBooleanState.On;
                break;
            case SwitchEventType.CounterIncrease:
                Counter++;
                break;
            case SwitchEventType.CounterDecrease:
                Counter--;
                break;
            case SwitchEventType.CounterIncreaseBy:
                Counter += e.newCounter;
                break;
            case SwitchEventType.CounterDecreaseBy:
                Counter -= e.newCounter;
                break;
        }

        IsOn = e.state == SwitchBooleanState.On;
    }

    public override string ToString()
    {
        return Type == SwitchType.Boolean ? IsOn.ToString() : Counter.ToString();
    }
}
