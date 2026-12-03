using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public static class VisualElementUtils
{
    public static PropertyField GenerateFieldWithBinding(SerializedObject obj, string propertyName)
    {
        var field = new PropertyField(obj.FindProperty(propertyName));
        field.Bind(obj);
        return field;
    }

    public static PropertyField GenerateFieldWithBinding(SerializedProperty property, string propertyName)
    {
        var field = new PropertyField(property.FindPropertyRelative(propertyName));
        field.Bind(property.serializedObject);
        return field;
    }

    public static void AddSpace(this VisualElement element, float amount)
    {
        element.Add(new VisualElement() { style = { marginBottom = amount } });
    }
}
