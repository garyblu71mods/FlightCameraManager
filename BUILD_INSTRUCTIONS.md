# Build Instructions - Flight Camera Manager

## Development Environment

- **IDE**: Visual Studio Community 2026 (18.8.2)
- **Language**: C# (.NET Framework 4.7.2)
- **Platform**: Windows (PowerShell 7+)
- **KSP Version**: 1.12.5

## Requirements

1. **KSP Installation**: Required for KSP assembly references
   - Default path: `C:\Program Files\Epic Games\KerbalSpaceProgram\KerbalSpaceProgram\`
   - Contains DLLs: `Assembly-CSharp.dll`, `UnityEngine.dll`, etc.

2. **Project Structure**
   ```
   Flight Camera Manager/
   ├── FlightCameraManagerPlugin.cs
   ├── CameraAdapter.cs
   ├── CameraProfile.cs
   ├── CameraState.cs
   ├── InputHandler.cs
   ├── ProfileManager.cs
   ├── SettingsWindow.cs
   ├── bin/Debug/Flight Camera Manager.dll
   └── Flight Camera Manager.csproj
   ```

## Building

### From Visual Studio
1. Open `Flight Camera Manager.slnx` in Visual Studio Community 2026
2. Build → Build Solution (or Ctrl+Shift+B)
3. Output DLL: `Flight Camera Manager/bin/Debug/Flight Camera Manager.dll`

### From PowerShell
```powershell
cd "C:\Users\[user]\source\repos\Flight Camera Manager\"
dotnet build "Flight Camera Manager/Flight Camera Manager.csproj"
```

## Deployment

After successful build, copy files to KSP:

```powershell
$dllSource = "C:\Users\[user]\source\repos\Flight Camera Manager\Flight Camera Manager\bin\Debug\Flight Camera Manager.dll"
$kspDest = "C:\Program Files\Epic Games\KerbalSpaceProgram\KerbalSpaceProgram\GameData\FlightCameraManager\Plugins\"

Copy-Item $dllSource $kspDest -Force
```

**Important**: KSP must be closed before copying DLL files.

## Testing

1. Start KSP
2. Load a flight scene with a vessel
3. Look for "FCM" toolbar button (appears after scene loads)
4. Set toggle key and save favorite position
5. Press assigned key to toggle camera
6. Check `KSP.log` for any `[FCM]` error messages

## Release Preparation

### Clean Logging
Remove all `Debug.Log()` calls except:
- Critical initialization steps
- Error/warning conditions
- User-visible status

Current status markers:
- ✅ Done - Remove all non-essential logs
- ✅ Done - Keep only errors and warnings
- ✅ Done - Clean CameraAdapter verbose logging

### Package Contents for Release

```
FlightCameraManager/
├── Plugins/
│   ├── Flight Camera Manager.dll
│   └── PluginData/
│       └── (empty or data files)
├── FCM_OFF.png
├── FCM_ON.png
└── README.md (optional in GameData folder)
```

### Icons

- **Location**: `GameData/FlightCameraManager/FCM_OFF.png` and `FCM_ON.png`
- **Format**: PNG, 24x24 or 32x32 recommended
- **Loading**: GameDatabase automatically indexes these files
- **Fallback**: If not found, colored rectangles (red/green) appear

### Version Bumping

Update in:
1. (Optional) Assembly version in `.csproj`
2. `README.md` - version number
3. `CHANGELOG.md` - new version entry
4. Game loading message if any

## Troubleshooting

### Build Errors

**CS0246: Type not found**
- Verify KSP reference assemblies are in project references
- Check path in `.csproj` file

**DLL conflicts in GameData**
- Ensure old DLL is completely closed by KSP
- Use Task Manager to verify `KerbalSpaceProgram.exe` is terminated
- Try copying again after restarting Windows

### Runtime Issues

**Mod not appearing in toolbar**
- Check `KSP.log` for `[FCM]` log entries
- Verify `.dll` is in correct folder
- Ensure KSP scene is loaded (not in menu)

**Camera not responding**
- Check toggle key is assigned
- Ensure favorite position is saved
- Verify mod is enabled

## Code Style

- Use `Debug.LogError()` and `Debug.LogWarning()` for production code
- Remove `Debug.Log()` before release (unless critical info)
- Use try-catch blocks for reflection/camera operations
- Prefix all logs with `{LogTag}` ("FCM" constant)

## Repository Organization

- **Source**: `C:\Users\grzeg\source\repos\Flight Camera Manager\`
- **Solution**: `Flight Camera Manager.slnx`
- **Main Project**: `Flight Camera Manager/Flight Camera Manager.csproj`
- **Tests**: (None currently - manual testing only)

## Key Concepts

### Camera State
- **Heading**: 0-360° (converted from radians internally)
- **Pitch**: Camera up/down angle
- **Distance**: Zoom distance from vessel

### Toggle Modes
1. **Standard**: Save State A on ON, restore on OFF
2. **Always 180°**: OFF goes to opposite heading (180° + favorite heading)
3. **Hybrid** (RB OFF + A180 ON): Position-aware toggle

### Profile Persistence
- Stored in: `FlightCameraManagerGlobal.txt`
- Located in: `GameData/FlightCameraManager/Plugins/PluginData/`
- Format: Key-value pairs (one per line)
- Auto-saved after every toggle

## Known Issues & Limitations

- Single profile per save (no per-scenario variations)
- Camera mode hardcoded to LOCKED (no MODE_CHASE, MODE_FREE)
- Icon loading requires main folder placement (not PluginData)
- No GUI for managing multiple profiles (intentional - v1.0 design)
