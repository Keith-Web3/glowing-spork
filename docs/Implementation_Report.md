# Kitchen Night Shift - Implementation Report

## Part 2 - Godot Implementation
### Implemented prototype features
- One complete level with a finish objective.
- 2D platformer movement (left/right/jump).
- Kitchen theme through naming, HUD text, and level styling.
- Collectible ingredient objective (`8` total).
- Required completion timer (`180s`) to ensure run length.
- Goal zone that ends the game when conditions are met.
- Hazard/fall respawn, timer penalty, and deadline-based failure state.
- On-screen movement tutorial and restart instructions.

Project path:
- `godot/KitchenNightShiftGodot`

### References used (Godot)
| Source | Link | Used For |
|---|---|---|
| CharacterBody2D class reference | https://docs.godotengine.org/en/stable/classes/class_characterbody2d.html | Player movement and collision behavior |
| Area2D class reference | https://docs.godotengine.org/en/stable/classes/class_area2d.html | Trigger-based ingredients, hazards, and goal zone |
| InputMap class reference | https://docs.godotengine.org/en/stable/classes/class_inputmap.html | Input action setup (`move_left`, `move_right`, `jump`, `restart`) |
| Exporting projects | https://docs.godotengine.org/en/stable/tutorials/export/exporting_projects.html | Windows executable export workflow |

## Part 3 - Unity Implementation
### Implemented prototype features
- Same design objective and rules as Godot implementation.
- Runtime bootstrap script creates level/player/UI in a scene.
- 2D physics-based movement and jump controls.
- Collectibles, hazards, goal-zone gating logic, and end states.
- Movement tutorial text and objective/timer HUD.

Project path:
- `unity/KitchenNightShiftUnity`

### References used (Unity)
| Source | Link | Used For |
|---|---|---|
| Rigidbody2D manual | https://docs.unity3d.com/Manual/class-Rigidbody2D.html | Player physics setup |
| Input.GetAxisRaw Scripting API | https://docs.unity3d.com/ScriptReference/Input.GetAxisRaw.html | Horizontal movement input |
| Input.GetButtonDown Scripting API | https://docs.unity3d.com/ScriptReference/Input.GetButtonDown.html | Jump input detection |
| Canvas manual | https://docs.unity3d.com/Manual/class-Canvas.html | HUD and movement prompt display |
| RuntimeInitializeOnLoadMethodAttribute API | https://docs.unity3d.com/ScriptReference/RuntimeInitializeOnLoadMethodAttribute.html | Automatic bootstrap of game objects at scene load |
| Build profiles and player build process | https://docs.unity3d.com/Manual/BuildSettings.html | Windows build process for `.exe` output |

## Build/Export Status in This Environment
The current environment does not have Unity or Godot executables available, so `.exe` files could not be generated here.

Command checks:
- `godot --version` -> command not found
- `unity -version` -> command not found

Use the build steps in:
- `godot/KitchenNightShiftGodot/README.md`
- `unity/KitchenNightShiftUnity/README.md`

to generate the required Windows executables on a machine with the engines installed.
