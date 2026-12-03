using System.Collections.Generic;
using MoreMountains.Tools;
using UnityEngine;

public class InventoryChest : Interactable
{
    [SerializeField] AudioClip openSound;
    [SerializeField] Animator animator;

    public static List<InventoryItem> previousItems = new List<InventoryItem>();

    readonly int ANIM_OPEN = Animator.StringToHash("Open");

    public override void Interact()
    {
        animator.Play(ANIM_OPEN);
        var options = MMSoundManagerPlayOptions.Default;
        MMSoundManagerSoundPlayEvent.Trigger(openSound, options);

        Invoke(nameof(AddItem), 0.5f);

        enabled = false;
    }

    void AddItem()
    {
        InventoryManager inventoryManager = InventoryManager.Instance;
        if (inventoryManager == null) return;

        foreach (InventoryItem item in previousItems)
        {
            inventoryManager.AddItem(item.ItemData, item.Quantity);
        }
    }
}
