using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class MenuLevel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] Image level;
    [SerializeField] Image btn;
    [SerializeField] TMP_Text levelText;
    [SerializeField] TMP_Text nameText;

    [SerializeField] Color whiteText;
    [SerializeField] Color primaryText;
    [SerializeField] Sprite levelNormal;
    [SerializeField] Sprite levelSelect;
    [SerializeField] Sprite btnNormal;
    [SerializeField] Sprite btnSelect;

    public void OnPointerEnter(PointerEventData eventData)
    {
        Select();
    }

    public void OnSelect(BaseEventData eventData)
    {
        Select();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Deselect();
    }

    public void OnDeselect(BaseEventData eventData)
    {
        Deselect();
    }

    void Select()
    {
        levelText.color = primaryText;
        nameText.color = whiteText;
        level.sprite = levelSelect;
        btn.sprite = btnSelect;
    }

    void Deselect()
    {
        levelText.color = whiteText;
        nameText.color = primaryText;
        level.sprite = levelNormal;
        btn.sprite = btnNormal;
    }

    public void SetData(int index, string name)
    {
        GetComponent<Button>().onClick.AddListener(() => LevelManager.LoadLevel(name));
        nameText.text = name;
        levelText.text = $"LV {index}";
    }
}
