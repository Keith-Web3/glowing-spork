# Kitchen Night Shift (Unity)

## What is included
- Script-driven 2D platformer prototype matching the design document.
- Runtime bootstrap creates the level, player, hazards, collectibles, goal zone, camera follow, and HUD.
- Objective: collect 8 ingredients, wait for stew timer (180s), then reach the service window.
- Hazards and falls respawn the player and apply a timer penalty.
- Win/loss states and restart key (`R`).

## Use in Unity
1. Create or open a Unity **2D** project.
2. Copy `unity/KitchenNightShiftUnity/Assets/Scripts` into your Unity project's `Assets/Scripts`.
3. Open any scene (an empty scene is fine) and press Play.
   - The game bootstraps automatically through `KitchenBootstrap.cs`.

## Build Windows executable (`.exe`)
1. Open `File -> Build Settings`.
2. Add your active scene to `Scenes In Build`.
3. Select platform `PC, Mac & Linux Standalone` and target `Windows`.
4. Click `Build` and choose output folder, e.g. `Build/KitchenNightShift_Unity.exe`.

## Controls
- Move: `A/D` or `Left/Right`
- Jump: `Space`
- Restart (after win/loss): `R`
