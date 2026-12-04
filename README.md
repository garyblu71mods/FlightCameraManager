# Flight Camera Manager v1.0

A KSP flight camera utility mod that provides quick camera position switching between a favorite position and alternative views.

## Features

- **Toggle Camera**: Switch between favorite camera position and alternate views with a single keypress
- **Save Favorite Position**: Easily save your preferred camera angle, heading, and distance
- **Always 180° Mode**: Automatically switch between favorite position and 180° opposite view
- **Rubberband Mode**: When enabled, automatically restores camera to favorite position when you manually adjust it
- **Global Profile**: Single unified configuration saved across flight scenes
- **Toolbar Integration**: Convenient ON/OFF button in KSP toolbar with visual feedback

## Installation

1. Extract the `FlightCameraManager` folder to your KSP `GameData` folder
2. The mod requires KSP 1.12.5 or compatible versions
3. Ensure the folder structure is:
   ```
   GameData/
   └── FlightCameraManager/
	   ├── Plugins/
	   │   └── Flight Camera Manager.dll
	   └── FCM_OFF.png
	   └── FCM_ON.png
   ```

## Usage

### Initial Setup
1. In flight, open the toolbar window (green/red button)
2. Assign a toggle key in the Settings section (e.g., K for keyboard shortcut)
3. Press the button "Save Favorite Camera" to save your current camera position
4. Press your assigned toggle key to switch views

### Modes

#### Standard Mode
- **Toggle ON** (key press): Saves current camera state (State A) and switches to favorite position
- **Toggle OFF** (key press): Returns to the previously saved camera state (State A)

#### Always 180° Mode
When enabled, toggling OFF switches to 180° opposite heading instead of restoring previous position:
- **Toggle ON**: Goes to favorite position
- **Toggle OFF**: Goes to 180° opposite bearing from favorite

#### Special Case: Rubberband OFF + Always 180° ON
When both modes are active, toggle behavior is position-aware:
- **At favorite position**: Toggle switches to 180° opposite view
- **Not at favorite position**: Toggle returns to favorite position

This allows seamless view cycling after manual camera adjustments.

#### Rubberband Mode
When enabled (checkbox in settings), manually adjusting the camera (right-mouse-drag) will:
- Trigger automatic return to favorite position on next keypress
- Prevent "stuck" off-position after manual adjustment

## Settings

- **Toggle Key**: Assign keyboard key for camera toggle
- **Always 180°**: Enable automatic 180° switching mode
- **Rubberband**: Enable automatic return to favorite on manual adjustment
- **Save Favorite Camera**: Button to store current camera state as favorite

## Troubleshooting

### Camera not responding to toggle key
- Ensure a toggle key is assigned in Settings
- Ensure the mod is enabled (green button in toolbar)
- Check that you have saved a favorite camera position

### Toolbar button not visible
- Verify KSP toolbar is enabled in settings
- Restart KSP if button appears after scene load

### Icons not loading
- Confirm `FCM_OFF.png` and `FCM_ON.png` are in `GameData/FlightCameraManager/`
- If icons fail, colored fallback buttons (red/green) will display

## Version History

### v1.0 (Release)
- Initial release
- Basic toggle camera functionality
- Always 180° mode
- Rubberband camera adjustment detection
- Global profile system
- Toolbar integration with custom icons

## Technical Details

- **Target**: .NET Framework 4.7.2
- **KSP Version**: 1.12.5+
- **Camera Mode**: LOCKED (orbital view)
- **Data Storage**: `FlightCameraManagerGlobal.txt` in PluginData folder

## License

Created for Kerbal Space Program community.

## Support

For issues or feature requests, please check the mod's repository.
