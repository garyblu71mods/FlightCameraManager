using System;
using UnityEngine;
using KSP.UI.Screens;

namespace Flight_Camera_Manager
{
    /// <summary>
    /// Main plugin class for Flight Camera Manager.
    /// Manages mod lifecycle, toolbar integration, and GUI coordination.
    /// </summary>
    [KSPAddon(KSPAddon.Startup.Flight, false)]
    public class FlightCameraManagerPlugin : MonoBehaviour
    {
        // Singleton instance
        public static FlightCameraManagerPlugin Instance { get; private set; }

        // Managers
        private ProfileManager profileManager;
        private InputHandler inputHandler;

        // GUI and toolbar
        private SettingsWindow settingsWindow;
        private ApplicationLauncherButton toolbarButton;

        // State tracking
        private bool isToggledToFavorite = false;
        private bool wasRightMouseButtonPressed = false;
        private CameraState savedFavoriteState;
        private bool firstOffAfterToggle = false;
        private bool stateAInitializedOnLoad = false;

        // Toolbar icons
        private Texture2D iconON;
        private Texture2D iconOFF;

        // Debug logging
        private const string LogTag = "[FCM]";

        void Awake()
        {
            // Ensure only one instance exists
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        void Start()
        {
            try
            {
                // Reset toggle state on scene load
                isToggledToFavorite = false;
                wasRightMouseButtonPressed = false;
                firstOffAfterToggle = true;  // ← Gotowy na pierwszy OFF

                // Initialize profile manager
                string gameDataPath = KSPUtil.ApplicationRootPath + "GameData";
                profileManager = new ProfileManager(gameDataPath);

                // Initialize input handler
                inputHandler = new InputHandler();
                inputHandler.SetToggleKeyPressedCallback(OnToggleKeyPressed);

                // Initialize the settings window
                settingsWindow = gameObject.AddComponent<SettingsWindow>();
                settingsWindow.Initialize(profileManager, inputHandler);

                // Register toolbar button
                RegisterToolbarButton();
            }
            catch (Exception e)
            {
                Debug.LogError($"{LogTag} Error during startup: {e.Message}\n{e.StackTrace}");
            }
        }

        void OnDestroy()
        {
            // Unregister toolbar button
            UnregisterToolbarButton();

            // Clean up settings window
            if (settingsWindow != null)
            {
                Destroy(settingsWindow);
            }

            // Clear singleton
            if (Instance == this)
            {
                Instance = null;
            }
        }

        void Update()
        {
            // Initialize State A on first frame after load
            if (!stateAInitializedOnLoad)
            {
                stateAInitializedOnLoad = true;
                var currentProfile = profileManager?.CurrentProfile;
                if (currentProfile != null && currentProfile.HasFavoriteCamera)
                {
                    currentProfile.PreviousCameraState = CameraAdapter.GetCameraState();
                }
            }

            // Process input (key assignment and toggle key detection)
            if (profileManager != null && inputHandler != null)
            {
                inputHandler.Update(profileManager.CurrentProfile);
            }

            // Rubberband: Monitor right mouse button
            if (isToggledToFavorite && profileManager?.CurrentProfile?.RubberbandEnabled == true)
            {
                bool isRightMousePressed = Input.GetMouseButton(1);

                if (isRightMousePressed && !wasRightMouseButtonPressed)
                {
                    // PPM pressed - save current favorite state for restore
                    wasRightMouseButtonPressed = true;
                    savedFavoriteState = profileManager.CurrentProfile.FavoriteCameraState.Clone();
                }
                else if (!isRightMousePressed && wasRightMouseButtonPressed)
                {
                    // PPM released - restore favorite camera position
                    wasRightMouseButtonPressed = false;
                    CameraAdapter.SetCameraState(savedFavoriteState);
                }
            }
        }

        /// <summary>
        /// Load a texture from a PNG file using GameDatabase after ensuring proper path.
        /// Falls back to directly loading if needed.
        /// </summary>
        private Texture2D LoadTextureFromFile(string filePath)
        {
            try
            {
                if (!System.IO.File.Exists(filePath))
                {
                    return null;
                }

                // Get relative path from GameData
                string gameDataPath = KSPUtil.ApplicationRootPath + "GameData/";
                string relativePath = filePath.Replace(gameDataPath, "").Replace("\\", "/").Replace(".png", "");

                Texture2D texture = GameDatabase.Instance.GetTexture(relativePath, false);
                if (texture != null)
                {
                    return texture;
                }

                return null;
            }
            catch (Exception ex)
            {
                Debug.LogError($"{LogTag} Error loading texture: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Checks if current camera position matches favorite (with tolerance).
        /// </summary>
        private bool IsCameraAtFavorite(CameraState current, CameraState favorite)
        {
            const float tolerance = 5f; // 5° tolerance

            if (current == null || favorite == null)
                return false;

            float headingDiff = Mathf.Abs(current.Heading - favorite.Heading);
            // Handle wraparound (359° vs 1° = 2° difference)
            if (headingDiff > 180f)
                headingDiff = 360f - headingDiff;

            bool headingMatch = headingDiff < tolerance;
            bool pitchMatch = Mathf.Abs(current.Pitch - favorite.Pitch) < tolerance;

            return headingMatch && pitchMatch;
        }

        /// <summary>
        /// Called when the assigned toggle key is pressed.
        /// </summary>
        private void OnToggleKeyPressed()
        {
            try
            {
                var currentProfile = profileManager?.CurrentProfile;
                if (currentProfile == null || !currentProfile.IsEnabled)
                {
                    return;
                }

                if (!currentProfile.HasFavoriteCamera)
                {
                    return;
                }

                // Get current camera position
                var currentCameraState = CameraAdapter.GetCameraState();
                bool isAtFavorite = IsCameraAtFavorite(currentCameraState, currentProfile.FavoriteCameraState);

                // When Rubberband OFF + Always 180° ON: base toggle on actual position, not flag
                if (!currentProfile.RubberbandEnabled && currentProfile.Always180Enabled)
                {
                    if (isAtFavorite)
                    {
                        // At favorite → go to 180°
                        float oppositHeading = (currentProfile.FavoriteCameraState.Heading + 180f) % 360f;
                        var oppositeState = new CameraState
                        {
                            Heading = oppositHeading,
                            Pitch = currentProfile.FavoriteCameraState.Pitch,
                            Distance = currentProfile.FavoriteCameraState.Distance
                        };
                        CameraAdapter.SetCameraState(oppositeState);
                        isToggledToFavorite = false;
                    }
                    else
                    {
                        // Not at favorite → go to favorite
                        currentProfile.PreviousCameraState = currentCameraState;
                        CameraAdapter.SetCameraState(currentProfile.FavoriteCameraState);
                        isToggledToFavorite = true;
                        firstOffAfterToggle = false;
                    }
                    UpdateToolbarButtonIcon();
                }
                else
                {
                    // Standard toggle logic (Rubberband enabled or Always180 disabled)
                    if (isToggledToFavorite)
                    {
                        if (firstOffAfterToggle)
                        {
                            // First OFF after toggle
                            if (currentProfile.Always180Enabled)
                            {
                                // Always 180° mode - go to 180° 
                            float oppositHeading = (currentProfile.FavoriteCameraState.Heading + 180f) % 360f;
                            var oppositeState = new CameraState
                            {
                                Heading = oppositHeading,
                                Pitch = currentProfile.FavoriteCameraState.Pitch,
                                Distance = currentProfile.FavoriteCameraState.Distance
                            };
                            CameraAdapter.SetCameraState(oppositeState);
                        }
                        else
                        {
                            // Normal mode - restore to the position saved at ON (State A)
                            if (currentProfile.PreviousCameraState != null)
                            {
                                CameraAdapter.SetCameraState(currentProfile.PreviousCameraState);
                            }
                        }
                        // DO NOT update PreviousCameraState here - it should remain as State A from ON
                        firstOffAfterToggle = false;
                        isToggledToFavorite = false;
                        UpdateToolbarButtonIcon();
                    }
                    else
                    {
                        // Subsequent OFF
                        if (currentProfile.Always180Enabled)
                        {
                            // Always 180° mode - go to 180° every time
                            float oppositHeading = (currentProfile.FavoriteCameraState.Heading + 180f) % 360f;
                            var oppositeState = new CameraState
                            {
                                Heading = oppositHeading,
                                Pitch = currentProfile.FavoriteCameraState.Pitch,
                                Distance = currentProfile.FavoriteCameraState.Distance
                            };
                            CameraAdapter.SetCameraState(oppositeState);
                        }
                        else
                        {
                            // Normal mode - restore to the position saved at last ON (State A)
                            if (currentProfile.PreviousCameraState != null)
                            {
                                CameraAdapter.SetCameraState(currentProfile.PreviousCameraState);
                            }
                        }
                        isToggledToFavorite = false;
                        UpdateToolbarButtonIcon();
                    }
                }
                else
                {
                    // Before switching to favorite, save CURRENT camera state
                    // This will be used when user presses OFF
                    currentProfile.PreviousCameraState = CameraAdapter.GetCameraState();
                    CameraAdapter.SetCameraState(currentProfile.FavoriteCameraState);
                    isToggledToFavorite = true;
                    firstOffAfterToggle = true;
                    // Nie zmieniaj firstOffAfterToggle - będzie użyty w następnym OFF
                    UpdateToolbarButtonIcon();
                }
            }
            }
            catch (Exception e)
            {
                Debug.LogError($"{LogTag} Error handling toggle key: {e.Message}");
            }
            finally
            {
                // Always save profile after toggle
                if (profileManager != null)
                {
                    profileManager.SaveProfile();
                }
            }
        }

        /// <summary>
        /// Registers the mod's button with the KSP Application Launcher.
        /// </summary>
        private void RegisterToolbarButton()
        {
            if (toolbarButton != null)
            {
                Debug.LogWarning($"{LogTag} Toolbar button already registered");
                return;
            }

            try
            {
                // Load icons from PluginData folder directly (GameDatabase doesn't scan PluginData)
                Debug.Log($"{LogTag} Attempting to load icons from disk...");

                // Build full file paths
                string gameDataPath = KSPUtil.ApplicationRootPath + "GameData/";
                string iconOffFilePath = System.IO.Path.Combine(gameDataPath, "FlightCameraManager/FCM_OFF.png");
                string iconOnFilePath = System.IO.Path.Combine(gameDataPath, "FlightCameraManager/FCM_ON.png");

                // Try to load via GameDatabase (which scans main FlightCameraManager folder)
                iconOFF = LoadTextureFromFile(iconOffFilePath);
                iconON = LoadTextureFromFile(iconOnFilePath);

                // Fallback to generated icon if files not found
                if (iconOFF == null)
                {
                    iconOFF = CreateDefaultIcon(new Color(1.0f, 0.3f, 0.3f, 1.0f)); // Red for OFF
                    Debug.LogWarning($"{LogTag} FCM_OFF icon not found, using default red icon");
                }
                if (iconON == null)
                {
                    iconON = CreateDefaultIcon(new Color(0.3f, 1.0f, 0.3f, 1.0f)); // Green for ON
                    Debug.LogWarning($"{LogTag} FCM_ON icon not found, using default green icon");
                }

                // Start with OFF icon since toggle is initially off
                Texture2D currentIcon = iconOFF;

                // Create the button
                toolbarButton = ApplicationLauncher.Instance.AddModApplication(
                    onTrue: OnToolbarButtonEnabled,
                    onFalse: OnToolbarButtonDisabled,
                    onHover: null,
                    onHoverOut: null,
                    onEnable: null,
                    onDisable: null,
                    visibleInScenes: ApplicationLauncher.AppScenes.FLIGHT,
                    texture: currentIcon);

                Debug.Log($"{LogTag} Toolbar button registered successfully");
            }
            catch (Exception e)
            {
                Debug.LogError($"{LogTag} Failed to register toolbar button: {e.Message}");
            }
        }

        /// <summary>
        /// Creates a default icon texture when PluginData icons are not available.
        /// </summary>
        private Texture2D CreateDefaultIcon(Color color)
        {
            Texture2D icon = new Texture2D(24, 24, TextureFormat.RGBA32, false);
            for (int i = 0; i < icon.width * icon.height; i++)
            {
                icon.SetPixel(i % icon.width, i / icon.width, color);
            }
            icon.Apply();
            return icon;
        }

        /// <summary>
        /// Updates the toolbar button icon based on toggle state.
        /// </summary>
        private void UpdateToolbarButtonIcon()
        {
            if (toolbarButton == null || iconON == null || iconOFF == null)
                return;

            Texture2D newIcon = isToggledToFavorite ? iconON : iconOFF;
            toolbarButton.SetTexture(newIcon);
        }

        /// <summary>
        /// Unregisters the mod's button from the KSP Application Launcher.
        /// </summary>
        private void UnregisterToolbarButton()
        {
            if (toolbarButton == null)
            {
                return;
            }

            try
            {
                ApplicationLauncher.Instance.RemoveModApplication(toolbarButton);
                toolbarButton = null;
                Debug.Log($"{LogTag} Toolbar button unregistered");
            }
            catch (Exception e)
            {
                Debug.LogError($"{LogTag} Failed to unregister toolbar button: {e.Message}");
            }
        }

        /// <summary>
        /// Called when the toolbar button is clicked (enabled).
        /// </summary>
        private void OnToolbarButtonEnabled()
        {
            Debug.Log($"{LogTag} Toolbar button clicked - opening settings window");
            if (settingsWindow != null)
            {
                settingsWindow.ShowWindow();
            }
        }

        /// <summary>
        /// Called when the toolbar button is toggled off (disabled).
        /// </summary>
        private void OnToolbarButtonDisabled()
        {
            Debug.Log($"{LogTag} Toolbar button disabled - closing settings window");
            if (settingsWindow != null)
            {
                settingsWindow.HideWindow();
            }
        }
    }
}
