using UdonSharp;
using UnityEngine;
using VRC.SDK3.StringLoading;
using VRC.SDKBase;
using VRC.Udon.Common.Interfaces;

namespace AdvancedStringLoader
{
    [AddComponentMenu("String Loader/Main Loader")]
    public class AdvancedStringLoader : UdonSharpBehaviour
    {
        public VRCUrl[] targetURLs;
        public string[] delimiters;
        public bool debugMode = true;
        public GameObject loadingIndicator;
        public GameObject successIndicator;
        public GameObject errorIndicator;

        [HideInInspector] public string[][] loadedSegments;
        [HideInInspector] public bool[] loadStatuses;
        
        public bool IsLoading { get; private set; } // Made public with property
        public bool IsLoaded => !IsLoading && AllLoadedSuccessfully(); // Public accessor

        private int currentLoadIndex = 0;

        void Start()
        {
            InitializeSystem();
            LoadAllStrings();
        }

        private void InitializeSystem()
        {
            // Safe initialization even if targetURLs is null
            int urlCount = targetURLs != null ? targetURLs.Length : 0;
            loadedSegments = new string[urlCount][];
            loadStatuses = new bool[urlCount];

            for (int i = 0; i < urlCount; i++)
            {
                loadedSegments[i] = new string[0]; // Udon-safe empty array creation
            }

            if (debugMode) Debug.Log($"[Loader] Initialized for {urlCount} URLs");
        }

        public void LoadAllStrings()
        {
            if (targetURLs.Length == 0) 
            {
                if (debugMode) Debug.LogWarning("[Loader] No URLs configured");
                return;
            }
            
            currentLoadIndex = 0;
            IsLoading = true;
            UpdateStatusIndicators();
            if (debugMode) Debug.Log($"[Loader] Starting load of {targetURLs.Length} URLs");
            LoadNextString();
        }

        private void LoadNextString()
        {
            if (currentLoadIndex >= targetURLs.Length)
            {
                IsLoading = false;
                UpdateStatusIndicators();
                if (debugMode) Debug.Log($"[Loader] Finished loading {loadedSegments.Length} URLs");
                return;
            }

            if (debugMode) Debug.Log($"[Loader] Loading URL {currentLoadIndex}: {targetURLs[currentLoadIndex]}");
            VRCStringDownloader.LoadUrl(targetURLs[currentLoadIndex], (IUdonEventReceiver)this);
        }

        public override void OnStringLoadSuccess(IVRCStringDownload result)
        {
            if (debugMode) Debug.Log($"[Loader] Successfully loaded URL {currentLoadIndex}");
            ProcessLoadedData(result.Result);
            loadStatuses[currentLoadIndex] = true;
            currentLoadIndex++;
            LoadNextString();
        }

        public override void OnStringLoadError(IVRCStringDownload result)
        {
            if (debugMode) Debug.LogError($"[Loader] Failed to load URL {currentLoadIndex}: {result.Error}");
            loadStatuses[currentLoadIndex] = false;
            currentLoadIndex++;
            LoadNextString();
        }

        private void ProcessLoadedData(string rawData)
        {
            if (currentLoadIndex >= loadedSegments.Length) return;

            string delimiter = currentLoadIndex < delimiters.Length ? 
                delimiters[currentLoadIndex] : "|";
            
            loadedSegments[currentLoadIndex] = !string.IsNullOrEmpty(rawData) ? 
                rawData.Split(new[] { delimiter }, System.StringSplitOptions.None) 
                : new string[0];

            if (debugMode) Debug.Log($"[Loader] Parsed {loadedSegments[currentLoadIndex].Length} segments from URL {currentLoadIndex}");
        }

        private void UpdateStatusIndicators()
        {
            if (loadingIndicator) loadingIndicator.SetActive(IsLoading);
            if (successIndicator) successIndicator.SetActive(AllLoadedSuccessfully());
            if (errorIndicator) errorIndicator.SetActive(HasErrors());
        }

        public bool AllLoadedSuccessfully()
        {
            foreach (bool status in loadStatuses)
                if (!status) return false;
            return true;
        }

        private bool HasErrors()
        {
            return !AllLoadedSuccessfully();
        }

        public string GetSegment(int urlIndex, int segmentIndex)
        {
            if (loadedSegments == null)
            {
                if (debugMode) Debug.LogError("[Loader] Segments array not initialized");
                return null;
            }

            if (urlIndex < 0 || urlIndex >= loadedSegments.Length)
            {
                if (debugMode) Debug.LogError($"[Loader] Invalid URL index {urlIndex}");
                return null;
            }

            string[] urlSegments = loadedSegments[urlIndex];
            if (urlSegments == null)
            {
                if (debugMode) Debug.LogError($"[Loader] No data loaded for URL index {urlIndex}");
                return null;
            }

            if (segmentIndex < 0 || segmentIndex >= urlSegments.Length)
            {
                if (debugMode) Debug.LogError($"[Loader] Invalid segment index {segmentIndex}");
                return null;
            }

            return urlSegments[segmentIndex];
        }

        public int GetSegmentCount(int urlIndex)
        {
            if (loadedSegments == null)
            {
                if (debugMode) Debug.LogError("[Loader] Segments array not initialized");
                return 0;
            }

            if (urlIndex < 0 || urlIndex >= loadedSegments.Length)
            {
                if (debugMode) Debug.LogError($"[Loader] Invalid URL index {urlIndex}");
                return 0;
            }

            string[] urlSegments = loadedSegments[urlIndex];
            return urlSegments != null ? urlSegments.Length : 0;
        }
    }
}