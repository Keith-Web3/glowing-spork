# Kitchen Night Shift - Game Design Document

## 1. Game Concept Description
**Kitchen Night Shift** is a single-player 2D platformer set inside an oversized commercial kitchen. The player controls a chef who must gather missing ingredients while avoiding kitchen hazards (spilled oil, rolling pans, pests) and then deliver the completed order at the service window.

The design targets a short prototype with one level and a clear ending objective:
- Collect all required ingredients.
- Wait for the mandatory stew timer to finish.
- Reach the service window without being defeated.

## 2. Game Definition

### 2.1 Core Gameplay
Gameplay loop:
1. Move and jump through a side-scrolling kitchen level.
2. Collect ingredient pickups placed across risky platforming routes.
3. Avoid or recover from moving hazards.
4. Reach the goal area (service window) when all objectives are complete.

Win condition:
- Player has collected all ingredients, stew timer reaches `0`, and player enters the goal zone.

Fail condition:
- Total run time exceeds the service deadline.

Respawn behavior:
- On hazard hit or falling off-map, player respawns at start and loses progress time (timer penalty).

### 2.2 Main Game View
- Camera: Side-view 2D camera following the player horizontally.
- Level: One long kitchen-themed platforming stage with gaps, raised counters, and hazard patrols.
- Progression: Mostly left-to-right traversal with optional safer/slower routes.

### 2.3 User Interface
HUD elements:
- Objective tracker: `Ingredients X / 8`
- Stew readiness timer: counts down from `180` seconds
- Service deadline timer: counts up toward `420` seconds (failure threshold)
- Movement tutorial prompt at game start (`A/D or Left/Right`, `Space to Jump`)
- Context status text (missing ingredients, timer reminder, respawn reason)
- End state message (win/loss) with restart instruction

### 2.4 Formal Elements Definition
- Players: 1
- Roles: Chef (player-controlled)
- Objectives:
  - Primary: Deliver final dish at service window.
  - Sub-objectives: Collect all ingredients and survive until stew timer completes.
- Rules:
  - Player can move left/right and jump.
  - Collectibles are removed when touched.
  - Hazard contact triggers respawn and timer penalty.
  - Goal zone only grants victory when all completion conditions are met.
- Resources:
  - Ingredient count (discrete progress)
  - Stew timer (must reach zero)
  - Service deadline (must not be exceeded)
- Conflict:
  - Platforming precision and moving hazards versus time constraints.
- Boundaries:
  - Single level with camera limits and out-of-bounds death zone.
- Outcome states:
  - Win: objective fully completed.
  - Loss: service deadline exceeded.

## 3. Style and Atmosphere
- Visual direction: Stylized and readable prototype art using bold flat colors and simple geometric props.
- Setting tone: Busy late-night kitchen with warm background colors and high-contrast hazard elements.
- Audio (optional extension): Light kitchen ambience and pickup/impact SFX placeholders.
- Readability priority: Gameplay-critical objects are color-coded:
  - Player: white chef body
  - Ingredients: yellow/gold
  - Hazards: red/orange
  - Goal zone: green

## 4. Description and Sources of Assets Used
### 4.1 Assets Used in Prototype
- Player, platforms, hazards, goal, and pickups are generated from primitive geometric shapes (no external sprite pack required).
- UI uses engine-default font resources.
- No third-party audio or animation assets are required for baseline implementation.

### 4.2 External References (Documentation/Learning Sources)
These sources were referenced for implementation behavior and API usage in Godot and Unity.

| Source | Used For |
|---|---|
| Godot Docs - CharacterBody2D | Player movement and gravity handling in Godot |
| Godot Docs - Area2D | Collectible, hazard, and goal trigger behavior in Godot |
| Godot Docs - InputMap | Runtime and project input action setup in Godot |
| Unity Manual - Rigidbody2D | 2D player physics setup and tuning |
| Unity Scripting API - Input | Keyboard movement/jump input handling |
| Unity Manual - Canvas UI | HUD and on-screen tutorial text |
| Unity Scripting API - RuntimeInitializeOnLoadMethodAttribute | Auto-bootstrapping level objects from scripts |

Exact links and per-reference usage are included in `docs/Implementation_Report.md`.
