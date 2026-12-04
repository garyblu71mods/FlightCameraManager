# Flight Camera Manager

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![KSP Version](https://img.shields.io/badge/KSP%20Version-1.12.5-blue)](https://kerbalspaceprogram.com/)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-purple)](https://dotnet.microsoft.com/)
![Version](https://img.shields.io/badge/Version-1.0.0-brightgreen)

A lightweight Kerbal Space Program flight camera utility mod providing quick camera position switching with intelligent handling of manual adjustments.

## 🎯 Overview

Flight Camera Manager simplifies flight camera management by providing:
- **One-key camera toggling** between favorite and alternate positions  
- **Smart position tracking** that detects manual camera adjustments
- **Intelligent 180° mode** for quick opposite-heading views
- **Auto-return feature** (Rubberband mode) to restore favorite position after manual adjustment
- **Persistent settings** across all flight scenes in a save game

Perfect for pilots who frequently switch between orbital view, targeted close-up, and science instrument monitoring perspectives.

## ✨ Features

### Core Functionality
- 🎥 **Toggle Camera**: Switch between favorite position and previous view state with single keypress
- 💾 **Save Favorite**: Store heading, pitch, and distance for instant recall
- 🔄 **Always 180° Mode**: Automatically reverse heading on toggle OFF for quick opposite-angle views
- 📍 **Position-Aware Toggle**: Detects if you've manually adjusted camera and acts accordingly
- 🎯 **Rubberband Mode**: Auto-restores favorite position when you finish adjusting camera manually

### Smart Modes

#### Standard Toggle
```
Press Key → Save current state → Move to favorite position
Press Key → Restore to previous state
```

#### Always 180° Mode  
```
Press Key (at favorite) → Move to 180° opposite perspective
Press Key (anywhere) → Restore to previous state
```

#### Hybrid: Rubberband OFF + Always 180° ON
```
At favorite → Toggle → Go to 180° opposite
NOT at favorite → Toggle → Return to favorite  
Prevents "stuck" camera after manual adjustment
```

### UI & Integration
- 🎨 Custom toolbar button with visual ON/OFF feedback
- ⚙️ Settings window for configuration
- ⌨️ Configurable hotkey assignment
- 📊 Global profile persistence (one profile per save)

## 📦 Installation

1. **Download** the latest release from [Releases](https://github.com/garyblu71mods/FlightCameraManager/releases)
2. **Extract** the `FlightCameraManager` folder to your KSP `GameData` directory
3. **Verify** folder structure:
   ```
   KSP_Data/
   └── GameData/
	   └── FlightCameraManager/
		   ├── Plugins/
		   │   ├── Flight Camera Manager.dll
		   │   └── PluginData/
		   └── FCM_OFF.png
		   └── FCM_ON.png
   ```
4. **Launch KSP** - mod will initialize on first flight scene load

### Requirements
- **KSP Version**: 1.12.5 (or compatible Unity-based versions)
- **.NET Framework**: 4.7.2+ (included with KSP)
- **Platform**: Windows/Linux/macOS (any OS supporting KSP)

## 🚀 Quick Start

1. **Launch a flight scene** with your vessel
2. **Look for the toolbar button** (green icon = ON, red icon = OFF)
3. **Open Settings** by clicking the toolbar button
4. **Assign a toggle key** (e.g., `K`, `F`, or any key)
5. **Save Favorite Camera** with current view
6. **Press your assigned key** to toggle between views

### Example Workflow
```
1. Set up orbital view (3rd person, overhead)
2. Assign Key = K
3. Click "Save Favorite Camera"
4. Manually adjust to close-up science instrument view
5. Press K → Instantly return to orbital view
6. Press K → Return to close-up view previous state
7. Repeat as needed
```

## ⚙️ Configuration

### Settings (In-Game Window)

| Setting | Options | Effect |
|---------|---------|--------|
| **Toggle Key** | Any keyboard key | Hotkey to trigger camera toggle |
| **Always 180°** | ON / OFF | Toggle between favorite and 180° opposite heading |
| **Rubberband** | ON / OFF | Auto-detect manual adjustment and restore favorite |
| **Save Favorite Camera** | Button | Capture current camera state as favorite |

### Profile Storage
Settings are saved to:
```
GameData/FlightCameraManager/Plugins/PluginData/FlightCameraManagerGlobal.txt
```

Example profile file:
```
ENABLED:True
CAMERA_MODE:LOCKED
TOGGLE_KEY:K
RUBBERBAND:True
ALWAYS_180:False
FAVORITE_HEADING:45.50
FAVORITE_PITCH:-30.25
FAVORITE_DISTANCE:150.50
HAS_FAVORITE:True
```

## 📖 Usage Examples

### Use Case 1: Orbital Engineering
- **Favorite**: Wide overhead view for docking alignment
- **Manual adjustment**: Zoom in to monitor alignment details  
- **Toggle OFF**: Instantly return to wide view for correcting approach

### Use Case 2: Maneuver Node Planning
- **Favorite**: Retrograde view to monitor burn
- **Always 180° ON**: Toggle to prograde view without manual adjustment
- **Quick perspective**: K → prograde, K → retrograde, repeat

### Use Case 3: Science Monitoring
- **Favorite**: Geostationary view of target biome
- **Rubberband ON**: Adjust for photo opportunities, press K to reset
- **Auto-return**: Never lose your carefully positioned orbital view

## 🔧 Troubleshooting

### Toolbar button not visible?
- Ensure you're in a flight scene (not menu or VAB)
- Wait 1-2 seconds after scene load
- Check KSP Settings → Toolbar is enabled

### Camera not responding to key?
- Verify toggle key is assigned in Settings (not "None")
- Check mod is enabled (green toolbar button indicates ON)
- Save a favorite camera position first
- Ensure focus is on KSP window (not another application)

### Settings not saving?
- Verify `Plugins/PluginData/` folder exists and is writable
- Check KSP has permissions to write to GameData folder
- Try restarting KSP (profile loads on scene init)

### Icons showing as colored rectangles?
- Confirm `FCM_OFF.png` and `FCM_ON.png` are in `GameData/FlightCameraManager/`
- Verify files are not corrupted (both ~9KB PNG files)
- Color fallback (red/green) is intentional and fully functional

### Mod folder appears but no functionality?
- Check `KSP.log` for `[FCM]` error messages
- Verify DLL is in: `Plugins/Flight Camera Manager.dll`
- Try deleting `FlightCameraManagerGlobal.txt` to reset (will recreate on next flight)
- Reinstall mod if above steps don't help

## 🎨 Camera State Information

The mod tracks and stores:
- **Heading**: 0-360° compass bearing (north = 0°)
- **Pitch**: Camera angle (-90° down to +90° up)
- **Distance**: Zoom distance from vessel (in meters)

These values are saved when:
- "Save Favorite Camera" button is pressed
- Toggle ON is triggered (saved as State A for OFF restoration)

## 🛠️ Development

### Build Requirements
- **IDE**: Visual Studio Community 2022+ or Visual Studio Code
- **Framework**: .NET Framework 4.7.2 SDK
- **KSP Dev Files**: KSP assembly references in project
- **Build System**: MSBuild (included with Visual Studio)

### Build Instructions
```bash
# Clone repository
git clone https://github.com/garyblu71mods/FlightCameraManager.git
cd FlightCameraManager

# Build (requires Visual Studio or .NET SDK)
dotnet build "Flight Camera Manager/Flight Camera Manager.csproj"

# Output: Flight Camera Manager/bin/Debug/Flight Camera Manager.dll
```

### Project Structure
```
Flight Camera Manager/
├── FlightCameraManagerPlugin.cs      # Main mod entry point
├── CameraAdapter.cs                  # KSP camera interface
├── CameraProfile.cs                  # Settings model
├── CameraState.cs                    # Camera position data
├── InputHandler.cs                   # Hotkey management
├── ProfileManager.cs                 # Profile persistence
├── SettingsWindow.cs                 # GUI window
└── Flight Camera Manager.csproj      # Project file
```

### Key Classes

**FlightCameraManagerPlugin**
- Main addon lifecycle (Start, Update, OnDestroy)
- Toolbar button management
- Toggle logic and mode switching

**CameraAdapter**
- Bridges mod to KSP FlightCamera API
- Handles heading/pitch/distance conversion (degrees ↔ radians)
- Sets camera position via reflection

**ProfileManager**
- Loads/saves global profile to file
- Manages current profile in memory
- Handles persistence across scenes

**SettingsWindow**
- IMGUI-based settings interface
- Hotkey assignment input
- Save favorite button

## 🐛 Known Limitations

- **Single Profile**: One global profile per save game (no per-scenario profiles)
- **Camera Mode**: Locked to LOCKED orbital view (no FREE or CHASE modes)
- **Icon Location**: Icons must be in main folder (GameDatabase limitation)
- **Scene Support**: Only works in Flight scenes (not VAB, SPH, etc.)

## 📋 Version History

### v1.0 (2026-12-04) - Initial Release
- ✅ Core toggle camera functionality
- ✅ Save/restore favorite position
- ✅ Always 180° mode
- ✅ Rubberband camera adjustment detection
- ✅ Position-aware toggle logic
- ✅ Global profile system with persistence
- ✅ KSP Toolbar integration
- ✅ Settings UI with hotkey assignment
- ✅ Custom PNG icons with fallback

## 🤝 Contributing

Contributions welcome! Please:

1. **Fork** the repository
2. **Create** a feature branch (`git checkout -b feature/YourFeature`)
3. **Commit** changes (`git commit -m 'Add YourFeature'`)
4. **Push** to branch (`git push origin feature/YourFeature`)
5. **Create** a Pull Request

### Testing Before PR
- Test all toggle modes (Standard, Always 180°, Hybrid)
- Verify settings persist across scene changes
- Check for console errors in `KSP.log`
- Ensure no regressions to existing functionality

## 📝 License

This project is licensed under the **MIT License** - see [LICENSE](LICENSE) file for details.

Free to use, modify, and distribute for any purpose including commercial use.

## 🙏 Acknowledgments

Built for the Kerbal Space Program community.

Special thanks to:
- KSP API documentation and community
- Unity and C# ecosystem
- Visual Studio tooling

## 📞 Support & Feedback

- **Issues**: Report bugs via [GitHub Issues](https://github.com/garyblu71mods/FlightCameraManager/issues)
- **Discussions**: Share ideas in [GitHub Discussions](https://github.com/garyblu71mods/FlightCameraManager/discussions)
- **Releases**: Download latest version from [Releases](https://github.com/garyblu71mods/FlightCameraManager/releases)

---

**Made with ❤️ for KSP pilots**

Flight Camera Manager v1.0 | Kerbal Space Program 1.12.5 | .NET Framework 4.7.2
