using UnityEngine;
using System;

namespace Flight_Camera_Manager
{
    public class CameraAdapter
    {
        public const string LogTag = "[FCM]";

        public enum CameraModeType
        {
            Locked,
            Free,
            Orbital,
            Auto
        }

        public static CameraState GetCameraState()
        {
            var state = new CameraState();

            try
            {
                if (FlightCamera.fetch == null || FlightCamera.fetch.transform == null)
                {
                    return state;
                }

                var cam = FlightCamera.fetch;
                var camType = cam.GetType();

                state.Distance = cam.Distance;

                var camHdgField = camType.GetField("camHdg",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                var camPitchField = camType.GetField("camPitch",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

                if (camHdgField != null)
                {
                    float rawHeading = (float)camHdgField.GetValue(cam);

                    // camHdg jest w RADIANACH - konwertuj na stopnie
                    float headingDegrees = rawHeading * Mathf.Rad2Deg;

                    // Normalizuj do 0-360 (bez modulo aby zachować precyzję)
                    while (headingDegrees < 0f)
                        headingDegrees += 360f;
                    while (headingDegrees >= 360f)
                        headingDegrees -= 360f;

                    state.Heading = headingDegrees;
                }

                if (camPitchField != null)
                {
                    state.Pitch = (float)camPitchField.GetValue(cam);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"{LogTag} GetCameraState error: {e.Message}");
            }

            return state;
        }

        public static bool SetCameraState(CameraState state)
        {
            try
            {
                if (FlightCamera.fetch == null || FlightGlobals.ActiveVessel == null)
                {
                    Debug.LogWarning($"{LogTag} FlightCamera or ActiveVessel not available");
                    return false;
                }

                // First position camera with correct heading/pitch
                if (state.HorizontalOffset > 0.01f || state.Heading != 0 || state.Pitch != 0)
                {
                    PositionCameraWithHeadingPitch(FlightGlobals.ActiveVessel, state.Heading, state.Pitch, state.Distance);
                }

                // Then set to LOCKED mode only if not already in LOCKED
                string currentMode = GetCameraMode();
                if (currentMode != "LOCKED")
                {
                    SetCameraMode("LOCKED");
                }

                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"{LogTag} SetCameraState error: {e.Message}");
                return false;
            }
        }

        public static bool CenterCamera()
        {
            try
            {
                if (FlightCamera.fetch == null || FlightCamera.fetch.transform == null)
                {
                    Debug.LogWarning($"{LogTag} FlightCamera not available");
                    return false;
                }

                if (FlightGlobals.ActiveVessel == null)
                {
                    Debug.LogWarning($"{LogTag} No active vessel");
                    return false;
                }

                var cam = FlightCamera.fetch;
                var vessel = FlightGlobals.ActiveVessel;

                // Set to LOCKED mode
                SetCameraMode("LOCKED");

                PositionCameraWithHeadingPitch(vessel, 0, 0, cam.Distance);

                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"{LogTag} CenterCamera error: {e.Message}");
                return false;
            }
        }

        private static void PositionCameraWithHeadingPitch(Vessel vessel, float heading, float pitch, float distance)
        {
            try
            {
                var cam = FlightCamera.fetch;
                var camType = cam.GetType();

                // Normalizuj stopnie do 0-360 (bez modulo)
                while (heading < 0f)
                    heading += 360f;
                while (heading >= 360f)
                    heading -= 360f;

                // Konwertuj stopnie na RADIANY dla camHdg
                float headingRadians = heading * Mathf.Deg2Rad;

                var camHdgField = camType.GetField("camHdg",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

                if (camHdgField != null)
                {
                    camHdgField.SetValue(cam, headingRadians);
                }

                var camPitchField = camType.GetField("camPitch",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

                if (camPitchField != null)
                {
                    camPitchField.SetValue(cam, pitch);
                }

                // Ustaw dystans
                var distFieldNames = new[] { "m_distance", "distance", "_distance", "camDist" };

                foreach (var fieldName in distFieldNames)
                {
                    var distField = camType.GetField(fieldName,
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

                    if (distField != null)
                    {
                        try
                        {
                            distField.SetValue(cam, distance);
                            return;
                        }
                        catch { }
                    }
                }

                var targetDirField = camType.GetField("targetDirection",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

                if (targetDirField != null)
                {
                    try
                    {
                        Vector3 currentDir = (Vector3)targetDirField.GetValue(cam);
                        if (currentDir.magnitude > 0.01f)
                        {
                            Vector3 newDir = currentDir.normalized * distance;
                            targetDirField.SetValue(cam, newDir);
                            return;
                        }
                    }
                    catch { }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"{LogTag} PositionCamera error: {e.Message}");
            }
        }

        public static void SetCameraMode(string mode)
        {
            try
            {
                if (FlightCamera.fetch == null)
                {
                    Debug.LogWarning($"{LogTag} FlightCamera not available");
                    return;
                }

                var cam = FlightCamera.fetch;
                var camType = cam.GetType();

                var modeField = camType.GetField("mode",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

                if (modeField != null)
                {
                    try
                    {
                        object modeEnum = Enum.Parse(modeField.FieldType, mode);
                        modeField.SetValue(cam, modeEnum);
                    }
                    catch
                    {
                        Debug.LogError($"{LogTag} SetCameraMode failed: {mode}");
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"{LogTag} SetCameraMode error: {e.Message}");
            }
        }

        public static string GetCameraMode()
        {
            try
            {
                if (FlightCamera.fetch == null)
                    return "Unknown";

                var cam = FlightCamera.fetch;
                var camType = cam.GetType();

                var modeField = camType.GetField("mode",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

                if (modeField != null)
                {
                    var modeValue = modeField.GetValue(cam);
                    return modeValue?.ToString() ?? "Unknown";
                }

                return "Unknown";
            }
            catch (Exception e)
            {
                Debug.LogError($"{LogTag} GetCameraMode error: {e.Message}");
                return "Unknown";
            }
        }
    }
}