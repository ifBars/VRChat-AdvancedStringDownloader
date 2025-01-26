#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace AdvancedStringLoader.Editor
{
    public static class EditorHelpers
    {
        public static void DrawSectionHeader(string title)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
            EditorGUILayout.Space();
        }

        public static void DrawRichTextLabel(string content, Color color)
        {
            var style = new GUIStyle(EditorStyles.label)
            {
                richText = true,
                normal = { textColor = color }
            };
            EditorGUILayout.LabelField(content, style);
        }

        public static bool DrawActionButton(string label, Color color)
        {
            var originalColor = GUI.color;
            GUI.color = color;
            bool result = GUILayout.Button(label);
            GUI.color = originalColor;
            return result;
        }

        public static void DrawDataPreview(string data)
        {
            EditorGUILayout.BeginVertical("Box");
            EditorGUILayout.LabelField("Data Preview", EditorStyles.boldLabel);
            EditorGUILayout.TextArea(data, GUILayout.MinHeight(80));
            EditorGUILayout.EndVertical();
        }
    }
}
#endif