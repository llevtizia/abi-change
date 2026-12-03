using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class ActionBlockVE : VisualElement
{
    ActionType _oldType;
    VisualElement _typeContainer;

    SerializedProperty _property;
    public ActionBlockVE(SerializedProperty property)
    {
        _property = property;
        if (property.type == "managedReference<>" && property.managedReferenceValue == null)
        {
            property.managedReferenceValue = new Action();
            property.serializedObject.ApplyModifiedProperties();
        }

        var type = property.FindPropertyRelative("type");

        this.TrackPropertyValue(type, UpdateAction);

        var typeProperty = new PropertyField(type);
        typeProperty.Bind(property.serializedObject);
        Add(typeProperty);

        _typeContainer = new VisualElement();
        Add(_typeContainer);


        _oldType = (ActionType)type.enumValueIndex;
        AddVisualElementForType(property, _oldType);
    }

    public void Dispose()
    {
        this.Unbind();
    }

    void UpdateAction(SerializedProperty property)
    {
        UpdateUI(_property);
    }

    void UpdateUI(SerializedProperty property)
    {
        _property = property;
        var type = property.FindPropertyRelative("type");
        var newType = (ActionType)type.enumValueIndex;

        if (newType == _oldType)
            return;

        _typeContainer.Clear();
        AddVisualElementForType(property, newType);
        _oldType = (ActionType)type.enumValueIndex;
    }

    void AddVisualElementForType(SerializedProperty property, ActionType type)
    {
        switch (type)
        {
            case ActionType.Switch:
                _typeContainer.Add(new Label("Switch"));
                _typeContainer.Add(GenerateFieldWithBinding(property, "switchID"));
                _typeContainer.Add(GenerateFieldWithBinding(property, "switchEventType"));
                _typeContainer.Add(GenerateFieldWithBinding(property, "booleanState"));
                _typeContainer.Add(GenerateFieldWithBinding(property, "counterState"));
                break;
            case ActionType.AddItem:
            case ActionType.RemoveItem:
                _typeContainer.Add(new Label("Item"));
                _typeContainer.Add(GenerateFieldWithBinding(property, "itemData"));
                _typeContainer.Add(GenerateFieldWithBinding(property, "quantity"));
                break;
            case ActionType.CreateGameObject:
                _typeContainer.Add(new Label("Create GameObject"));
                _typeContainer.Add(GenerateFieldWithBinding(property, "prefab"));
                _typeContainer.Add(GenerateFieldWithBinding(property, "positionReference"));
                break;
            case ActionType.Damage:
            case ActionType.Heal:
                _typeContainer.Add(new Label("Health"));
                _typeContainer.Add(GenerateFieldWithBinding(property, "amount"));
                break;
            case ActionType.ToggleGameObject:
            case ActionType.TurnOnGameObject:
            case ActionType.TurnOffGameObject:
                _typeContainer.Add(new Label("GameObject"));
                _typeContainer.Add(GenerateFieldWithBinding(property, "gameObject"));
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
