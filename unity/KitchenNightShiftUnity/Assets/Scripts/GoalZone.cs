using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class GoalZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && GameManager.Instance != null && !GameManager.Instance.IsGameOver)
        {
            GameManager.Instance.TryFinishRun();
        }
    }
}
