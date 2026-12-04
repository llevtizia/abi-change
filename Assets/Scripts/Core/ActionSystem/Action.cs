using System;
using UnityEngine;
using Object = UnityEngine.Object;

public enum ActionType
{
    Switch,
    AddItem,
    RemoveItem,
    CreateGameObject,
    Heal,
    Damage,
    ToggleGameObject,
    TurnOnGameObject,
    TurnOffGameObject,
    Win,
    Lose

}

[Serializable]
public class Action : IDamager
{
    public ActionType type;

    //Switch
    public string switchID;
    public SwitchEventType switchEventType;
    public SwitchBooleanState booleanState;
    public int counterState;

    //AddItem
    //RemoveItem
    [SerializeReference]
    public ItemData itemData;
    public int quantity = 1;

    //CreateGameObject
    [SerializeReference]
    public GameObject prefab;
    [SerializeReference]
    public Transform positionReference;

    //Heal
    //Damage
    public int amount;

    //TurnOnGameObject
    //TurnOffGameObject
    public GameObject gameObject;

    public int Damage => amount;
    public bool IsPlayer => false;

    public void Execute()
    {
        Health health;

        switch (type)
        {
            case ActionType.Switch:
                switch (switchEventType)
                {
                    case SwitchEventType.BooleanSet:
                        SwitchEvent.TriggerBooleanSet(switchID, booleanState);
                        break;
                    case SwitchEventType.CounterSet:
                        SwitchEvent.TriggerCounterSet(switchID, counterState);
                        break;
                    case SwitchEventType.CounterIncrease:
                        SwitchEvent.TriggerCounterIncrease(switchID);
                        break;
                    case SwitchEventType.CounterDecrease:
                        SwitchEvent.TriggerCounterDecrease(switchID);
                        break;
                    case SwitchEventType.CounterIncreaseBy:
                        SwitchEvent.TriggerCounterIncreaseBy(switchID, counterState);
                        break;
                    case SwitchEventType.CounterDecreaseBy:
                        SwitchEvent.TriggerCounterDecreaseBy(switchID, counterState);
                        break;
                }

                ActionEvent.Trigger(ActionEventType.SwitchChanged, switchID: switchID);
                break;
            case ActionType.AddItem:
                var item = InventoryManager.Instance.AddItem(itemData, quantity);
                ActionEvent.Trigger(ActionEventType.ItemAdded, item: item);
                break;
            case ActionType.RemoveItem:
                var remItem = InventoryManager.Instance.RemoveItem(itemData, quantity);
                ActionEvent.Trigger(ActionEventType.ItemRemoved, item: remItem);
                break;
            case ActionType.CreateGameObject:
                var obj = Object.Instantiate(prefab, positionReference.position, positionReference.rotation);
                ActionEvent.Trigger(ActionEventType.GameObjectCreated, gameObject: obj);
                break;
            case ActionType.Damage:
                if (PlayerController.Instance.TryGetComponent(out health))
                    health.TakeDamage(this);
                break;
            case ActionType.Heal:
                if (PlayerController.Instance.TryGetComponent(out health))
                    health.Heal(5);
                if (StepTracker.Instance != null) StepTracker.Instance.Heal();   // la stamina sono i passi: la barra risale
                break;
            case ActionType.ToggleGameObject:
                gameObject.SetActive(!gameObject.activeSelf);
                ActionEvent.Trigger(ActionEventType.GameObjectStateChanged, gameObject: gameObject);
                break;
            case ActionType.TurnOnGameObject:
                gameObject.SetActive(true);
                ActionEvent.Trigger(ActionEventType.GameObjectStateChanged, gameObject: gameObject);
                break;
            case ActionType.TurnOffGameObject:
                gameObject.SetActive(false);
                ActionEvent.Trigger(ActionEventType.GameObjectStateChanged, gameObject: gameObject);
                break;
            case ActionType.Win:
                LevelLogic.Instance.WinLevel();
                break;
            case ActionType.Lose:
                LevelLogic.Instance.LoseLevel();
                break;
        }
    }
}
