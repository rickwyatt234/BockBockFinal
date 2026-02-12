using UnityEngine;
using BockBock.Core.Framework;

public static class BootStrapper
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoInitialize()
    {
        if (GameRoot.Instance != null)
            return;

        var prefab = Resources.Load<GameObject>("GameRoot");
        if (prefab == null)
        {
            Debug.LogError("[BootStrapper] GameRoot prefab not found in Resources.");
            return;
        }

        Object.Instantiate(prefab);
    }
}
