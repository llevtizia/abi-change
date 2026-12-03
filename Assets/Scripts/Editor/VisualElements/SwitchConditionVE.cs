using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class SwitchConditionVE : VisualElement
{
    SwitchType _oldType;
    VisualElement _typeContainer;

    SerializedProperty _property;
    public SwitchConditionVE(SerializedProperty property)
    {
        _property = property;

        var switchType = property.FindPropertyRelative("switchType");
        this.TrackPropertyValue(switchType, UpdateUI);

        Add(VisualElementUtils.GenerateFieldWithBinding(property, "switchID"));
        Add(VisualElementUtils.GenerateFieldWithBinding(property, "switchType"));

        _typeContainer = new VisualElement();
        Add(_typeContainer);

        _oldType = (SwitchType)switchType.enumValueIndex;
        AddVisualElementForType(property, _oldType);
    }

    void UpdateUI(SerializedProperty property)
    {
        // var type = property.FindPropertyRelative("switchType");
        var newType = (SwitchType)property.enumValueIndex;

        if (newType == _oldType)
            return;

        _typeContainer.Clear();
        AddVisualElementForType(_property, newType);
        _oldType = (SwitchType)property.enumValueIndex;
    }

    void AddVisualElementForType(SerializedProperty property, SwitchType type)
    {
        switch (type)
        {
            case SwitchType.Boolean:
                _typeContainer.Add(VisualElementUtils.GenerateFieldWithBinding(property, "switchState"));
                break;
            case SwitchType.Counter:
                var horizontalContainer = new VisualElement();
                horizontalContainer.Add(VisualElementUtils.GenerateFieldWithBinding(property, "counterOperator"));
                horizontalContainer.Add(VisualElementUtils.GenerateFieldWithBinding(property, "counterArgument"));
                _typeContainer.Add(horizontalContainer);
                break;
        }
    }
}
