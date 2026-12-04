using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.UI;

public class EquippedItemIcon : MonoBehaviour, MMEventListener<InventoryEvent>
{
    [SerializeField] Image image;
    [SerializeField] Color unequippedColor;
    [SerializeField] GameObject keyHint;

    Graphic[] _graphics;

    void Awake()
    {
        // Tutte le immagini del cerchio (anello, maschera, icona...): si nascondono quando lo slot e' vuoto.
        _graphics = GetComponentsInChildren<Graphic>(true);
        SetVisible(false);
    }

    void SetVisible(bool visible)
    {
        foreach (var g in _graphics) g.enabled = visible;
    }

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
                SetVisible(false);
            }
            else
            {
                SetVisible(true);
                image.sprite = e.inventoryItem.ItemData.Icon;
                image.color = Color.white;
                keyHint.SetActive(e.inventoryItem.ItemData is ActivableItemData);
            }
        }
    }
}
