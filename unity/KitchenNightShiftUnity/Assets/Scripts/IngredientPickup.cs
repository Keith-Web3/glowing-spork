using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class IngredientPickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || GameManager.Instance == null || GameManager.Instance.IsGameOver)
        {
            return;
        }

        GameManager.Instance.CollectIngredient(gameObject);
    }
}
