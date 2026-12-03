using System.Collections;
using System.Collections.Generic;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class ItemObtainedScreen : MonoBehaviour, MMEventListener<InventoryEvent>
{
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text descriptionText;
    [SerializeField] Image itemImage;
    [SerializeField] string animationName;
    [SerializeField] AudioClip itemObtainedSound;

    CanvasGroup _canvasGroup;
    Animator _animator;
    int _animationHash;

    Coroutine _displayCoroutine;
    Stack<ItemData> _itemStack = new Stack<ItemData>();

    void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvasGroup.Hide();

        _animator = GetComponent<Animator>();
        if (_animator != null) _animationHash = Animator.StringToHash(animationName);
    }

    void Start()
    {
        this.MMEventStartListening();
    }

    void OnDestroy()
    {
        this.MMEventStopListening();
        if (_displayCoroutine != null)
        {
            StopCoroutine(_displayCoroutine);
        }
    }


    void Open(ItemData itemData)
    {
        PauseUtility.Pause();
        titleText.text = itemData.Name;
        descriptionText.text = itemData.Description;
        itemImage.sprite = itemData.Icon;
        _canvasGroup.Show();

        if (itemObtainedSound != null)
        {
            MMSoundManagerSoundPlayEvent.Trigger(itemObtainedSound, MMSoundManagerPlayOptions.Default);
        }

        if (_animator != null)
        {
            _animator.Play(_animationHash, 0, 0f);
        }
    }

    public void Close()
    {
        _canvasGroup.Hide();
        PauseUtility.Unpause();
    }

    IEnumerator OpenCo()
    {
        while (_itemStack.Count > 0)
        {
            yield return new WaitUntil(PauseUtility.IsPlaying);
            Open(_itemStack.Pop());
        }
        _displayCoroutine = null;
    }

    public void OnMMEvent(InventoryEvent e)
    {
        if (e.type == InventoryEventType.Add)
        {
            _itemStack.Push(e.inventoryItem.ItemData);

            if (_displayCoroutine != null)
                StopCoroutine(_displayCoroutine);
            _displayCoroutine = StartCoroutine(OpenCo());
        }
    }
}
