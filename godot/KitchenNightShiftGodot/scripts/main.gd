extends Node2D

const LEVEL_WIDTH := 6200.0
const TOTAL_INGREDIENTS := 8
const STEW_COOK_TIME := 180.0
const SERVICE_DEADLINE := 420.0
const RESPAWN_PENALTY := 4.0

var player
var ingredient_count := 0
var cook_timer := STEW_COOK_TIME
var elapsed_time := 0.0
var death_count := 0
var game_over := false
var controls_elapsed := 0.0
var status_timer := 0.0

var hud_objective: Label
var hud_timers: Label
var hud_controls: Label
var hud_status: Label
var hud_end: Label

var player_script := preload("res://scripts/player.gd")
var enemy_script := preload("res://scripts/enemy_hazard.gd")
var ingredient_script := preload("res://scripts/ingredient_pickup.gd")
var goal_script := preload("res://scripts/goal_zone.gd")

func _ready() -> void:
	_ensure_input_actions()
	_create_background()
	_create_level()
	_create_player()
	_create_ui()
	_update_hud()

func _process(delta: float) -> void:
	if game_over:
		if Input.is_action_just_pressed("restart"):
			get_tree().reload_current_scene()
		return

	elapsed_time += delta
	cook_timer = max(0.0, cook_timer - delta)
	controls_elapsed += delta

	if controls_elapsed > 22.0:
		hud_controls.visible = false

	if status_timer > 0.0:
		status_timer = max(0.0, status_timer - delta)
		if status_timer == 0.0:
			hud_status.text = ""

	if elapsed_time >= SERVICE_DEADLINE:
		_end_game(false, "Service deadline missed.")
		return

	_update_hud()

func _ensure_input_actions() -> void:
	_ensure_action("move_left", [Key.KEY_A, Key.KEY_LEFT])
	_ensure_action("move_right", [Key.KEY_D, Key.KEY_RIGHT])
	_ensure_action("jump", [Key.KEY_SPACE, Key.KEY_W, Key.KEY_UP])
	_ensure_action("restart", [Key.KEY_R])

func _ensure_action(action_name: String, keys: Array) -> void:
	if not InputMap.has_action(action_name):
		InputMap.add_action(action_name)

	for key in keys:
		var key_event := InputEventKey.new()
		key_event.keycode = key
		key_event.physical_keycode = key
		if not InputMap.action_has_event(action_name, key_event):
			InputMap.action_add_event(action_name, key_event)

func _create_background() -> void:
	var sky := Polygon2D.new()
	sky.z_index = -20
	sky.color = Color(0.13, 0.13, 0.16)
	sky.polygon = PackedVector2Array([
		Vector2(-200.0, -200.0),
		Vector2(LEVEL_WIDTH + 300.0, -200.0),
		Vector2(LEVEL_WIDTH + 300.0, 900.0),
		Vector2(-200.0, 900.0)
	])
	add_child(sky)

	for i in 8:
		var stripe := Polygon2D.new()
		stripe.z_index = -19
		stripe.color = Color(0.20 + (i % 2) * 0.02, 0.18, 0.14)
		var top := 110.0 + float(i) * 70.0
		stripe.polygon = PackedVector2Array([
			Vector2(-100.0, top),
			Vector2(LEVEL_WIDTH + 150.0, top),
			Vector2(LEVEL_WIDTH + 150.0, top + 34.0),
			Vector2(-100.0, top + 34.0)
		])
		add_child(stripe)

func _create_player() -> void:
	player = CharacterBody2D.new()
	player.name = "Player"
	player.script = player_script
	player.position = Vector2(120.0, 510.0)
	add_child(player)

	var collision := CollisionShape2D.new()
	var shape := RectangleShape2D.new()
	shape.size = Vector2(34.0, 48.0)
	collision.shape = shape
	player.add_child(collision)

	var body_visual := Polygon2D.new()
	body_visual.color = Color(0.95, 0.95, 0.98)
	body_visual.polygon = PackedVector2Array([
		Vector2(-15.0, -24.0),
		Vector2(15.0, -24.0),
		Vector2(15.0, 24.0),
		Vector2(-15.0, 24.0)
	])
	player.add_child(body_visual)

	var hat_visual := Polygon2D.new()
	hat_visual.color = Color(1.0, 1.0, 1.0)
	hat_visual.polygon = PackedVector2Array([
		Vector2(-12.0, -34.0),
		Vector2(12.0, -34.0),
		Vector2(9.0, -24.0),
		Vector2(-9.0, -24.0)
	])
	player.add_child(hat_visual)

	player.set_spawn(player.position)
	player.fell_out.connect(_on_player_fell)

	var camera := Camera2D.new()
	camera.limit_left = 0
	camera.limit_top = 0
	camera.limit_right = int(LEVEL_WIDTH)
	camera.limit_bottom = 920
	camera.position_smoothing_enabled = true
	camera.position_smoothing_speed = 6.0
	camera.enabled = true
	player.add_child(camera)

func _create_level() -> void:
	var floor_segments := [
		{"position": Vector2(320.0, 640.0), "size": Vector2(740.0, 90.0)},
		{"position": Vector2(1180.0, 640.0), "size": Vector2(620.0, 90.0)},
		{"position": Vector2(1980.0, 580.0), "size": Vector2(700.0, 90.0)},
		{"position": Vector2(2900.0, 560.0), "size": Vector2(670.0, 90.0)},
		{"position": Vector2(3840.0, 600.0), "size": Vector2(720.0, 90.0)},
		{"position": Vector2(4780.0, 570.0), "size": Vector2(660.0, 90.0)},
		{"position": Vector2(5680.0, 620.0), "size": Vector2(620.0, 90.0)}
	]
	for segment in floor_segments:
		_create_platform(segment["position"], segment["size"], Color(0.35, 0.28, 0.20))

	var upper_platforms := [
		{"position": Vector2(920.0, 460.0), "size": Vector2(240.0, 36.0)},
		{"position": Vector2(1500.0, 400.0), "size": Vector2(260.0, 36.0)},
		{"position": Vector2(2180.0, 410.0), "size": Vector2(240.0, 36.0)},
		{"position": Vector2(2520.0, 300.0), "size": Vector2(220.0, 34.0)},
		{"position": Vector2(3340.0, 380.0), "size": Vector2(300.0, 36.0)},
		{"position": Vector2(4140.0, 330.0), "size": Vector2(260.0, 36.0)},
		{"position": Vector2(4580.0, 260.0), "size": Vector2(220.0, 34.0)},
		{"position": Vector2(5220.0, 420.0), "size": Vector2(260.0, 36.0)}
	]
	for platform in upper_platforms:
		_create_platform(platform["position"], platform["size"], Color(0.40, 0.33, 0.22))

	_create_ingredient(Vector2(920.0, 410.0))
	_create_ingredient(Vector2(1500.0, 350.0))
	_create_ingredient(Vector2(2520.0, 250.0))
	_create_ingredient(Vector2(3340.0, 330.0))
	_create_ingredient(Vector2(4140.0, 280.0))
	_create_ingredient(Vector2(4580.0, 210.0))
	_create_ingredient(Vector2(5220.0, 370.0))
	_create_ingredient(Vector2(5750.0, 560.0))

	_create_enemy(Vector2(1320.0, 575.0), 1120.0, 1440.0, 120.0)
	_create_enemy(Vector2(2230.0, 525.0), 2010.0, 2330.0, 100.0)
	_create_enemy(Vector2(3390.0, 335.0), 3210.0, 3470.0, 135.0)
	_create_enemy(Vector2(4840.0, 515.0), 4610.0, 4990.0, 125.0)
	_create_enemy(Vector2(5300.0, 360.0), 5090.0, 5350.0, 150.0)

	_create_goal(Vector2(5970.0, 540.0), Vector2(72.0, 120.0))

func _create_platform(position: Vector2, size: Vector2, color: Color) -> void:
	var body := StaticBody2D.new()
	body.position = position
	add_child(body)

	var collision := CollisionShape2D.new()
	var shape := RectangleShape2D.new()
	shape.size = size
	collision.shape = shape
	body.add_child(collision)

	var visual := Polygon2D.new()
	visual.color = color
	visual.polygon = PackedVector2Array([
		Vector2(-size.x * 0.5, -size.y * 0.5),
		Vector2(size.x * 0.5, -size.y * 0.5),
		Vector2(size.x * 0.5, size.y * 0.5),
		Vector2(-size.x * 0.5, size.y * 0.5)
	])
	body.add_child(visual)

	var garnish := Polygon2D.new()
	garnish.color = Color(0.75, 0.52, 0.30)
	garnish.polygon = PackedVector2Array([
		Vector2(-size.x * 0.5, -size.y * 0.5),
		Vector2(size.x * 0.5, -size.y * 0.5),
		Vector2(size.x * 0.5, -size.y * 0.5 + 8.0),
		Vector2(-size.x * 0.5, -size.y * 0.5 + 8.0)
	])
	body.add_child(garnish)

func _create_ingredient(position: Vector2) -> void:
	var ingredient = Area2D.new()
	ingredient.position = position
	ingredient.script = ingredient_script
	add_child(ingredient)

	var collision := CollisionShape2D.new()
	var shape := CircleShape2D.new()
	shape.radius = 13.0
	collision.shape = shape
	ingredient.add_child(collision)

	var visual := Polygon2D.new()
	visual.color = Color(0.95, 0.78, 0.18)
	visual.polygon = PackedVector2Array([
		Vector2(0.0, -16.0),
		Vector2(12.0, -5.0),
		Vector2(15.0, 8.0),
		Vector2(0.0, 16.0),
		Vector2(-15.0, 8.0),
		Vector2(-12.0, -5.0)
	])
	ingredient.add_child(visual)
	ingredient.collected.connect(_on_ingredient_collected)

func _create_enemy(position: Vector2, min_x: float, max_x: float, speed: float) -> void:
	var enemy = Area2D.new()
	enemy.position = position
	enemy.script = enemy_script
	enemy.patrol_min_x = min_x
	enemy.patrol_max_x = max_x
	enemy.move_speed = speed
	add_child(enemy)

	var collision := CollisionShape2D.new()
	var shape := RectangleShape2D.new()
	shape.size = Vector2(36.0, 28.0)
	collision.shape = shape
	enemy.add_child(collision)

	var visual := Polygon2D.new()
	visual.color = Color(0.82, 0.18, 0.12)
	visual.polygon = PackedVector2Array([
		Vector2(-18.0, -14.0),
		Vector2(18.0, -14.0),
		Vector2(18.0, 14.0),
		Vector2(-18.0, 14.0)
	])
	enemy.add_child(visual)
	enemy.player_touched.connect(_on_enemy_touched)

func _create_goal(position: Vector2, size: Vector2) -> void:
	var goal = Area2D.new()
	goal.position = position
	goal.script = goal_script
	add_child(goal)

	var collision := CollisionShape2D.new()
	var shape := RectangleShape2D.new()
	shape.size = size
	collision.shape = shape
	goal.add_child(collision)

	var frame := Polygon2D.new()
	frame.color = Color(0.20, 0.65, 0.30, 0.6)
	frame.polygon = PackedVector2Array([
		Vector2(-size.x * 0.5, -size.y * 0.5),
		Vector2(size.x * 0.5, -size.y * 0.5),
		Vector2(size.x * 0.5, size.y * 0.5),
		Vector2(-size.x * 0.5, size.y * 0.5)
	])
	goal.add_child(frame)
	goal.player_reached.connect(_on_goal_reached)

func _create_ui() -> void:
	var canvas := CanvasLayer.new()
	add_child(canvas)

	var root := Control.new()
	root.set_anchors_preset(Control.PRESET_FULL_RECT)
	root.mouse_filter = Control.MOUSE_FILTER_IGNORE
	canvas.add_child(root)

	hud_objective = Label.new()
	hud_objective.position = Vector2(24.0, 20.0)
	hud_objective.add_theme_color_override("font_color", Color(0.98, 0.97, 0.95))
	root.add_child(hud_objective)

	hud_timers = Label.new()
	hud_timers.position = Vector2(24.0, 48.0)
	hud_timers.add_theme_color_override("font_color", Color(0.94, 0.90, 0.83))
	root.add_child(hud_timers)

	hud_controls = Label.new()
	hud_controls.position = Vector2(24.0, 88.0)
	hud_controls.text = "Move: A/D or Arrow Keys   Jump: Space   Restart: R"
	hud_controls.add_theme_color_override("font_color", Color(0.76, 0.88, 0.97))
	root.add_child(hud_controls)

	hud_status = Label.new()
	hud_status.position = Vector2(24.0, 124.0)
	hud_status.add_theme_color_override("font_color", Color(0.98, 0.79, 0.47))
	root.add_child(hud_status)

	hud_end = Label.new()
	hud_end.position = Vector2(280.0, 255.0)
	hud_end.size = Vector2(720.0, 220.0)
	hud_end.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	hud_end.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	hud_end.add_theme_color_override("font_color", Color(0.99, 0.98, 0.96))
	hud_end.visible = false
	root.add_child(hud_end)

func _update_hud() -> void:
	var stew_seconds := int(ceil(cook_timer))
	var deadline_left := int(max(0.0, ceil(SERVICE_DEADLINE - elapsed_time)))
	hud_objective.text = "Ingredients: %d / %d   Deaths: %d" % [ingredient_count, TOTAL_INGREDIENTS, death_count]
	hud_timers.text = "Stew Ready In: %ds   Service Deadline Left: %ds" % [stew_seconds, deadline_left]

func _set_status(text: String, duration := 3.0) -> void:
	hud_status.text = text
	status_timer = duration

func _on_ingredient_collected() -> void:
	if game_over:
		return

	ingredient_count += 1
	if ingredient_count >= TOTAL_INGREDIENTS:
		ingredient_count = TOTAL_INGREDIENTS
		_set_status("All ingredients collected. Reach the window when stew timer hits zero.", 4.0)
	else:
		_set_status("Ingredient collected: %d / %d" % [ingredient_count, TOTAL_INGREDIENTS], 2.4)
	_update_hud()

func _on_enemy_touched() -> void:
	_respawn_player("You were hit by a kitchen hazard.")

func _on_player_fell() -> void:
	_respawn_player("You slipped off the kitchen line.")

func _respawn_player(reason: String) -> void:
	if game_over:
		return

	death_count += 1
	cook_timer = clamp(cook_timer + RESPAWN_PENALTY, 0.0, STEW_COOK_TIME)
	player.respawn()
	_set_status("%s +%ds stew delay." % [reason, int(RESPAWN_PENALTY)], 3.0)
	_update_hud()

func _on_goal_reached() -> void:
	if game_over:
		return

	if ingredient_count < TOTAL_INGREDIENTS:
		_set_status("Collect %d more ingredients before delivering." % [TOTAL_INGREDIENTS - ingredient_count], 2.4)
		return

	if cook_timer > 0.0:
		_set_status("Stew still cooking for %d seconds." % int(ceil(cook_timer)), 2.4)
		return

	_end_game(true, "Order delivered successfully.")

func _end_game(won: bool, message: String) -> void:
	game_over = true
	player.set_physics_process(false)
	var title := "Service Complete" if won else "Shift Failed"
	hud_end.text = "%s\n%s\nPress R to restart." % [title, message]
	hud_end.visible = true
	_set_status("")
