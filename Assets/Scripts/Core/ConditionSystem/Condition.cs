using System;
using System.Collections.Generic;
using System.Linq;
using MoreMountains.Tools;
using UnityEngine;

public enum ConditionType
{
    And,
    Or,
    Switch,
    ItemInInventory,
    GameObjectDestroyed
}

public enum ConditionOperator
{
    IsOn,
    IsOff
}

[Serializable]
public class Condition
{
    public ConditionType type;

    //AND/OR
    [SerializeReference]
    public Condition[] conditions;

    //SWITCH
    public string switchID;
    public SwitchType switchType;
    public SwitchBooleanState switchState;
    public SwitchCounterOperator counterOperator;
    public int counterArgument;

    //OBJECT IN INVENTORY
    public ItemData itemData;
    public int amount;

    //GAMEOBJECT DESTROYED
    [SerializeReference]
    public GameObject gameObjectToCheck;

    public bool Evaluate()
    {
        switch (type)
        {
            case ConditionType.And:
                return EvaluateAnd();
            case ConditionType.Or:
                return EvaluateOr();
            case ConditionType.Switch:
                return EvaluateSwitch();
            case ConditionType.ItemInInventory:
                return EvaluateObjectInInventory();
            case ConditionType.GameObjectDestroyed:
                return EvaluateGameObjectDestroyed();
        }
        return false;
    }

    bool EvaluateAnd()
    {
        foreach (Condition condition in conditions)
        {
            if (!condition.Evaluate())
            {
                return false;
            }
        }
        return true;
    }

    bool EvaluateOr()
    {
        foreach (Condition condition in conditions)
        {
            if (condition.Evaluate())
            {
                return true;
            }
        }
        return false;
    }

    bool EvaluateSwitch()
    {
        var gameSwitch = LevelManager.Instance.GetSwitch(switchID);

        if (gameSwitch == null)
        {
            Debug.LogWarning("Switch " + switchID + " not found");
            return false;
        }

        if (gameSwitch.Type != switchType)
        {
            Debug.LogWarning("Switch " + switchID + " is not a " + switchType + " switch");
            return false;
        }

        switch (gameSwitch.Type)
        {
            case SwitchType.Counter:
                return gameSwitch.Compare(counterOperator, counterArgument);
            case SwitchType.Boolean:
                return gameSwitch.Compare(switchState);
        }


        Debug.LogWarning("Switch " + switchID + " undefined switch type");
        return false;
    }

    bool EvaluateObjectInInventory()
    {
        if (itemData == null) return false;

        var inventoryItem = InventoryManager.Instance.Items.FirstOrDefault(i => i.ItemData == itemData);

        if (inventoryItem == null)
            return false;

        return !itemData.Stackable || inventoryItem.Quantity >= amount;
    }

    bool EvaluateGameObjectDestroyed()
    {
        return gameObjectToCheck == null;
    }
}


