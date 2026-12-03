using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Collider))]
public class PickableItem : MonoBehaviour
{
    [field: SerializeField]
    public ItemData ItemData { get; protected set; }

    [SerializeField]
    AudioClip itemPickupSound;

    [SerializeField]
    Image itemImage;

    ActionTrigger _actionTrigger;

    void Awake()
    {
        _actionTrigger = GetComponent<ActionTrigger>();
    }

    void Start()
    {
        itemImage.sprite = ItemData.Icon;
    }

    public void SetItem(ItemData itemData)
    {
        ItemData = itemData;
        itemImage.sprite = ItemData.Icon;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (_actionTrigger != null)
                _actionTrigger.Execute();

            InventoryManager.Instance.AddItem(ItemData);
            if (itemPickupSound != null)
            {
                MMSoundManagerSoundPlayEvent.Trigger(itemPickupSound, MMSoundManagerPlayOptions.Default);
            }
            Destroy(gameObject);
        }
    }

#if UNITY_EDITOR

    void OnValidate()
    {
        if (itemImage != null && ItemData != null) itemImage.sprite = ItemData.Icon;
    }

#endif
}
