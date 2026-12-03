using System.Data.Common;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class DialogueBlockVE : VisualElement
{
    BlockType _oldType;
    bool _changeTrue;
    bool _changeFalse;
    bool _answ;
    VisualElement _typeContainer;
    ActionBlockVE _actionBlockVE;

    // SerializedProperty _property;
    public DialogueBlockVE(SerializedProperty property)
    {
        // _property = property;
        var type = property.FindPropertyRelative("type");
        var chTrueProp = property.FindPropertyRelative("changeDialogueTrue");
        var chFalseProp = property.FindPropertyRelative("changeDialogueFalse");
        var answProp = property.FindPropertyRelative("hasAnswers");

        var typeProperty = new PropertyField(type);
        Add(typeProperty);

        _typeContainer = new VisualElement();
        Add(_typeContainer);

        this.TrackPropertyValue(property, UpdateUI);
        // this.TrackPropertyValue(property.FindPropertyRelative("hasAnswers"), UpdateParent);


        _oldType = (BlockType)type.enumValueIndex;
        AddVisualElementForType(property, _oldType);

        _oldType = (BlockType)type.enumValueIndex;
        _changeTrue = chTrueProp.boolValue;
        _changeFalse = chFalseProp.boolValue;
        _answ = answProp.boolValue;
    }

    // void UpdateParent(SerializedProperty property)
    // {
    //     UpdateUI(_property);
    // }

    void UpdateUI(SerializedProperty property)
    {
        // _property = property;

        var type = property.FindPropertyRelative("type");
        var newType = (BlockType)type.enumValueIndex;
        var chTrueProp = property.FindPropertyRelative("changeDialogueTrue");
        var newChTrue = chTrueProp.boolValue;
        var chFalseProp = property.FindPropertyRelative("changeDialogueFalse");
        var newChFalse = chFalseProp.boolValue;
        var answProp = property.FindPropertyRelative("hasAnswers");
        var answ = answProp.boolValue;

        if (newType == _oldType && _changeTrue == newChTrue && _changeFalse == newChFalse && answ == _answ)
            return;

        if (_actionBlockVE != null)
        {
            _actionBlockVE.Dispose();
            _actionBlockVE = null;
        }

        _typeContainer.Clear();
        AddVisualElementForType(property, newType);

        _oldType = newType;
        _changeTrue = newChTrue;
        _changeFalse = newChFalse;
        _answ = answ;
    }

    void AddVisualElementForType(SerializedProperty property, BlockType type)
    {
        switch (type)
        {
            case BlockType.Line:
                _typeContainer.Add(new Label("Line"));
                _typeContainer.Add(GenerateFieldWithBinding(property, "line"));

                _typeContainer.Add(GenerateFieldWithBinding(property, "hasAnswers"));

                if (property.FindPropertyRelative("hasAnswers").boolValue)
                    _typeContainer.Add(GenerateFieldWithBinding(property, "answers"));

                break;
            case BlockType.Condition:
                _typeContainer.Add(new Label("Condition"));
                _typeContainer.Add(GenerateFieldWithBinding(property, "condition"));

                var changeDialogueTrue = property.FindPropertyRelative("changeDialogueTrue");
                _typeContainer.Add(GenerateFieldWithBinding(property, "changeDialogueTrue"));
                if (changeDialogueTrue.boolValue)
                    _typeContainer.Add(GenerateFieldWithBinding(property, "nextDialogueTrue"));

                var changeDialogueFalse = property.FindPropertyRelative("changeDialogueFalse");
                _typeContainer.Add(GenerateFieldWithBinding(property, "changeDialogueFalse"));
                if (changeDialogueFalse.boolValue)
                    _typeContainer.Add(GenerateFieldWithBinding(property, "nextDialogueFalse"));
                break;
            case BlockType.Action:
                _typeContainer.Add(new Label("Action"));
                _actionBlockVE = new ActionBlockVE(property.FindPropertyRelative("action"));
                _typeContainer.Add(_actionBlockVE);
                break;
        }
    }

    PropertyField GenerateFieldWithBinding(SerializedProperty property, string propertyName)
    {
        var field = new PropertyField(property.FindPropertyRelative(propertyName));
        field.Bind(property.serializedObject);
        return field;
    }
}
