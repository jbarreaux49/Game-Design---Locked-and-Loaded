using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using dialogManager;

[CustomEditor(typeof(PlayerController))]
public class PlayerControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        PlayerController player = (PlayerController)target;

        GUILayout.Space(10);
        GUILayout.Label("🔹 Player Flags", EditorStyles.boldLabel);

        // ✅ Vérifier si flagList existe et la créer si elle est null
        if (player.flagList == null)
        {
            player.flagList = new List<PlayerFlag>();
        }

        if (player.flagList.Count == 0)
        {
            GUILayout.Label("Aucun flag défini.", EditorStyles.helpBox);
        }

        for (int i = 0; i < player.flagList.Count; i++)
        {
            GUILayout.BeginHorizontal();
            
            // ✅ Vérification pour éviter les erreurs d'accès mémoire
            if (player.flagList[i] == null)
            {
                player.flagList[i] = new PlayerFlag("NewFlag", false);
            }

            player.flagList[i].flagName = EditorGUILayout.TextField(player.flagList[i].flagName);
            player.flagList[i].value = EditorGUILayout.Toggle(player.flagList[i].value);

            // ✅ Bouton pour supprimer un flag
            if (GUILayout.Button("❌", GUILayout.Width(25)))
            {
                player.flagList.RemoveAt(i);
                break;
            }

            GUILayout.EndHorizontal();
        }

        // ✅ Ajouter un nouveau flag dynamiquement
        if (GUILayout.Button("➕ Ajouter un Flag"))
        {
            player.flagList.Add(new PlayerFlag("newFlag", false));
        }

        // ✅ Sauvegarde automatique des modifications dans l’Inspector
        if (GUI.changed)
        {
            EditorUtility.SetDirty(player);
        }
    }
}
