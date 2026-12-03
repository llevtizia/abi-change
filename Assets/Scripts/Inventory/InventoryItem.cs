using System;
using UnityEngine;


[Serializable]
public class InventoryItem
{
    [SerializeField] ItemData _itemData;
    [SerializeField] int _quantity;

    public ItemData ItemData
    {
        get => _itemData;
        set
        {
            _itemData = value;
            InventoryEvent.Trigger(this, InventoryEventType.Changed);
        }
    }
    public int Quantity
    {
        get => _quantity;
        set
        {
            _quantity = value;
            InventoryEvent.Trigger(this, InventoryEventType.Changed);
        }
    }

    public void Pickup()
    {
        ItemData.OnPickup(this);
    }

    public void Drop()
    {
        ItemData.OnDrop(this);
    }
}