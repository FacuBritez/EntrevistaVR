using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class LevelManager : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneLoadedCallback()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene != SceneManager.GetActiveScene())
            return;

        // Las escenas sin LightingDataAsset bakeado no recalculan el ambient probe
        // automáticamente al cargarse desde otra escena, heredando iluminación incorrecta.
        if (!SceneHasBakedLighting())
            DynamicGI.UpdateEnvironment();
    }

    private static bool SceneHasBakedLighting()
    {
#if UNITY_EDITOR
        if (Lightmapping.lightingDataAsset != null)
            return true;
#endif
        LightmapData[] lightmaps = LightmapSettings.lightmaps;
        return lightmaps != null && lightmaps.Length > 0;
    }

    public void ChangeLevel(string levelName)
    {
        SceneManager.LoadScene(levelName);
    }
}
