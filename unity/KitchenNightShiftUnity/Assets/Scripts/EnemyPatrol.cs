using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EnemyPatrol : MonoBehaviour
{
    [SerializeField] private float minX;
    [SerializeField] private float maxX;
    [SerializeField] private float speed = 2.5f;

    private float _direction = 1.0f;

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameOver)
        {
            return;
        }

        var current = transform.position;
        current.x += speed * _direction * Time.deltaTime;

        if (current.x <= minX)
        {
            current.x = minX;
            _direction = 1.0f;
        }
        else if (current.x >= maxX)
        {
            current.x = maxX;
            _direction = -1.0f;
        }

        transform.position = current;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && GameManager.Instance != null)
        {
            GameManager.Instance.RespawnPlayer("A kitchen hazard knocked you back.");
        }
    }

    public void Configure(float patrolMinX, float patrolMaxX, float patrolSpeed)
    {
        minX = patrolMinX;
        maxX = patrolMaxX;
        speed = patrolSpeed;
    }
}
