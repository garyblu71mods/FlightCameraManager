# Flight Camera Manager (FCM) - KSP 1.12.5 Mod

A lightweight camera management mod for Kerbal Space Program 1.12.5 that allows players to create, save, and switch between camera configurations using quick-fire toggle keys.

## Features

- **Camera Profiles**: Create multiple named profiles with independent settings
- **Quick Toggle**: Assign a keyboard key to instantly switch between a favorite camera view and the previous view
- **Profile Persistence**: All profiles and settings are automatically saved and loaded between game sessions
- **Camera Centering**: Center the camera behind your active vessel with a single button click
- **Camera Mode Selection**: Choose between CHASE, LOCK, and AUTO camera modes
- **Enable/Disable Profiles**: Turn profiles on or off without deleting them
- **Compact GUI**: Minimal, easy-to-use interface that doesn't clutter your screen

## Installation

1. Extract the mod files to your KSP `GameData` folder
2. Ensure the structure is: `GameData/FlightCameraManager/Plugins/FlightCameraManager.dll`
3. Launch KSP and load into Flight scene
4. The mod button will appear in the Application Launcher toolbar

## Usage

### Basic Workflow

1. **Switch to Flight Scene**: The mod only works while piloting a vessel
2. **Open the GUI**: Click the Flight Camera Manager button in the toolbar (blue/cyan icon)
3. **Create a Profile**: 
   - Click "Create New Profile" and name it (e.g., "Dogfight Mode")
   - Or use the default profile
4. **Configure Camera**:
   - Enable the profile with the ON/OFF toggle
   - Select desired camera mode (CHASE, LOCK, AUTO)
   - Use "Center Camera" to position the camera behind your vessel
   - Manually adjust camera angle/distance if needed
5. **Save as Favorite**:
   - Once your camera is positioned exactly as you want it, click "Save Favorite Camera"
6. **Assign Toggle Key**:
   - Click "Assign Toggle Key"
   - Press any keyboard key you want to use for quick switching
   - The key is now assigned to this profile
7. **Save Profile**:
   - Click "Save Profile" to persist all settings to disk

### Using the Toggle

Once configured:
- Press your assigned toggle key to instantly switch to the favorite camera view
- Press it again to return to the camera view you had before the switch
- Continue pressing to alternate between the two views

### Multiple Profiles

- Each profile stores independent settings:
  - Enabled/disabled state
  - Camera mode
  - Toggle key assignment
  - Favorite camera configuration
- Switch between profiles using the profile dropdown
- Each profile maintains its own favorite camera and toggle key

## Configuration File

Profile data is stored in:
```
GameData/FlightCameraManager/fcm_profiles.cfg
```

This file is automatically created and updated by the mod. You can manually edit it if needed, but be careful with the format.

## Technical Details

- **Target Framework**: .NET Framework 4.7.2
- **API Usage**: KSP 1.12.5 Assembly-CSharp and UnityEngine libraries
- **GUI System**: Unity IMGUI
- **Camera API**: FlightCamera class with reflection-based property access
- **Persistence**: Text-based configuration file (CFG format)

## Known Limitations

- Camera property access depends on which properties are publicly exposed by the FlightCamera class in KSP 1.12.5
- Some camera modes may not support all properties (heading, pitch, distance, etc.)
- Camera centering is a best-effort attempt and may not work perfectly in all modes
- The mod only operates in the Flight scene; switching to Spaceflight Center or other scenes disables it

## Development Notes

The mod is organized into logical components:

- **FlightCameraManagerPlugin.cs**: Main lifecycle manager and toolbar integration
- **SettingsWindow.cs**: GUI implementation using Unity IMGUI
- **ProfileManager.cs**: Profile CRUD operations and persistence
- **CameraProfile.cs**: Data classes for profiles and camera states
- **CameraAdapter.cs**: FlightCamera API wrapper with safe property access
- **InputHandler.cs**: Keyboard input handling and key binding
- **CameraStateManager.cs**: Camera state capture/restore logic

## Troubleshooting

**The mod doesn't appear in Flight scene:**
- Ensure you're in the Flight scene (flying a vessel, not in SpaceCenter)
- Check KSP debug console (Alt+F12) for error messages
- Verify the DLL is in the correct location: `GameData/FlightCameraManager/Plugins/FlightCameraManager.dll`

**Toggle key doesn't work:**
- Make sure the profile is enabled (toggle ON/OFF to ON)
- Ensure a key is assigned (not "[Not Assigned]")
- Check if the key conflicts with other mods or KSP bindings
- Some function keys may be reserved

**Camera doesn't move when toggling:**
- Verify you have saved a favorite camera (should show saved values in the GUI)
- Check that the camera mode is set correctly
- Some camera properties may be read-only depending on the camera mode

**Settings aren't saving:**
- Check folder permissions - the GameData/FlightCameraManager directory must be writable
- Look at KSP debug log (KSP.log) for save errors
- Try creating a new test profile to see if the issue is profile-specific

## Version History

### Version 1.0 (Initial Release)
- Core profile management system
- Toolbar integration
- Camera toggle functionality
- Profile persistence
- Key assignment system
- Camera centering button

## License and Credits

Developed for KSP 1.12.5 community.

## Support and Feedback

For issues or suggestions, check the KSP forum or community channels where this mod is hosted.

---

**Happy Dogfighting!** 🛩️

