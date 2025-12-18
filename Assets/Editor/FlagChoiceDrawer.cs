using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(FlagChoice))]
public class FlagChoiceDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        float fieldWidth = position.width / 2 - 5;
        Rect setFlagRect = new Rect(position.x, position.y, fieldWidth, position.height);
        Rect disableFlagRect = new Rect(position.x + fieldWidth + 10, position.y, fieldWidth, position.height);

        SerializedProperty setFlagProp = property.FindPropertyRelative("flagToSet");
        SerializedProperty disableFlagProp = property.FindPropertyRelative("flagToDisable");

        EditorGUI.PropertyField(setFlagRect, setFlagProp, GUIContent.none);
        EditorGUI.PropertyField(disableFlagRect, disableFlagProp, GUIContent.none);

        EditorGUI.EndProperty();
    }
}
