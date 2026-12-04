using System;
using System.Collections.Generic;
using System.Linq;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.Events;

public class InventoryManager : MMSingleton<InventoryManager>, MMEventListener<LevelEvent>
{
    // Oggetti "Persistent" (es. le monete) che passano al livello successivo.
    // Vengono salvati quando il livello e' vinto e rimessi nell'inventario all'inizio del livello dopo.
    // Se ricominci un livello riparti con quello che avevi all'inizio di quel livello.
    static readonly List<(ItemData item, int quantity)> _carried = new List<(ItemData, int)>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetCarried() => _carried.Clear();

    // per ricominciare da zero (es. tornando al menu)
    public static void ClearCarriedItems() => _carried.Clear();

    [SerializeField] List<InventoryItem> _items = new List<InventoryItem>();
    public List<InventoryItem> Items => _items;

    public InventoryItem EquippedItem { get; protected set; }

    Dictionary<ItemData, InventoryItem> _itemsDictionary = new Dictionary<ItemData, InventoryItem>();

    protected override void Awake()
    {
        base.Awake();
        if (_instance != this) return;

        foreach (InventoryItem item in _items)
        {
            _itemsDictionary.Add(item.ItemData, item);
        }

        foreach (var (itemData, quantity) in _carried)
        {
            if (itemData == null) continue;
            if (_itemsDictionary.TryGetValue(itemData, out var existing))
            {
                if (itemData.Stackable) existing.AddQuantitySilently(quantity);
                continue;
            }
            var restored = new InventoryItem(itemData, itemData.Stackable ? quantity : 1);
            _items.Add(restored);
            _itemsDictionary.Add(itemData, restored);
        }
    }

    void OnEnable() => this.MMEventStartListening<LevelEvent>();
    void OnDisable() => this.MMEventStopListening<LevelEvent>();

    public void OnMMEvent(LevelEvent e)
    {
        if (e.type != LevelEventType.Completed) return;
        _carried.Clear();
        foreach (var item in _items)
            if (item.ItemData != null && item.ItemData.Persistent && item.Quantity > 0)
                _carried.Add((item.ItemData, item.Quantity));
    }

    // Quantita' di un oggetto nell'inventario (0 se non c'e')
    public int CountOf(ItemData itemData) =>
        itemData != null && _itemsDictionary.TryGetValue(itemData, out var item) ? item.Quantity : 0;

    void Start()
    {
        foreach (InventoryItem item in _items)
        {
            item.Pickup();
        }

        SetEquippedItem(_items.FirstOrDefault(i => i.ItemData.Equippable));
    }

    void OnDestroy()
    {
        InventoryChest.previousItems = _items.Where(i => i.ItemData.Persistent).ToList();

        if (EquippedItem != null) EquippedItem.ItemData.Unequip();

        foreach (InventoryItem item in _items)
        {
            item.Drop();
        }
    }

    public void AddItem(ItemData item)
    {
        AddItem(item, 1);
    }

    // notify = false: non mostra la finestra "oggetto ottenuto" (usato per le monete)
    public InventoryItem AddItem(ItemData item, int quantity, bool notify = true)
    {
        if (item == null)
        {
            Debug.LogError("Item is null");
            return null;
        }

        if (!item.Stackable && quantity > 1)
        {
            Debug.LogError("Item is not stackable but trying to add more than 1");
        }

        if (item.Stackable && quantity < 1)
        {
            Debug.LogError("Trying to add non positive amount of " + item.name);
            if (_itemsDictionary.TryGetValue(item, out var value))
                return value;

            return null;
        }

        if (_itemsDictionary.ContainsKey(item))
        {
            if (item.Stackable) _itemsDictionary[item].Quantity += quantity;
            return _itemsDictionary[item];
        }

        InventoryItem newItem = new InventoryItem()
        {
            ItemData = item,
            Quantity = item.Stackable ? quantity : 1
        };

        _items.Add(newItem);
        _itemsDictionary.Add(item, newItem);
        newItem.Pickup();

        if (notify) InventoryEvent.Trigger(newItem, InventoryEventType.Add);

        return newItem;
    }

    public InventoryItem RemoveItem(ItemData itemData, int quantity = 1)
    {
        var inv = _items.FirstOrDefault(i => i.ItemData == itemData);

        if (inv == null)
        {
            Debug.LogError("Item not in inventory");
            return null;
        }

        return RemoveItem(inv, quantity);
    }

    public InventoryItem RemoveItem(InventoryItem item, int quantity = 1)
    {
        if (item == null)
        {
            Debug.LogError("Item is null");
            return null;
        }

        var remItem = new InventoryItem()
        {
            ItemData = item.ItemData,
            Quantity = Mathf.Min(item.Quantity, quantity)
        };

        if (item.ItemData.Stackable)
        {
            item.Quantity -= quantity;

            if (item.Quantity > 0)
                return remItem;
        }

        if (item == EquippedItem) SetEquippedItem(null);

        _items.Remove(item);
        _itemsDictionary.Remove(item.ItemData);
        item.Drop();
        InventoryEvent.Trigger(item, InventoryEventType.Remove);

        return remItem;
    }

    public void SetEquippedItem(InventoryItem inventoryItem)
    {
        ItemData oldAbility = EquippedItem?.ItemData;
        if (oldAbility != null)
        {
            oldAbility.Unequip();
        }

        EquippedItem = inventoryItem;

        ItemData newAbility = inventoryItem?.ItemData;
        if (newAbility != null)
        {
            newAbility.Equip();
        }

        InventoryEvent.Trigger(inventoryItem, InventoryEventType.Equipped);
    }

#if UNITY_EDITOR

    public void SetItems(List<InventoryItem> items)
    {
        _items = items;
    }

#endif
}