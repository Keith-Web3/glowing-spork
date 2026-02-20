using UnityEngine;

public static class KitchenBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BootstrapGame()
    {
        if (Object.FindObjectOfType<GameManager>() != null)
        {
            return;
        }

        var managerObject = new GameObject("KitchenGameManager");
        managerObject.AddComponent<GameManager>();
    }
}
