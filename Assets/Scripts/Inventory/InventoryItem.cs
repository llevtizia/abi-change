using System;
using UnityEngine;


[Serializable]
public class InventoryItem
{
    [SerializeField] ItemData _itemData;
    [SerializeField] int _quantity;

    public InventoryItem() { }

    // crea l'oggetto senza lanciare InventoryEvent (usato per riportare gli oggetti da un livello all'altro)
    public InventoryItem(ItemData itemData, int quantity)
    {
        _itemData = itemData;
        _quantity = quantity;
    }

    internal void AddQuantitySilently(int amount) => _quantity += amount;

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