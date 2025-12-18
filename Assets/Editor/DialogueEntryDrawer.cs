using UnityEditor;
using UnityEngine;
using dialogManager;

[CustomPropertyDrawer(typeof(DialogueEntry))]
public class DialogueEntryDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        SerializedProperty textProp = property.FindPropertyRelative("text");
        SerializedProperty isChoiceProp = property.FindPropertyRelative("isChoice");
        SerializedProperty requiredFlagProp = property.FindPropertyRelative("requiredFlag");
        SerializedProperty setFlagsProp = property.FindPropertyRelative("setFlags");
        SerializedProperty disableFlagsProp = property.FindPropertyRelative("disableFlags");
        SerializedProperty yesTagsProp = property.FindPropertyRelative("yesTags");
        SerializedProperty noTagsProp = property.FindPropertyRelative("noTags");
        SerializedProperty itemToGiveProp = property.FindPropertyRelative("itemToGive");
        SerializedProperty itemToTakeProp = property.FindPropertyRelative("itemToTake");

        Rect rect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);

        EditorGUI.PropertyField(rect, textProp);
        rect.y += EditorGUIUtility.singleLineHeight + 20;

        EditorGUI.PropertyField(rect, isChoiceProp);
        rect.y += EditorGUIUtility.singleLineHeight + 20;

        if (isChoiceProp.boolValue)
        {
            EditorGUI.LabelField(rect, "Yes Flags");
            rect.y += EditorGUIUtility.singleLineHeight + 10;
            EditorGUI.PropertyField(rect, yesTagsProp, true);
            rect.y += EditorGUI.GetPropertyHeight(yesTagsProp, true) + 25;

            EditorGUI.LabelField(rect, "No Flags");
            rect.y += EditorGUIUtility.singleLineHeight + 10;
            EditorGUI.PropertyField(rect, noTagsProp, true);
            rect.y += EditorGUI.GetPropertyHeight(noTagsProp, true) + 25;
        }
        else
        {
            EditorGUI.LabelField(rect, "Flags To Set");
            rect.y += EditorGUIUtility.singleLineHeight + 10;
            DrawFlagList(ref rect, setFlagsProp);

            EditorGUI.LabelField(rect, "Flags To Disable");
            rect.y += EditorGUIUtility.singleLineHeight + 10;
            DrawFlagList(ref rect, disableFlagsProp);
        }

        rect.y += EditorGUIUtility.singleLineHeight + 30;
        EditorGUI.PropertyField(rect, requiredFlagProp);
        rect.y += EditorGUIUtility.singleLineHeight + 50;

        // ✅ LARGE SPACING for Item Transactions
        EditorGUI.LabelField(rect, "Item Transactions", EditorStyles.boldLabel);
        rect.y += EditorGUIUtility.singleLineHeight + 20;

        float itemFieldHeight = EditorGUIUtility.singleLineHeight * 2.5f;
        float itemFieldWidth = rect.width * 0.98f;

        Rect itemGiveRect = new Rect(rect.x, rect.y, itemFieldWidth, Mathf.Max(itemFieldHeight, EditorGUI.GetPropertyHeight(itemToGiveProp, true)));
        EditorGUI.PropertyField(itemGiveRect, itemToGiveProp, new GUIContent("Item To Give"));
        rect.y += itemFieldHeight + 40;  

        Rect itemTakeRect = new Rect(rect.x, rect.y, itemFieldWidth, Mathf.Max(itemFieldHeight, EditorGUI.GetPropertyHeight(itemToTakeProp, true)));
        EditorGUI.PropertyField(itemTakeRect, itemToTakeProp, new GUIContent("Item To Take"));
        rect.y += itemFieldHeight + 40;

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        SerializedProperty isChoiceProp = property.FindPropertyRelative("isChoice");
        SerializedProperty yesTagsProp = property.FindPropertyRelative("yesTags");
        SerializedProperty noTagsProp = property.FindPropertyRelative("noTags");
        SerializedProperty setFlagsProp = property.FindPropertyRelative("setFlags");
        SerializedProperty disableFlagsProp = property.FindPropertyRelative("disableFlags");
        SerializedProperty requiredFlagProp = property.FindPropertyRelative("requiredFlag");

        float height = EditorGUIUtility.singleLineHeight * 3;

        if (isChoiceProp.boolValue)
        {
            height += EditorGUIUtility.singleLineHeight + 10;
            height += EditorGUI.GetPropertyHeight(yesTagsProp, true) + 25;
            height += EditorGUIUtility.singleLineHeight + 10;
            height += EditorGUI.GetPropertyHeight(noTagsProp, true) + 25;
        }
        else
        {
            height += EditorGUIUtility.singleLineHeight + 10;
            height += GetDynamicListHeight(setFlagsProp) + 25;
            height += EditorGUIUtility.singleLineHeight + 10;
            height += GetDynamicListHeight(disableFlagsProp) + 25;
        }

        height += EditorGUI.GetPropertyHeight(requiredFlagProp, true) + 50;

        // ✅ Encore plus de place pour les items
        float itemFieldHeight = EditorGUIUtility.singleLineHeight * 2.5f;
        height += (itemFieldHeight + 40) * 2 + 80;  // ✅ Augmente la place des items

        return height;
    }

    private void DrawFlagList(ref Rect rect, SerializedProperty listProp)
    {
        EditorGUI.indentLevel++;

        for (int i = 0; i < listProp.arraySize; i++)
        {
            SerializedProperty element = listProp.GetArrayElementAtIndex(i);
            rect.y += EditorGUIUtility.singleLineHeight + 10;
            element.stringValue = EditorGUI.TextField(rect, $"Flag {i + 1}", element.stringValue);
        }

        rect.y += EditorGUIUtility.singleLineHeight + 15;

        if (GUI.Button(new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight), "➕ Add Flag"))
        {
            listProp.arraySize++;
            listProp.GetArrayElementAtIndex(listProp.arraySize - 1).stringValue = "";
        }

        if (listProp.arraySize > 0)
        {
            rect.y += EditorGUIUtility.singleLineHeight + 20;
            if (GUI.Button(new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight), "❌ Remove Last Flag"))
            {
                listProp.arraySize--;
            }
        }

        EditorGUI.indentLevel--;
        rect.y += EditorGUIUtility.singleLineHeight + 50;  // ✅ Ajoute encore plus d'espace sous la liste
    }

    private float GetDynamicListHeight(SerializedProperty listProp)
    {
        float height = EditorGUIUtility.singleLineHeight + 15;
        height += listProp.arraySize * (EditorGUIUtility.singleLineHeight + 15);
        height += EditorGUIUtility.singleLineHeight + 25;
        if (listProp.arraySize > 0)
            height += EditorGUIUtility.singleLineHeight + 25;
        return height;
    }
}
