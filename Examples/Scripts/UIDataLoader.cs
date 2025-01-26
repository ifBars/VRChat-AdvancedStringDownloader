using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UdonSharp;
using VRC.SDK3.StringLoading;
using VRC.SDKBase;
using VRC.Udon.Common.Interfaces;

namespace AdvancedStringLoader
{
    [AddComponentMenu("String Loader/UI Loader")]
    public class UIDataLoader : UdonSharpBehaviour
    {
        public AdvancedStringLoader stringLoader;
        public TMP_Text[] targetTextElements;
        public int urlIndex;
        public int[] segmentIndices;
        public Image statusLight;
        public Color loadingColor = Color.yellow;
        public Color successColor = Color.green;
        public Color errorColor = Color.red;

        [Header("Debug")]
        public bool showDebugLogs = true;

        void Update()
        {
            if (stringLoader == null)
            {
                if (showDebugLogs) Debug.LogError("[UI Loader] String Loader reference is not set!");
                return;
            }

            if (!stringLoader.IsLoaded) return;

            EnsureSegmentIndices();
            UpdateTextElements();
            UpdateStatusDisplay();
        }

        private void EnsureSegmentIndices()
        {
            if (!stringLoader.IsLoaded) return;
            if (targetTextElements == null || targetTextElements.Length == 0) return;

            if (segmentIndices == null || segmentIndices.Length != targetTextElements.Length)
            {
                segmentIndices = new int[targetTextElements.Length];
                for (int i = 0; i < targetTextElements.Length; i++)
                {
                    segmentIndices[i] = i;
                }
            }

            if (stringLoader != null && urlIndex >= 0 && urlIndex < stringLoader.targetURLs.Length)
            {
                int maxSegments = stringLoader.GetSegmentCount(urlIndex);

                if (targetTextElements.Length > maxSegments)
                {
                    Debug.LogError($"[UI Loader] Not enough segments available for assigned text elements. Available: {maxSegments}, Required: {targetTextElements.Length}");
                }
            }
        }

        private void UpdateTextElements()
        {
            if (!stringLoader.IsLoaded) return;

            if (urlIndex < 0 || urlIndex >= stringLoader.targetURLs.Length)
            {
                if (showDebugLogs) Debug.LogError($"[UI Loader] Invalid URL index: {urlIndex}");
                return;
            }

            for (int i = 0; i < targetTextElements.Length; i++)
            {
                if (i >= segmentIndices.Length)
                {
                    if (showDebugLogs) Debug.LogWarning($"[UI Loader] Missing segment index for text element {i}");
                    continue;
                }

                int currentSegment = segmentIndices[i];
                int maxSegments = stringLoader.GetSegmentCount(urlIndex);

                if (currentSegment < 0 || currentSegment >= maxSegments)
                {
                    if (showDebugLogs) Debug.LogError($"[UI Loader] Invalid segment index {currentSegment} for URL {urlIndex} (max: {maxSegments - 1})");
                    continue;
                }

                string segment = stringLoader.GetSegment(urlIndex, currentSegment);
                
                if (string.IsNullOrEmpty(segment))
                {
                    if (showDebugLogs) Debug.LogWarning($"[UI Loader] Empty segment at URL {urlIndex} index {currentSegment}");
                    continue;
                }

                if (targetTextElements[i] != null)
                {
                    targetTextElements[i].text = segment;
                }
                else
                {
                    if (showDebugLogs) Debug.LogError("[UI Loader] Missing text element reference at index " + i);
                }
            }
        }

        private void UpdateStatusDisplay()
        {
            if (statusLight == null) return;

            if (stringLoader.IsLoading)
            {
                statusLight.color = loadingColor;
            }
            else if (stringLoader.AllLoadedSuccessfully())
            {
                statusLight.color = successColor;
            }
            else
            {
                statusLight.color = errorColor;
                if (showDebugLogs) Debug.LogError("[UI Loader] Some URLs failed to load");
            }
        }

        public void ManualRefresh()
        {
            if (stringLoader == null)
            {
                if (showDebugLogs) Debug.LogError("[UI Loader] Cannot refresh - loader reference is null");
                return;
            }

            stringLoader.LoadAllStrings();
            if (showDebugLogs) Debug.Log("[UI Loader] Manual refresh initiated");
        }
    }
}