using System.Runtime.InteropServices;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class ConditionVE : VisualElement
{
    ConditionType _oldType;
    ItemData _itemData;
    VisualElement _typeContainer;

    SerializedProperty _property;
    public ConditionVE(SerializedProperty property)
    {
        _property = property;
        if (property.type == "managedReference<>" && property.managedReferenceValue == null)
        {
            property.managedReferenceValue = new Condition();
            property.serializedObject.ApplyModifiedProperties();
        }

        var type = property.FindPropertyRelative("type");
        Add(VisualElementUtils.GenerateFieldWithBinding(property, "type"));

        _typeContainer = new VisualElement();
        Add(_typeContainer);

        // _oldType = (ConditionType)type.enumValueIndex;
        _oldType = (ConditionType)type.enumValueIndex;

        AddVisualElementForType(property, _oldType);
        UpdateUI(property.serializedObject);
        this.TrackSerializedObjectValue(property.serializedObject, UpdateUI);
    }

    void UpdateUI(SerializedObject serializedObject)
    {
        var property = _property;
        var type = property.FindPropertyRelative("type");
        var newType = (ConditionType)type.enumValueIndex;

        var itemDataProperty = property.FindPropertyRelative("itemData");
        var newItemData = itemDataProperty.objectReferenceValue as ItemData;

        if (newType == _oldType && _itemData == newItemData)
            return;

        _itemData = newItemData;

        _typeContainer.Clear();
        AddVisualElementForType(property, newType);
        _oldType = (ConditionType)type.enumValueIndex;
    }

    void AddVisualElementForType(SerializedProperty property, ConditionType type)
    {
        switch (type)
        {
            case ConditionType.And:
            case ConditionType.Or:
                _typeContainer.Add(VisualElementUtils.GenerateFieldWithBinding(property, "conditions"));
                break;
            case ConditionType.Switch:
                _typeContainer.Add(new SwitchConditionVE(property));
                break;
            case ConditionType.ItemInInventory:
                _typeContainer.Add(VisualElementUtils.GenerateFieldWithBinding(property, "itemData"));
                if (_itemData != null && _itemData.Stackable)
                {
                    _typeContainer.Add(VisualElementUtils.GenerateFieldWithBinding(property, "amount"));
                }
                break;

            case ConditionType.GameObjectDestroyed:
                _typeContainer.Add(VisualElementUtils.GenerateFieldWithBinding(property, "gameObjectToCheck"));
                break;
        }
    }
}
