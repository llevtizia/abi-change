using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.UI;

public class EquippedItemIcon : MonoBehaviour, MMEventListener<InventoryEvent>
{
    [SerializeField] Image image;
    [SerializeField] Color unequippedColor;
    [SerializeField] GameObject keyHint;

    void OnEnable()
    {
        this.MMEventStartListening();
    }

    void OnDisable()
    {
        this.MMEventStopListening();
    }

    public void OnMMEvent(InventoryEvent e)
    {
        if (e.type == InventoryEventType.Equipped)
        {
            if (e.inventoryItem == null || e.inventoryItem.ItemData == null)
            {
                image.sprite = null;
                image.color = unequippedColor;
                keyHint.SetActive(false);
            }
            else
            {
                image.sprite = e.inventoryItem.ItemData.Icon;
                image.color = Color.white;
                keyHint.SetActive(e.inventoryItem.ItemData is ActivableItemData);
            }
        }
    }
}
