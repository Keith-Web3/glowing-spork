using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool IsGameOver => _gameOver;

    private const int TotalIngredients = 8;
    private const float StewCookTime = 180.0f;
    private const float ServiceDeadline = 420.0f;
    private const float RespawnPenalty = 4.0f;
    private const float LevelWidth = 62.0f;

    private PlayerController _player;
    private Transform _worldRoot;
    private Sprite _squareSprite;

    private Text _objectiveText;
    private Text _timersText;
    private Text _controlsText;
    private Text _statusText;
    private Text _endText;

    private int _ingredientCount;
    private int _deathCount;
    private float _cookTimer = StewCookTime;
    private float _elapsedTime;
    private float _statusTimer;
    private float _controlsElapsed;
    private bool _gameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Start()
    {
        BuildWorld();
        BuildUI();
        UpdateHud();
    }

    private void Update()
    {
        if (_gameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }

            return;
        }

        _elapsedTime += Time.deltaTime;
        _cookTimer = Mathf.Max(0.0f, _cookTimer - Time.deltaTime);
        _controlsElapsed += Time.deltaTime;

        if (_controlsText != null && _controlsElapsed > 22.0f)
        {
            _controlsText.enabled = false;
        }

        if (_statusTimer > 0.0f)
        {
            _statusTimer = Mathf.Max(0.0f, _statusTimer - Time.deltaTime);
            if (_statusTimer == 0.0f && _statusText != null)
            {
                _statusText.text = string.Empty;
            }
        }

        if (_elapsedTime >= ServiceDeadline)
        {
            EndRun(false, "Service deadline missed.");
            return;
        }

        UpdateHud();
    }

    public void CollectIngredient(GameObject pickup)
    {
        if (_gameOver)
        {
            return;
        }

        _ingredientCount = Mathf.Min(TotalIngredients, _ingredientCount + 1);
        Destroy(pickup);

        if (_ingredientCount == TotalIngredients)
        {
            SetStatus("All ingredients found. Deliver after stew timer reaches zero.", 4.0f);
        }
        else
        {
            SetStatus($"Ingredient collected: {_ingredientCount}/{TotalIngredients}", 2.4f);
        }

        UpdateHud();
    }

    public void RespawnPlayer(string reason)
    {
        if (_gameOver || _player == null)
        {
            return;
        }

        _deathCount += 1;
        _cookTimer = Mathf.Clamp(_cookTimer + RespawnPenalty, 0.0f, StewCookTime);
        _player.Respawn();
        SetStatus($"{reason} +{RespawnPenalty:0}s stew delay.", 3.0f);
        UpdateHud();
    }

    public void TryFinishRun()
    {
        if (_gameOver)
        {
            return;
        }

        if (_ingredientCount < TotalIngredients)
        {
            var remaining = TotalIngredients - _ingredientCount;
            SetStatus($"Collect {remaining} more ingredient(s) first.", 2.4f);
            return;
        }

        if (_cookTimer > 0.0f)
        {
            SetStatus($"Stew still cooking: {Mathf.CeilToInt(_cookTimer)}s remaining.", 2.4f);
            return;
        }

        EndRun(true, "Order delivered successfully.");
    }

    private void EndRun(bool won, string detail)
    {
        _gameOver = true;

        if (_player != null)
        {
            _player.Freeze();
        }

        if (_statusText != null)
        {
            _statusText.text = string.Empty;
        }

        if (_endText != null)
        {
            _endText.enabled = true;
            _endText.text = (won ? "Service Complete" : "Shift Failed") + "\n" + detail + "\nPress R to restart.";
        }

        UpdateHud();
    }

    private void BuildWorld()
    {
        Physics2D.gravity = new Vector2(0.0f, -25.0f);

        _worldRoot = new GameObject("World").transform;

        BuildCamera();
        BuildBackground();
        BuildPlatforms();
        BuildPlayer();
        BuildIngredients();
        BuildEnemies();
        BuildGoalZone();
    }

    private void BuildCamera()
    {
        var cameraObject = Camera.main != null ? Camera.main.gameObject : new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";

        var camera = cameraObject.GetComponent<Camera>();
        if (camera == null)
        {
            camera = cameraObject.AddComponent<Camera>();
        }

        camera.orthographic = true;
        camera.orthographicSize = 5.7f;
        camera.backgroundColor = new Color(0.14f, 0.14f, 0.16f);
        cameraObject.transform.position = new Vector3(2.5f, -0.5f, -10.0f);

        if (cameraObject.GetComponent<AudioListener>() == null)
        {
            cameraObject.AddComponent<AudioListener>();
        }
    }

    private void BuildBackground()
    {
        for (var i = 0; i < 8; i++)
        {
            var y = -6.0f + i * 1.6f;
            var shade = i % 2 == 0 ? 0.24f : 0.20f;
            CreateVisualBlock(
                $"BackdropStripe_{i}",
                new Vector2(LevelWidth * 0.5f, y),
                new Vector2(LevelWidth + 10.0f, 0.8f),
                new Color(shade, 0.18f, 0.13f),
                -10,
                _worldRoot
            );
        }
    }

    private void BuildPlatforms()
    {
        CreatePlatform(new Vector2(3.2f, -4.0f), new Vector2(7.4f, 1.0f), new Color(0.36f, 0.28f, 0.20f));
        CreatePlatform(new Vector2(11.8f, -4.0f), new Vector2(6.2f, 1.0f), new Color(0.36f, 0.28f, 0.20f));
        CreatePlatform(new Vector2(19.8f, -3.4f), new Vector2(7.0f, 1.0f), new Color(0.36f, 0.28f, 0.20f));
        CreatePlatform(new Vector2(29.0f, -3.2f), new Vector2(6.7f, 1.0f), new Color(0.36f, 0.28f, 0.20f));
        CreatePlatform(new Vector2(38.4f, -3.6f), new Vector2(7.2f, 1.0f), new Color(0.36f, 0.28f, 0.20f));
        CreatePlatform(new Vector2(47.8f, -3.3f), new Vector2(6.6f, 1.0f), new Color(0.36f, 0.28f, 0.20f));
        CreatePlatform(new Vector2(56.8f, -3.8f), new Vector2(6.2f, 1.0f), new Color(0.36f, 0.28f, 0.20f));

        CreatePlatform(new Vector2(9.2f, -2.1f), new Vector2(2.4f, 0.45f), new Color(0.42f, 0.33f, 0.23f));
        CreatePlatform(new Vector2(15.0f, -1.5f), new Vector2(2.6f, 0.45f), new Color(0.42f, 0.33f, 0.23f));
        CreatePlatform(new Vector2(21.8f, -1.6f), new Vector2(2.4f, 0.45f), new Color(0.42f, 0.33f, 0.23f));
        CreatePlatform(new Vector2(25.2f, -0.5f), new Vector2(2.2f, 0.42f), new Color(0.42f, 0.33f, 0.23f));
        CreatePlatform(new Vector2(33.4f, -1.3f), new Vector2(3.0f, 0.45f), new Color(0.42f, 0.33f, 0.23f));
        CreatePlatform(new Vector2(41.4f, -0.8f), new Vector2(2.6f, 0.45f), new Color(0.42f, 0.33f, 0.23f));
        CreatePlatform(new Vector2(45.8f, -0.1f), new Vector2(2.2f, 0.42f), new Color(0.42f, 0.33f, 0.23f));
        CreatePlatform(new Vector2(52.2f, -1.7f), new Vector2(2.6f, 0.45f), new Color(0.42f, 0.33f, 0.23f));
    }

    private void BuildPlayer()
    {
        var spawnPoint = new Vector3(1.2f, -2.5f, 0.0f);
        var playerObject = CreateVisualBlock(
            "Player",
            spawnPoint,
            new Vector2(0.85f, 1.15f),
            new Color(0.96f, 0.96f, 0.98f),
            4,
            _worldRoot
        );

        playerObject.tag = "Player";

        var hatObject = CreateVisualBlock(
            "ChefHat",
            spawnPoint + new Vector3(0.0f, 0.72f, 0.0f),
            new Vector2(0.62f, 0.32f),
            Color.white,
            5,
            playerObject.transform
        );
        hatObject.transform.localPosition = new Vector3(0.0f, 0.72f, 0.0f);

        var rigidbody = playerObject.AddComponent<Rigidbody2D>();
        rigidbody.gravityScale = 2.8f;
        rigidbody.freezeRotation = true;
        rigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;

        var box = playerObject.AddComponent<BoxCollider2D>();
        box.size = new Vector2(0.85f, 1.15f);

        _player = playerObject.AddComponent<PlayerController>();
        _player.Initialize(spawnPoint);

        var follow = Camera.main.GetComponent<CameraFollow>();
        if (follow == null)
        {
            follow = Camera.main.gameObject.AddComponent<CameraFollow>();
        }

        follow.Configure(_player.transform, 0.0f, LevelWidth - 2.0f);
    }

    private void BuildIngredients()
    {
        CreateIngredient(new Vector2(9.2f, -1.5f));
        CreateIngredient(new Vector2(15.0f, -0.9f));
        CreateIngredient(new Vector2(25.2f, 0.0f));
        CreateIngredient(new Vector2(33.4f, -0.7f));
        CreateIngredient(new Vector2(41.4f, -0.2f));
        CreateIngredient(new Vector2(45.8f, 0.5f));
        CreateIngredient(new Vector2(52.2f, -1.1f));
        CreateIngredient(new Vector2(57.5f, -2.8f));
    }

    private void BuildEnemies()
    {
        CreateEnemy(new Vector2(13.2f, -3.2f), 11.2f, 14.4f, 2.4f);
        CreateEnemy(new Vector2(22.3f, -2.7f), 20.1f, 23.3f, 2.0f);
        CreateEnemy(new Vector2(33.9f, -0.8f), 32.1f, 34.7f, 2.7f);
        CreateEnemy(new Vector2(48.4f, -2.6f), 46.1f, 49.9f, 2.5f);
        CreateEnemy(new Vector2(53.0f, -1.0f), 50.9f, 53.5f, 3.0f);
    }

    private void BuildGoalZone()
    {
        var goal = CreateVisualBlock(
            "ServiceWindow",
            new Vector2(59.7f, -2.8f),
            new Vector2(1.2f, 2.0f),
            new Color(0.20f, 0.68f, 0.31f, 0.55f),
            1,
            _worldRoot
        );

        var collider = goal.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(1.2f, 2.0f);
        collider.isTrigger = true;

        goal.AddComponent<GoalZone>();
    }

    private void CreatePlatform(Vector2 center, Vector2 size, Color color)
    {
        var platform = CreateVisualBlock("Platform", center, size, color, 2, _worldRoot);

        var collider = platform.AddComponent<BoxCollider2D>();
        collider.size = size;

        var garnish = CreateVisualBlock(
            "CounterTrim",
            center + new Vector2(0.0f, size.y * 0.5f - 0.05f),
            new Vector2(size.x, 0.10f),
            new Color(0.77f, 0.54f, 0.31f),
            3,
            platform.transform
        );
        garnish.transform.localPosition = new Vector3(0.0f, size.y * 0.5f - 0.05f, 0.0f);
    }

    private void CreateIngredient(Vector2 position)
    {
        var ingredient = CreateVisualBlock(
            "Ingredient",
            position,
            new Vector2(0.45f, 0.45f),
            new Color(0.96f, 0.80f, 0.20f),
            6,
            _worldRoot
        );

        var collider = ingredient.AddComponent<CircleCollider2D>();
        collider.radius = 0.23f;
        collider.isTrigger = true;

        ingredient.AddComponent<IngredientPickup>();
    }

    private void CreateEnemy(Vector2 start, float minX, float maxX, float speed)
    {
        var enemy = CreateVisualBlock(
            "KitchenHazard",
            start,
            new Vector2(0.9f, 0.65f),
            new Color(0.82f, 0.18f, 0.12f),
            5,
            _worldRoot
        );

        var collider = enemy.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(0.9f, 0.65f);
        collider.isTrigger = true;

        var body = enemy.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;

        var patrol = enemy.AddComponent<EnemyPatrol>();
        patrol.Configure(minX, maxX, speed);
    }

    private void BuildUI()
    {
        var canvasObject = new GameObject("HUD");
        canvasObject.transform.SetParent(transform);

        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        _objectiveText = CreateText(canvas.transform, "ObjectiveText", 18.0f, -18.0f, TextAnchor.UpperLeft, 24, new Color(0.98f, 0.98f, 0.95f));
        _timersText = CreateText(canvas.transform, "TimersText", 18.0f, -48.0f, TextAnchor.UpperLeft, 22, new Color(0.94f, 0.90f, 0.84f));
        _controlsText = CreateText(canvas.transform, "ControlsText", 18.0f, -82.0f, TextAnchor.UpperLeft, 20, new Color(0.76f, 0.88f, 0.97f));
        _statusText = CreateCenteredText(canvas.transform, "StatusText", new Vector2(0.0f, -28.0f), new Vector2(860.0f, 60.0f), 24, new Color(0.98f, 0.79f, 0.47f));
        _endText = CreateCenteredText(canvas.transform, "EndText", new Vector2(0.0f, 0.0f), new Vector2(920.0f, 220.0f), 36, new Color(0.99f, 0.98f, 0.96f));

        _controlsText.text = "Move: A/D or Arrow Keys   Jump: Space   Restart: R";
        _endText.enabled = false;
    }

    private Text CreateText(Transform parent, string name, float x, float y, TextAnchor alignment, int fontSize, Color color)
    {
        var textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);

        var text = textObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;

        var rect = text.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.0f, 1.0f);
        rect.anchorMax = new Vector2(0.0f, 1.0f);
        rect.pivot = new Vector2(0.0f, 1.0f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(960.0f, 48.0f);

        return text;
    }

    private Text CreateCenteredText(Transform parent, string name, Vector2 anchoredPos, Vector2 size, int fontSize, Color color)
    {
        var textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);

        var text = textObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;

        var rect = text.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = size;

        return text;
    }

    private void UpdateHud()
    {
        if (_objectiveText != null)
        {
            _objectiveText.text = $"Ingredients: {_ingredientCount}/{TotalIngredients}   Deaths: {_deathCount}";
        }

        if (_timersText != null)
        {
            var stewSeconds = Mathf.CeilToInt(_cookTimer);
            var deadlineLeft = Mathf.Max(0, Mathf.CeilToInt(ServiceDeadline - _elapsedTime));
            _timersText.text = $"Stew Ready In: {stewSeconds}s   Service Deadline Left: {deadlineLeft}s";
        }
    }

    private void SetStatus(string message, float duration)
    {
        if (_statusText == null)
        {
            return;
        }

        _statusText.text = message;
        _statusTimer = duration;
    }

    private GameObject CreateVisualBlock(string name, Vector2 center, Vector2 size, Color color, int sortingOrder, Transform parent)
    {
        var block = new GameObject(name);
        block.transform.SetParent(parent, true);
        block.transform.position = new Vector3(center.x, center.y, 0.0f);

        var renderer = block.AddComponent<SpriteRenderer>();
        renderer.sprite = GetSquareSprite();
        renderer.drawMode = SpriteDrawMode.Sliced;
        renderer.size = size;
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;

        return block;
    }

    private Sprite GetSquareSprite()
    {
        if (_squareSprite == null)
        {
            _squareSprite = Sprite.Create(
                Texture2D.whiteTexture,
                new Rect(0.0f, 0.0f, 1.0f, 1.0f),
                new Vector2(0.5f, 0.5f),
                1.0f
            );
        }

        return _squareSprite;
    }
}
