# Toolkit Guide: `CameraDirector`

**Location:** `src/Toolkits/CameraDirector/`  
**Dependencies:** Pure C# (.NET 10) — zero Godot dependencies, 100% deterministic.

## Overview
Manages a priority stack of reusable camera rigs and computes smooth exponential damped blends for offset, look-at offset, and FOV.

## Built-In Shot Profiles (`CameraShotProfileId`)
- `ThirdPerson` · `FirstPerson` · `Cover` · `VehicleChase` · `DialogueShotA` · `DialogueShotB` · `DialogueTwoShot`.

## Usage Example
```csharp
var director = new CameraDirector();
director.RegisterRig(CameraDirector.CreatePreset("cover_rig", CameraShotProfileId.Cover, 15));
CameraBlendState state = director.Update((float)delta);
```
Unregistering the highest-priority rig falls back smoothly to the next highest rig in the stack.
