using System;
using System.IO;
using UnityEngine;

namespace Flight_Camera_Manager
{
    /// <summary>
    /// Manages the global camera profile and handles configuration persistence.
    /// Single profile system - one configuration used for all flights.
    /// </summary>
    public class ProfileManager
    {
        private const string LogTag = "[FCM]";
        private const string ProfileFileName = "FlightCameraManagerGlobal.txt";

        private CameraProfile globalProfile;
        private string gameDataPath;
        private string profilePath;

        public CameraProfile CurrentProfile => globalProfile;

        /// <summary>
        /// Creates a new ProfileManager and loads the global profile from config file.
        /// </summary>
        public ProfileManager(string gameDataPath)
        {
            this.gameDataPath = gameDataPath;
            this.profilePath = Path.Combine(gameDataPath, "FlightCameraManager", "Plugins", ProfileFileName);

            LoadProfile();

            if (globalProfile == null)
            {
                CreateDefaultProfile();
            }
        }

        /// <summary>
        /// Creates the default global profile.
        /// </summary>
        private void CreateDefaultProfile()
        {
            globalProfile = new CameraProfile("Global");
            globalProfile.IsEnabled = true;
            globalProfile.CameraMode = "LOCKED";
            globalProfile.ToggleKey = KeyCode.None;
            globalProfile.RubberbandEnabled = true;
            globalProfile.Always180Enabled = false;
            SaveProfile();
        }

        /// <summary>
        /// Loads the global profile from file.
        /// </summary>
        private void LoadProfile()
        {
            if (!File.Exists(profilePath))
            {
                return;
            }

            try
            {
                using (StreamReader reader = new StreamReader(profilePath))
                {
                    globalProfile = new CameraProfile("Global");
                    string line;

                    while ((line = reader.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        if (line.StartsWith("ENABLED:"))
                        {
                            globalProfile.IsEnabled = bool.Parse(line.Substring("ENABLED:".Length));
                        }
                        else if (line.StartsWith("CAMERA_MODE:"))
                        {
                            globalProfile.CameraMode = line.Substring("CAMERA_MODE:".Length);
                        }
                        else if (line.StartsWith("TOGGLE_KEY:"))
                        {
                            string keyStr = line.Substring("TOGGLE_KEY:".Length);
                            if (System.Enum.TryParse<KeyCode>(keyStr, out KeyCode key))
                            {
                                globalProfile.ToggleKey = key;
                            }
                        }
                        else if (line.StartsWith("RUBBERBAND:"))
                        {
                            globalProfile.RubberbandEnabled = bool.Parse(line.Substring("RUBBERBAND:".Length));
                        }
                        else if (line.StartsWith("ALWAYS_180:"))
                        {
                            globalProfile.Always180Enabled = bool.Parse(line.Substring("ALWAYS_180:".Length));
                        }
                        else if (line.StartsWith("FAVORITE_HEADING:"))
                        {
                            if (globalProfile.FavoriteCameraState == null)
                            {
                                globalProfile.FavoriteCameraState = new CameraState();
                            }

                            if (float.TryParse(line.Substring("FAVORITE_HEADING:".Length), out float heading))
                            {
                                globalProfile.FavoriteCameraState.Heading = heading;
                            }
                        }
                        else if (line.StartsWith("FAVORITE_PITCH:"))
                        {
                            if (globalProfile.FavoriteCameraState == null)
                            {
                                globalProfile.FavoriteCameraState = new CameraState();
                            }

                            if (float.TryParse(line.Substring("FAVORITE_PITCH:".Length), out float pitch))
                            {
                                globalProfile.FavoriteCameraState.Pitch = pitch;
                            }
                        }
                        else if (line.StartsWith("FAVORITE_DISTANCE:"))
                        {
                            if (globalProfile.FavoriteCameraState == null)
                            {
                                globalProfile.FavoriteCameraState = new CameraState();
                            }

                            if (float.TryParse(line.Substring("FAVORITE_DISTANCE:".Length), out float distance))
                            {
                                globalProfile.FavoriteCameraState.Distance = distance;
                            }
                        }
                        else if (line.StartsWith("HAS_FAVORITE:"))
                        {
                            globalProfile.HasFavoriteCamera = bool.Parse(line.Substring("HAS_FAVORITE:".Length));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"{LogTag} Error loading profile: {e.Message}");
                globalProfile = null;
            }
        }

        /// <summary>
        /// Saves the global profile to file.
        /// </summary>
        public void SaveProfile()
        {
            if (globalProfile == null)
                return;

            try
            {
                string directoryPath = Path.GetDirectoryName(profilePath);
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                using (StreamWriter writer = new StreamWriter(profilePath, false))
                {
                    writer.WriteLine($"ENABLED:{globalProfile.IsEnabled}");
                    writer.WriteLine($"CAMERA_MODE:{globalProfile.CameraMode}");
                    writer.WriteLine($"TOGGLE_KEY:{globalProfile.ToggleKey}");
                    writer.WriteLine($"RUBBERBAND:{globalProfile.RubberbandEnabled}");
                    writer.WriteLine($"ALWAYS_180:{globalProfile.Always180Enabled}");

                    if (globalProfile.HasFavoriteCamera && globalProfile.FavoriteCameraState != null)
                    {
                        writer.WriteLine($"FAVORITE_HEADING:{globalProfile.FavoriteCameraState.Heading}");
                        writer.WriteLine($"FAVORITE_PITCH:{globalProfile.FavoriteCameraState.Pitch}");
                        writer.WriteLine($"FAVORITE_DISTANCE:{globalProfile.FavoriteCameraState.Distance}");
                    }

                    writer.WriteLine($"HAS_FAVORITE:{globalProfile.HasFavoriteCamera}");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"{LogTag} Error saving profile: {e.Message}");
            }
        }

        /// <summary>
        /// Alias for SaveProfile for compatibility.
        /// </summary>
        public void SaveCurrentProfile()
        {
            SaveProfile();
        }
    }
}
