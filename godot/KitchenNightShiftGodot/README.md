# Kitchen Night Shift (Godot)

## What is included
- Single-level 2D platformer prototype matching the design document.
- Movement tutorial prompt on screen.
- Objective: collect 8 ingredients, wait for stew timer (180s), then reach the service window.
- Hazards and fall deaths respawn the player and apply a timer penalty.
- Win/loss end states and restart key (`R`).

## Run in Godot
1. Open Godot 4.x.
2. Import project folder: `godot/KitchenNightShiftGodot`.
3. Run the main scene (`scenes/Main.tscn`).

## Export Windows executable (`.exe`)
1. In Godot, go to `Project -> Export`.
2. Add a `Windows Desktop` export preset.
3. Configure export path, e.g. `build/KitchenNightShift_Godot.exe`.
4. Click `Export Project`.

## Controls
- Move: `A/D` or `Left/Right`
- Jump: `Space`
- Restart (after win/loss): `R`
