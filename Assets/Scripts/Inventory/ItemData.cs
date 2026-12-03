using System;
using UnityEngine;

public enum ItemType { Item, Ability }

[CreateAssetMenu(fileName = "Item", menuName = "Hero Blocks/Items/Generic Item", order = 0)]
public class ItemData : ScriptableObject
{
    [field: SerializeField]
    public string Name { get; private set; }

    [field: SerializeField, TextArea]
    public string Description { get; private set; }

    [field: SerializeField]
    public Sprite Icon { get; private set; }

    [field: SerializeField]
    public bool Persistent { get; private set; }

    [field: SerializeField]
    public bool Stackable { get; private set; }

    public virtual ItemType Type => ItemType.Item;
    public virtual bool Equippable => false;

    [field: NonSerialized]
    public bool Equipped { get; protected set; }

    public virtual void OnPickup(InventoryItem inventoryItem) { }

    public virtual void OnDrop(InventoryItem inventoryItem) { }
    public virtual void Equip()
    {
        OnEquip();
        Equipped = true;
    }

    public virtual void Unequip()
    {
        OnUnequip();
        Equipped = false;
    }

    protected virtual void OnEquip() { }
    protected virtual void OnUnequip() { }
}
