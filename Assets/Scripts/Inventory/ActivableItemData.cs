public abstract class ActivableItemData : ItemData
{
    public override bool Equippable => true;
    protected abstract void Activate();

    protected override void OnEquip()
    {
        InputManager.OnAction.AddListener(Activate);
    }

    protected override void OnUnequip()
    {
        InputManager.OnAction.RemoveListener(Activate);
    }
}
