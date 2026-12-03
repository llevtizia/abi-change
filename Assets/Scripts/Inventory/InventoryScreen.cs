using System.Collections.Generic;
using System.Linq;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class InventoryScreen : MonoBehaviour, MMEventListener<InventoryEvent>
{
    [SerializeField] Transform itemsParent;
    [SerializeField] Transform skillsParent;
    [SerializeField] InventoryCell cellPrefab;

    [Header("Selected Item")]
    [SerializeField] CanvasGroup selectedItemCanvasGroup;
    [SerializeField] Image selectedItemImage;
    [SerializeField] TMP_Text selectedItemName;
    [SerializeField] TMP_Text selectedItemDescription;
    [SerializeField] Button equipButton;
    [SerializeField] GameObject equippedButton;


    readonly List<InventoryCell> itemCells = new List<InventoryCell>();
    readonly List<InventoryCell> skillCells = new List<InventoryCell>();

    CanvasGroup _canvasGroup;
    InventoryItem _selectedItem;

    void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvasGroup.Hide();

        InputManager.OnInventoryOpen.AddListener(OnInventoryOpen);
    }

    void OnEnable()
    {
        this.MMEventStartListening();
    }

    void OnDisable()
    {
        InputManager.OnInventoryOpen.RemoveListener(OnInventoryOpen);
    }

    public void UpdateUI()
    {
        var items = InventoryManager.Instance.Items.Where(i => i.ItemData.Type == ItemType.Item);
        var skills = InventoryManager.Instance.Items.Where(i => i.ItemData.Type == ItemType.Ability);

        int i = 0;
        for (; i < items.Count(); i++)
        {
            if (i == itemCells.Count)
            {
                itemCells.Add(Instantiate(cellPrefab, itemsParent));
            }

            itemCells[i].SetItem(items.ElementAt(i));
        }

        while (i < itemCells.Count)
        {
            if (itemCells[i] != null)
                Destroy(itemCells[i].gameObject);
            itemCells.RemoveAt(i);
        }

        i = 0;
        for (; i < skills.Count(); i++)
        {
            if (i == skillCells.Count)
            {
                skillCells.Add(Instantiate(cellPrefab, itemsParent));
            }

            skillCells[i].SetItem(skills.ElementAt(i));
        }

        while (i < skillCells.Count)
        {
            if (skillCells[i] != null && skillCells[i].gameObject != null)
                Destroy(skillCells[i].gameObject);
            skillCells.RemoveAt(i);
        }
    }

    public void SetSelected(InventoryItem inventoryItem)
    {
        _selectedItem = inventoryItem;

        if (inventoryItem == null)
        {
            selectedItemCanvasGroup.Hide();
            return;
        }

        selectedItemImage.sprite = inventoryItem.ItemData.Icon;
        selectedItemName.text = inventoryItem.ItemData.Name;
        selectedItemDescription.text = inventoryItem.ItemData.Description;
        selectedItemCanvasGroup.Show();

        bool isEquipped = InventoryManager.Instance.EquippedItem == inventoryItem;
        bool isEquippable = inventoryItem.ItemData.Equippable;
        equipButton.gameObject.SetActive(isEquippable && !isEquipped);
        equippedButton.SetActive(isEquipped && isEquipped);
    }

    public void EquipSelected()
    {
        InventoryManager.Instance.SetEquippedItem(_selectedItem);
    }

    void OnInventoryOpen()
    {
        PauseUtility.Pause();
        SetSelected(null);
        UpdateUI();
        _canvasGroup.Show();
    }

    public void OnMMEvent(InventoryEvent e)
    {
        switch (e.type)
        {
            case InventoryEventType.Changed:
                return;
            case InventoryEventType.Equipped:

                if (equipButton != null)
                    equipButton.gameObject.SetActive(false);
                if (equippedButton != null)
                    equippedButton.SetActive(true);
                break;
        }
        UpdateUI();
    }

    public void Close()
    {
        _canvasGroup.Hide();
        PauseUtility.Unpause();
    }
}
