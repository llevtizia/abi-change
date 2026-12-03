using MoreMountains.Tools;
using UnityEngine;

[CreateAssetMenu(fileName = "Action Item", menuName = "Hero Blocks/Items/Action Item")]
public class ActionItemData : ActivableItemData
{
    [SerializeField] bool consumable;
    [SerializeField] Action[] actions;
    [SerializeField] AudioClip audioClip;

    protected override void Activate()
    {
        foreach (var action in actions)
            action.Execute();

        MMSoundManagerSoundPlayEvent.Trigger(audioClip, MMSoundManagerPlayOptions.Default);

        if (consumable)
            InventoryManager.Instance.RemoveItem(this, 1);
    }
}
