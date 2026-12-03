using MoreMountains.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryCell : MonoBehaviour, MMEventListener<InventoryEvent>, IPointerEnterHandler, ISelectHandler
{
    [SerializeField] GameObject quantityGroup;
    [SerializeField] TMP_Text quantityText;

    [SerializeField] Image itemIcon;

    public InventoryItem InventoryItem { get; private set; }

    InventoryScreen _inventoryScreen;

    void Awake()
    {
        _inventoryScreen = GetComponentInParent<InventoryScreen>();
    }

    void OnEnable()
    {
        this.MMEventStartListening();
    }

    void OnDisable()
    {
        this.MMEventStopListening();
    }

    public void SetItem(InventoryItem inventoryItem)
    {
        InventoryItem = inventoryItem;
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (quantityGroup == null || quantityText == null || itemIcon == null) return;

        quantityGroup.SetActive(InventoryItem.ItemData.Stackable);
        if (InventoryItem.ItemData.Stackable)
        {
            quantityText.text = InventoryItem.Quantity.ToString();
        }

        itemIcon.sprite = InventoryItem.ItemData.Icon;
    }

    public void OnMMEvent(InventoryEvent e)
    {
        if (e.type == InventoryEventType.Changed && e.inventoryItem == InventoryItem)
        {
            UpdateUI();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public void OnSelect(BaseEventData eventData)
    {
        _inventoryScreen.SetSelected(InventoryItem);
    }
}
