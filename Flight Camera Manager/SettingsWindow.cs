using System;
using System.Collections.Generic;
using UnityEngine;

namespace Flight_Camera_Manager
{
    /// <summary>
    /// Manages the Flight Camera Manager GUI using Unity IMGUI.
    /// </summary>
    public class SettingsWindow : MonoBehaviour
    {
        // Window state
        private bool windowVisible = false;
        private Rect windowRect = new Rect(100, 100, 380, 450);
        private const int windowId = 8374921;

        // Managers
        private ProfileManager profileManager;
        private InputHandler inputHandler;

        // GUI state
        private Vector2 scrollPosition = Vector2.zero;
        private string statusMessage = "Ready";
        private float statusMessageTimeout = 0f;

        // Camera mode options
        private string[] cameraModes = { "CHASE", "LOCK", "AUTO" };
        private int selectedCameraMode = 0;

        // Debug logging
        private const string LogTag = "[FCM]";

        /// <summary>
        /// Initializes the settings window with references to manager objects.
        /// </summary>
        public void Initialize(ProfileManager profileMgr, InputHandler inputMgr)
        {
            profileManager = profileMgr;
            inputHandler = inputMgr;
            Debug.Log($"{LogTag} SettingsWindow initialized with managers");
        }

        void OnGUI()
        {
            if (!windowVisible)
                return;

            // Draw the main window
            windowRect = GUILayout.Window(windowId, windowRect, DrawWindow, "Flight Camera Manager", GUILayout.Width(380), GUILayout.Height(450));
        }

        void Update()
        {
            // Update status message timeout
            if (statusMessageTimeout > 0)
            {
                statusMessageTimeout -= Time.deltaTime;
            }
        }

        /// <summary>
        /// Draws all GUI elements inside the window.
        /// </summary>
        private void DrawWindow(int windowID)
        {
            try
            {
                if (profileManager == null)
                {
                    GUILayout.Label("ProfileManager not initialized", GUILayout.Height(20));
                    GUI.DragWindow(new Rect(0, 0, windowRect.width, 20));
                    return;
                }

                using (var scrollView = new GUILayout.ScrollViewScope(scrollPosition, GUILayout.ExpandHeight(true)))
                {
                    scrollPosition = scrollView.scrollPosition;

                    // Settings section
                    DrawSettingsSection();
                    GUILayout.Space(10);

                    // Camera controls section
                    DrawCameraControlsSection();
                    GUILayout.Space(10);

                    // Status area
                    DrawStatusArea();
                }

                // Allow dragging the window
                GUI.DragWindow(new Rect(0, 0, windowRect.width, 20));
            }
            catch (Exception e)
            {
                Debug.LogError($"{LogTag} Error drawing settings window: {e.Message}\n{e.StackTrace}");
                GUILayout.Label($"Error: {e.Message}");
            }
        }

        /// <summary>
        /// Draws the profile management section.
        /// </summary>
        /// <summary>
        /// Draws the global settings section.
        /// </summary>
        private void DrawSettingsSection()
        {
            if (profileManager.CurrentProfile == null)
                return;

            var profile = profileManager.CurrentProfile;

            GUILayout.Label("Settings", new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold });
            GUILayout.Space(5);

            // Enabled/Disabled toggle
            GUILayout.BeginHorizontal();
            GUILayout.Label("Enabled:", GUILayout.Width(100));
            profile.IsEnabled = GUILayout.Toggle(profile.IsEnabled, profile.IsEnabled ? "ON" : "OFF", GUILayout.Width(50));
            GUILayout.EndHorizontal();
            GUILayout.Space(5);

            // Camera mode - always LOCKED
            GUILayout.BeginHorizontal();
            GUILayout.Label("Camera Mode: LOCKED", GUILayout.Width(200));
            profile.CameraMode = "LOCKED";
            GUILayout.EndHorizontal();
            GUILayout.Space(5);

            // Toggle key assignment
            GUILayout.BeginHorizontal();
            GUILayout.Label("Toggle Key:", GUILayout.Width(100));

            string keyDisplay = profile.ToggleKey == KeyCode.None ? "[Not Assigned]" : profile.ToggleKey.ToString();
            GUILayout.Label(keyDisplay, new GUIStyle(GUI.skin.label) { normal = { textColor = Color.yellow } }, GUILayout.ExpandWidth(true));

            GUILayout.EndHorizontal();
            GUILayout.Space(5);

            // Assign toggle key button
            if (inputHandler.IsAssigningKey)
            {
                if (GUILayout.Button("Press any key... (ESC to cancel)", GUILayout.Height(25)))
                {
                    // Just display feedback
                }
            }
            else
            {
                if (GUILayout.Button("Assign Toggle Key", GUILayout.Height(25)))
                {
                    inputHandler.StartKeyAssignment(OnKeyAssigned);
                }
            }
        }

        /// <summary>
        /// Draws the camera controls section.
        /// </summary>
        private void DrawCameraControlsSection()
        {
            if (profileManager.CurrentProfile == null)
                return;

            GUILayout.Label("Camera Controls", new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold });
            GUILayout.Space(5);

            // Center camera button
            if (GUILayout.Button("Center Camera", GUILayout.Height(25)))
            {
                if (CameraAdapter.CenterCamera())
                {
                    SetStatusMessage("Camera centered");
                }
                else
                {
                    SetStatusMessage("Failed to center camera");
                }
            }
            GUILayout.Space(5);

            // Save favorite camera button
            var profile = profileManager.CurrentProfile;
            if (GUILayout.Button("Save Favorite Camera", GUILayout.Height(25)))
            {
                profile.FavoriteCameraState = CameraAdapter.GetCameraState();
                profile.HasFavoriteCamera = true;
                Debug.Log($"[FCM] Saved favorite camera: heading={profile.FavoriteCameraState.Heading:F2}°, pitch={profile.FavoriteCameraState.Pitch:F2}°");
                profileManager.SaveCurrentProfile();
                SetStatusMessage("Favorite camera saved");
            }
            GUILayout.Space(5);

            // Always 180° checkbox
            if (profile.HasFavoriteCamera)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label("Always 180°:", GUILayout.Width(100));
                bool always180 = profile.Always180Enabled;
                bool newAlways180State = GUILayout.Toggle(always180, always180 ? "ON" : "OFF", GUILayout.Width(50));
                if (newAlways180State != always180)
                {
                    profile.Always180Enabled = newAlways180State;
                    profileManager.SaveCurrentProfile();
                    Debug.Log($"{LogTag} Always 180° mode: {(newAlways180State ? "ENABLED" : "DISABLED")}");
                }
                GUILayout.EndHorizontal();
            }
            GUILayout.Space(5);

            // Rubberband toggle button
            if (profile.HasFavoriteCamera)
            {
                bool rubberBandEnabled = profile.RubberbandEnabled;
                GUILayout.BeginHorizontal();
                GUILayout.Label("Rubberband:", GUILayout.Width(100));
                bool newRubberBandState = GUILayout.Toggle(rubberBandEnabled, profile.RubberbandEnabled ? "ON" : "OFF", GUILayout.Width(50));
                if (newRubberBandState != rubberBandEnabled)
                {
                    profile.RubberbandEnabled = newRubberBandState;
                    profileManager.SaveCurrentProfile();
                }
                GUILayout.EndHorizontal();
            }
            GUILayout.Space(5);

            // Display favorite camera info
            if (profile.HasFavoriteCamera)
            {
                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.Label("Saved Favorite:", new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold });
                GUILayout.Label($"Distance: {profile.FavoriteCameraState.Distance:F1}");
                GUILayout.Label($"Heading: {profile.FavoriteCameraState.Heading:F1}°");
                GUILayout.Label($"Pitch: {profile.FavoriteCameraState.Pitch:F1}°");
                GUILayout.EndVertical();
            }
        }

        /// <summary>
        /// Draws the status area at the bottom of the window.
        /// </summary>
        private void DrawStatusArea()
        {
            GUILayout.Label("Status:", new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Italic });

            string displayStatus = statusMessageTimeout > 0 ? statusMessage : "Ready";
            GUILayout.TextArea(displayStatus, GUILayout.Height(40));

            // Save button
            if (profileManager.CurrentProfile != null)
            {
                if (GUILayout.Button("Save Profile", GUILayout.Height(25)))
                {
                    profileManager.SaveCurrentProfile();
                    SetStatusMessage("Profile saved");
                }
            }
        }

        /// <summary>
        /// Callback when a toggle key is assigned.
        /// </summary>
        private void OnKeyAssigned(KeyCode key)
        {
            if (profileManager.CurrentProfile != null)
            {
                profileManager.CurrentProfile.ToggleKey = key;
                profileManager.SaveCurrentProfile();
                SetStatusMessage($"Toggle key set to: {key}");
            }
        }

        /// <summary>
        /// Sets a temporary status message.
        /// </summary>
        private void SetStatusMessage(string message)
        {
            statusMessage = message;
            statusMessageTimeout = 3.0f;
            Debug.Log($"{LogTag} Status: {message}");
        }

        /// <summary>
        /// Shows the settings window.
        /// </summary>
        public void ShowWindow()
        {
            windowVisible = true;
            Debug.Log($"{LogTag} Settings window shown");
        }

        /// <summary>
        /// Hides the settings window.
        /// </summary>
        public void HideWindow()
        {
            windowVisible = false;
            Debug.Log($"{LogTag} Settings window hidden");
        }

        /// <summary>
        /// Toggles the visibility of the settings window.
        /// </summary>
        public void ToggleWindow()
        {
            windowVisible = !windowVisible;
            Debug.Log($"{LogTag} Settings window toggled: {(windowVisible ? "visible" : "hidden")}");
        }

        public bool IsWindowVisible => windowVisible;
    }

    /// <summary>
    /// Helper class to mimic EditorGUILayout functions using regular GUILayout.
    /// </summary>
    internal static class EditorGUILayoutHelper
    {
        public static int Popup(int selectedIndex, string[] displayedOptions, params GUILayoutOption[] options)
        {
            // Simple popup implementation using buttons
            if (GUILayout.Button(selectedIndex >= 0 && selectedIndex < displayedOptions.Length 
                ? displayedOptions[selectedIndex] 
                : "Select...", options))
            {
                // For simplicity, cycle through options
                return (selectedIndex + 1) % displayedOptions.Length;
            }
            return selectedIndex;
        }
    }
}
