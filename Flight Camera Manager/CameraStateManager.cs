using System;
using UnityEngine;

namespace Flight_Camera_Manager
{
    /// <summary>
    /// Manages camera state transitions, including saving/restoring camera configurations
    /// and handling the toggle between favorite and previous camera views.
    /// </summary>
    public class CameraStateManager
    {
        private const string LogTag = "[FCM]";

        /// <summary>
        /// Captures the current camera state from the flight camera.
        /// </summary>
        public static CameraState CaptureCurrentCamera()
        {
            try
            {
                var state = CameraAdapter.GetCameraState();
                return state;
            }
            catch (Exception e)
            {
                Debug.LogError($"{LogTag} Error capturing camera state: {e.Message}");
                return new CameraState();
            }
        }

        /// <summary>
        /// Restores a previously saved camera state.
        /// </summary>
        public static bool RestoreCameraState(CameraState state)
        {
            try
            {
                if (state == null)
                {
                    Debug.LogWarning($"{LogTag} Cannot restore null camera state");
                    return false;
                }

                CameraAdapter.SetCameraState(state);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"{LogTag} Error restoring camera state: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// Gets the index of a profile by name within a list.
        /// </summary>
        public static int GetProfileIndex(CameraProfile profile, System.Collections.Generic.List<CameraProfile> profiles)
        {
            return profiles.IndexOf(profile);
        }

        /// <summary>
        /// Toggles between favorite and previous camera states.
        /// If currently on favorite, restores the previous camera state.
        /// If not on favorite, switches to the favorite camera state.
        /// </summary>
        public static void ToggleCameraState(CameraProfile profile)
        {
            try
            {
                if (profile == null)
                {
                    Debug.LogWarning($"{LogTag} Cannot toggle camera state for null profile");
                    return;
                }

                // If we have a favorite camera state, toggle to/from it
                if (profile.HasFavoriteCamera)
                {
                    // Get current camera state
                    CameraState currentState = CameraAdapter.GetCameraState();

                    // If we're already on the favorite, restore the previous state
                    if (profile.FavoriteCameraState != null &&
                        Math.Abs(currentState.Heading - profile.FavoriteCameraState.Heading) < 0.01f &&
                        Math.Abs(currentState.Pitch - profile.FavoriteCameraState.Pitch) < 0.01f)
                    {
                        // Restore the previous camera state
                        if (profile.PreviousCameraState != null)
                        {
                            RestoreCameraState(profile.PreviousCameraState);
                        }
                    }
                    else
                    {
                        // Switch to favorite camera state
                        RestoreCameraState(profile.FavoriteCameraState);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"{LogTag} Error toggling camera state: {e.Message}");
            }
        }

        /// <summary>
        /// Saves the current camera state as the favorite for the profile.
        /// </summary>
        public static void SaveFavoriteCamera(CameraProfile profile)
        {
            try
            {
                if (profile == null)
                {
                    Debug.LogWarning($"{LogTag} Cannot save favorite camera for null profile");
                    return;
                }

                profile.FavoriteCameraState = CaptureCurrentCamera();
            }
            catch (Exception e)
            {
                Debug.LogError($"{LogTag} Error saving favorite camera: {e.Message}");
            }
        }
    }
}
