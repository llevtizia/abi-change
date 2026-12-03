using System;
using System.Collections.Generic;
using System.Linq;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.Events;

public class InventoryManager : MMSingleton<InventoryManager>
{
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
    }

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

    public InventoryItem AddItem(ItemData item, int quantity)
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

        InventoryEvent.Trigger(newItem, InventoryEventType.Add);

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