using UnityEngine;

namespace Flight_Camera_Manager
{
    /// <summary>
    /// Handles input detection and key assignment for the plugin.
    /// </summary>
    public class InputHandler
    {
        public delegate void KeyAssignedCallback(KeyCode assignedKey);
        public delegate void ToggleKeyPressedCallback();

        private const string LogTag = "[FCM]";

        private bool isAssigningKey = false;
        private KeyAssignedCallback onKeyAssigned;
        private ToggleKeyPressedCallback onToggleKeyPressed;

        public bool IsAssigningKey => isAssigningKey;

        /// <summary>
        /// Sets the callback for toggle key presses.
        /// </summary>
        public void SetToggleKeyPressedCallback(ToggleKeyPressedCallback callback)
        {
            onToggleKeyPressed = callback;
        }

        /// <summary>
        /// Enters key assignment mode. The next valid key pressed becomes the assigned key.
        /// </summary>
        public void StartKeyAssignment(KeyAssignedCallback callback)
        {
            isAssigningKey = true;
            onKeyAssigned = callback;
        }

        /// <summary>
        /// Exits key assignment mode.
        /// </summary>
        public void CancelKeyAssignment()
        {
            isAssigningKey = false;
            onKeyAssigned = null;
        }

        /// <summary>
        /// Updates input handling. Should be called every frame.
        /// </summary>
        public void Update(CameraProfile currentProfile)
        {
            if (isAssigningKey)
            {
                HandleKeyAssignment();
            }
            else if (currentProfile != null && currentProfile.IsEnabled && currentProfile.ToggleKey != KeyCode.None)
            {
                // Check if toggle key was pressed
                if (UnityEngine.Input.GetKeyDown(currentProfile.ToggleKey))
                {
                    onToggleKeyPressed?.Invoke();
                }
            }
        }

        private void HandleKeyAssignment()
        {
            foreach (KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
            {
                if (UnityEngine.Input.GetKeyDown(key))
                {
                    // Skip special keys
                    if (key == KeyCode.Escape || key == KeyCode.None)
                    {
                        CancelKeyAssignment();
                        return;
                    }

                    onKeyAssigned?.Invoke(key);
                    CancelKeyAssignment();
                    return;
                }
            }
        }
    }
}
