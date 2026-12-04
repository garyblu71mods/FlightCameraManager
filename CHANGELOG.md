# Flight Camera Manager - Changelog

## v1.0 - Release (2026-12-04)

### Initial Release Features
- ✅ Toggle camera between favorite position and alternate views
- ✅ Save/load favorite camera state (heading, pitch, distance)
- ✅ Always 180° mode for opposite bearing switching
- ✅ Rubberband mode detects manual camera adjustment and auto-returns to favorite
- ✅ Special hybrid mode: Rubberband OFF + Always 180° ON for position-aware toggling
- ✅ Global unified profile system
- ✅ KSP Toolbar integration with custom icons (PNG)
- ✅ Settings window for configuration
- ✅ Configurable toggle hotkey
- ✅ Automatic profile persistence

### Development Notes
- Code cleaned of debug logging (only warnings/errors remain)
- Binary icons moved from PluginData to main folder for GameDatabase recognition
- Heading conversion (radians ↔ degrees) validated for KSP FlightCamera
- State A (previous camera state) initialized on first frame after scene load
- Toggle logic tested for all mode combinations

### Known Limitations
- Camera mode fixed to LOCKED (orbital view)
- Single profile per save (global settings)
- Requires KSP 1.12.5 (or similar Unity/KSP versions)

### Technical Stack
- Language: C# (.NET Framework 4.7.2)
- Target: KSP 1.12.5
- Build: Visual Studio Community 2026
- Game Framework: Unity (via KSP)
