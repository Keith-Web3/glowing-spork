using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 7.0f;
    [SerializeField] private float jumpVelocity = 12.0f;
    [SerializeField] private float fallLimitY = -12.0f;

    private Rigidbody2D _rb;
    private int _groundContacts;
    private Vector3 _spawnPoint;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Vector3 spawnPoint)
    {
        _spawnPoint = spawnPoint;
        Respawn();
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameOver)
        {
            return;
        }

        var horizontal = Input.GetAxisRaw("Horizontal");
        _rb.velocity = new Vector2(horizontal * moveSpeed, _rb.velocity.y);

        if (Input.GetButtonDown("Jump") && _groundContacts > 0)
        {
            _rb.velocity = new Vector2(_rb.velocity.x, jumpVelocity);
        }

        if (transform.position.y < fallLimitY)
        {
            GameManager.Instance.RespawnPlayer("You fell off the kitchen line.");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.isTrigger)
        {
            _groundContacts++;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!collision.collider.isTrigger)
        {
            _groundContacts = Mathf.Max(0, _groundContacts - 1);
        }
    }

    public void Respawn()
    {
        transform.position = _spawnPoint;
        _rb.velocity = Vector2.zero;
        _rb.angularVelocity = 0.0f;
    }

    public void Freeze()
    {
        _rb.velocity = Vector2.zero;
        _rb.simulated = false;
        enabled = false;
    }
}
