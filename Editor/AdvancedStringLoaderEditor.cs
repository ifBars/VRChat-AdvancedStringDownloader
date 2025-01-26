#if !COMPILER_UDONSHARP && UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UdonSharpEditor;

[CustomEditor(typeof(AdvancedStringLoader.AdvancedStringLoader))]
public class AdvancedStringLoaderEditor : Editor
{
    private SerializedProperty urlsProp;
    private SerializedProperty delimitersProp;
    private SerializedProperty loadingProp;
    private SerializedProperty successProp;
    private SerializedProperty errorProp;
    private SerializedProperty debugProp;

    private void OnEnable()
    {
        urlsProp = serializedObject.FindProperty("targetURLs");
        debugProp = serializedObject.FindProperty("debugMode");
        delimitersProp = serializedObject.FindProperty("delimiters");
        loadingProp = serializedObject.FindProperty("loadingIndicator");
        successProp = serializedObject.FindProperty("successIndicator");
        errorProp = serializedObject.FindProperty("errorIndicator");
    }

    public override void OnInspectorGUI()
    {
        if (UdonSharpGUI.DrawDefaultUdonSharpBehaviourHeader(target)) return;
        serializedObject.Update();

        EditorGUILayout.LabelField("String Loading Configuration", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(urlsProp, new GUIContent("Target URLs", "List of URLs to load data from"), true);
        EditorGUILayout.PropertyField(delimitersProp, new GUIContent("Delimiters", "Delimiters for each URL (same order as URLs)"), true);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Status Indicators", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(loadingProp, new GUIContent("Loading Indicator", "Enables this game object while string(s) are being loaded."), true);
        EditorGUILayout.PropertyField(successProp, new GUIContent("Success Indicator", "Enables this game object when string loading is completed."), true);
        EditorGUILayout.PropertyField(errorProp, new GUIContent("Error Indicator", "Enables this game object if string loading failed."), true);

        serializedObject.ApplyModifiedProperties();
    }
}
#endif