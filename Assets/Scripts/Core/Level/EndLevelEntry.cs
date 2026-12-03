using TMPro;
using UnityEngine;

public class EndLevelEntry : MonoBehaviour
{
    [SerializeField] TMP_Text _switchName;
    [SerializeField] TMP_Text _switchValue;

    public void SetData(Switch @switch)
    {
        _switchName.text = @switch.ID;

        switch (@switch.Type)
        {
            case SwitchType.Boolean:
                _switchValue.text = @switch.IsOn ? "True" : "False";
                break;
            case SwitchType.Counter:
                _switchValue.text = @switch.Counter.ToString();
                break;
        }
    }
}
