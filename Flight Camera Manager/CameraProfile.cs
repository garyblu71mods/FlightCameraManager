using System;
using UnityEngine;

namespace Flight_Camera_Manager
{
    /// <summary>
    /// Represents a single camera profile with all saved settings.
    /// </summary>
    [Serializable]
    public class CameraProfile
    {
        /// <summary>
        /// Name of the profile (e.g., "Dogfight Profile 1").
        /// </summary>
        public string ProfileName;

        /// <summary>
        /// Whether this profile is currently enabled.
        /// </summary>
        public bool IsEnabled;

        /// <summary>
        /// Selected camera mode for this profile (e.g., "LOCK", "CHASE", "AUTO").
        /// </summary>
        public string CameraMode;

        /// <summary>
        /// Assigned toggle key code (KeyCode enum value).
        /// </summary>
        public KeyCode ToggleKey;

        /// <summary>
        /// Saved favorite camera configuration.
        /// </summary>
        public CameraState FavoriteCameraState;

        /// <summary>
        /// Camera state captured before switching to favorite (for toggle-back).
        /// </summary>
        [NonSerialized]
        public CameraState PreviousCameraState;

        /// <summary>
        /// Whether we have a valid favorite camera state saved.
        /// </summary>
        public bool HasFavoriteCamera;

        /// <summary>
        /// Enable/disable rubberband (toggle back to previous position).
        /// </summary>
        public bool RubberbandEnabled = true;

        /// <summary>
        /// When enabled, OFF always restores to 180°. When disabled, OFF restores to last position (State A).
        /// </summary>
        public bool Always180Enabled = false;

        public CameraProfile()
        {
            ProfileName = "Unnamed Profile";
            IsEnabled = true;
            CameraMode = "LOCKED";  // Always LOCKED
            ToggleKey = KeyCode.None;
            FavoriteCameraState = new CameraState();
            PreviousCameraState = new CameraState();
            HasFavoriteCamera = false;
        }

        public CameraProfile(string name) : this()
        {
            ProfileName = name;
        }

        /// <summary>
        /// Creates a deep copy of this profile.
        /// </summary>
        public CameraProfile Clone()
        {
            var clone = new CameraProfile(ProfileName)
            {
                IsEnabled = IsEnabled,
                CameraMode = CameraMode,
                ToggleKey = ToggleKey,
                HasFavoriteCamera = HasFavoriteCamera
            };

            if (FavoriteCameraState != null)
            {
                clone.FavoriteCameraState = FavoriteCameraState.Clone();
            }

            if (PreviousCameraState != null)
            {
                clone.PreviousCameraState = PreviousCameraState.Clone();
            }

            return clone;
        }

        public override string ToString()
        {
            return $"CameraProfile[{ProfileName}, Enabled={IsEnabled}, Mode={CameraMode}, ToggleKey={ToggleKey}]";
        }
    }

    /// <summary>
    /// Captures the current state of the camera.
    /// Contains all properties that can be read/written for camera control.
    /// </summary>
    [Serializable]
    public class CameraState
    {
        /// <summary>
        /// Camera zoom/distance (varies by camera mode).
        /// </summary>
        public float Distance;

        /// <summary>
        /// Camera heading/yaw in degrees.
        /// </summary>
        public float Heading;

        /// <summary>
        /// Camera pitch (up/down rotation) in degrees.
        /// </summary>
        public float Pitch;

        /// <summary>
        /// Camera roll (if supported).
        /// </summary>
        public float Roll;

        /// <summary>
        /// Horizontal offset from vessel center.
        /// </summary>
        public float HorizontalOffset;

        /// <summary>
        /// Vertical offset from vessel center.
        /// </summary>
        public float VerticalOffset;

        public CameraState()
        {
            Distance = 0f;
            Heading = 0f;
            Pitch = 0f;
            Roll = 0f;
            HorizontalOffset = 0f;
            VerticalOffset = 0f;
        }

        /// <summary>
        /// Creates a deep copy of this camera state.
        /// </summary>
        public CameraState Clone()
        {
            return new CameraState
            {
                Distance = Distance,
                Heading = Heading,
                Pitch = Pitch,
                Roll = Roll,
                HorizontalOffset = HorizontalOffset,
                VerticalOffset = VerticalOffset
            };
        }

        public override string ToString()
        {
            return $"CameraState[Distance={Distance}, Heading={Heading}, Pitch={Pitch}]";
        }
    }
}
