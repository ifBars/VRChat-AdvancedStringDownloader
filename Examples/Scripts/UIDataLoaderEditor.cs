// Improved UIDataLoaderEditor.cs
#if !COMPILER_UDONSHARP && UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using AdvancedStringLoader;

[CustomEditor(typeof(UIDataLoader))]
public class UIDataLoaderEditor : Editor
{
    private SerializedProperty loaderProp;
    private SerializedProperty textsProp;
    private SerializedProperty urlIndexProp;
    private SerializedProperty indicesProp;
    private SerializedProperty statusProp;
    private SerializedProperty debugLogsProp;

    private bool showCoreConfig = true;
    private bool showTextAssignments = true;
    private bool showStatusDisplay = true;

    private void OnEnable()
    {
        loaderProp = serializedObject.FindProperty("stringLoader");
        textsProp = serializedObject.FindProperty("targetTextElements");
        urlIndexProp = serializedObject.FindProperty("urlIndex");
        indicesProp = serializedObject.FindProperty("segmentIndices");
        statusProp = serializedObject.FindProperty("statusLight");
        debugLogsProp = serializedObject.FindProperty("showDebugLogs");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        // Debug Logs Toggle
        EditorGUILayout.PropertyField(debugLogsProp, new GUIContent("Show Debug Logs", "Toggle debug log messages for troubleshooting."));

        // Core Configuration Section
        showCoreConfig = EditorGUILayout.Foldout(showCoreConfig, "Core Configuration", true);
        if (showCoreConfig)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.PropertyField(loaderProp, new GUIContent("String Loader", "Reference to the main AdvancedStringLoader instance."));
            EditorGUILayout.PropertyField(urlIndexProp, new GUIContent("URL Index", "Index of the URL to fetch data from. (Starts at 0)"));
            EditorGUILayout.EndVertical();
        }

        // Text Assignments Section
        showTextAssignments = EditorGUILayout.Foldout(showTextAssignments, "Text Assignments", true);
        if (showTextAssignments)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.PropertyField(textsProp, new GUIContent("Target Text Elements", "Array of TextMeshPro elements to update."), true);
            EditorGUILayout.PropertyField(indicesProp, new GUIContent("Number of Strings", "Array of indices corresponding to the number of string elements to extract."), true);
            EditorGUILayout.EndVertical();
        }

        // Status Display Section
        showStatusDisplay = EditorGUILayout.Foldout(showStatusDisplay, "Status Display", true);
        if (showStatusDisplay)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.PropertyField(statusProp, new GUIContent("Status Panel", "UI panel to indicate the loading status by color (orange, red, green)."));
            EditorGUILayout.EndVertical();
        }

        // Validation
        ValidateProperties();

        serializedObject.ApplyModifiedProperties();
    }

    private void ValidateProperties()
    {
        UIDataLoader loader = (UIDataLoader)target;

        if (loader.stringLoader == null)
        {
            EditorGUILayout.HelpBox("String Loader reference is not set!", MessageType.Error);
        }

        if (loader.targetTextElements == null || loader.targetTextElements.Length == 0)
        {
            EditorGUILayout.HelpBox("No target text elements assigned.", MessageType.Warning);
        }

        if (loader.segmentIndices == null || loader.segmentIndices.Length != loader.targetTextElements.Length)
        {
            EditorGUILayout.HelpBox("Segment indices count does not match target text elements count.", MessageType.Warning);
        }
    }
}
#endif
