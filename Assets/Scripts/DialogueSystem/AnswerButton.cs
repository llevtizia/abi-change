using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class AnswerButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] Color normalTextColor;
    [SerializeField] Color selectedTextColor;

    DialogueScreen _screen;
    TMP_Text _label;

    void Awake()
    {
        _screen = GetComponentInParent<DialogueScreen>();
        _label = GetComponentInChildren<TMP_Text>();
        GetComponent<Button>().onClick.AddListener(ClickCallback);
    }

    public void SetAnswer(string answer)
    {
        _label.text = answer;
    }

    void ClickCallback()
    {
        _screen.SelectAnswer(transform.GetSiblingIndex());
    }

    public void OnDeselect(BaseEventData eventData)
    {
        Deselect();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Deselect();
    }


    public void OnSelect(BaseEventData eventData)
    {
        Select();
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        Select();
    }

    void Select()
    {
        _label.color = selectedTextColor;
    }

    void Deselect()
    {
        _label.color = normalTextColor;
    }
}
