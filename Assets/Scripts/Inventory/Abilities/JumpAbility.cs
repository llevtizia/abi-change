using UnityEngine;

[CreateAssetMenu(fileName = "Jumping Shoes", menuName = "Hero Blocks/Abilities/Jump Ability")]
public class JumpAbility : ItemData
{
    public override ItemType Type => ItemType.Ability;

    public override void OnPickup(InventoryItem inventoryItem)
    {
        InputManager.OnJump.AddListener(Jump);
    }

    public override void OnDrop(InventoryItem inventoryItem)
    {
        InputManager.OnJump.RemoveListener(Jump);
    }

    protected override void OnEquip()
    {
        // InputManager.OnJump.AddListener(Jump);
    }

    protected override void OnUnequip()
    {
        // InputManager.OnJump.RemoveListener(Jump);
    }

    void Jump()
    {
        PlayerController.Instance.Jump();
    }
}
