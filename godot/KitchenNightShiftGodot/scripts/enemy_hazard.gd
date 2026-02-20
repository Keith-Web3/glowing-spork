extends Area2D

signal player_touched

@export var patrol_min_x := 0.0
@export var patrol_max_x := 240.0
@export var move_speed := 120.0

var direction := 1.0

func _ready() -> void:
	body_entered.connect(_on_body_entered)

func _process(delta: float) -> void:
	global_position.x += direction * move_speed * delta
	if global_position.x <= patrol_min_x:
		global_position.x = patrol_min_x
		direction = 1.0
	elif global_position.x >= patrol_max_x:
		global_position.x = patrol_max_x
		direction = -1.0

func _on_body_entered(body: Node) -> void:
	if body.name == "Player":
		player_touched.emit()
