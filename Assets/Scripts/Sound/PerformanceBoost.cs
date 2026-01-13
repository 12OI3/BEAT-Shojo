using UnityEngine;
using System.Collections;

public class PerformanceBoost : MonoBehaviour
{
    [Header("CPU Optimization")]
    public bool enableCPUOptimization = true;
    public int targetPhysicsRate = 90;
    public bool disableVSync = true;

    [Header("Memory Optimization")]
    public bool prewarmCommonAssets = true;
    public bool optimizeGarbageCollection = true;

    void Awake()
    {
        // Ensure only one instance exists
        if (FindObjectsOfType<PerformanceBoost>().Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
        ApplyPerformanceSettings();
    }

    void ApplyPerformanceSettings()
    {
        if (enableCPUOptimization)
        {
            // Physics optimization
            Time.fixedDeltaTime = 1f / targetPhysicsRate;

            // Rendering optimization
            if (disableVSync)
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = 120;
            }

            // Platform-specific optimizations
            if (Application.isMobilePlatform)
            {
                Application.runInBackground = false;
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
            }
        }

        // Garbage collection optimization
        if (optimizeGarbageCollection && !Application.isEditor)
        {
            UnityEngine.Scripting.GarbageCollector.GCMode =
                UnityEngine.Scripting.GarbageCollector.Mode.Disabled;
        }

        if (prewarmCommonAssets)
        {
            StartCoroutine(PrewarmAssets());
        }

        Debug.Log("⚡ Performance Boost: Settings applied successfully");
    }

    IEnumerator PrewarmAssets()
    {
        Debug.Log("⚡ Performance Boost: Prewarming common assets");

        // Preload common assets to reduce runtime loading
        Resources.LoadAsync<GameObject>("Common/Prefabs");
        Resources.LoadAsync<Material>("Common/Materials");

        yield return new WaitForEndOfFrame();

        Debug.Log("⚡ Performance Boost: Asset prewarming completed");
    }

    void Update()
    {
        // Manual garbage collection trigger (for testing)
        if (Input.GetKeyDown(KeyCode.G))
        {
            System.GC.Collect();
            Debug.Log("🗑️ Manual garbage collection triggered");
        }
    }
}