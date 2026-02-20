extends CharacterBody2D

signal fell_out

@export var move_speed := 260.0
@export var jump_velocity := -560.0
@export var acceleration := 2200.0
@export var deceleration := 2600.0
@export var gravity_scale := 1.0
@export var fall_limit := 980.0

var spawn_position := Vector2.ZERO

func _physics_process(delta: float) -> void:
	var gravity := ProjectSettings.get_setting("physics/2d/default_gravity") * gravity_scale
	if not is_on_floor():
		velocity.y += gravity * delta

	var axis := Input.get_axis("move_left", "move_right")
	if axis != 0.0:
		velocity.x = move_toward(velocity.x, axis * move_speed, acceleration * delta)
	else:
		velocity.x = move_toward(velocity.x, 0.0, deceleration * delta)

	if is_on_floor() and Input.is_action_just_pressed("jump"):
		velocity.y = jump_velocity

	move_and_slide()

	if global_position.y > fall_limit:
		fell_out.emit()

func set_spawn(position: Vector2) -> void:
	spawn_position = position

func respawn() -> void:
	global_position = spawn_position
	velocity = Vector2.ZERO
