using UnityEngine;
using UnityEngine.SceneManagement;

public class Loader : MonoBehaviour
{
    public enum Scene
    {
        MainMenu,
        LoadingScene,
        GameplayScene
    }
    private static Scene targetScene;

    public static void Load(Scene sceneTarget)
    {
        Loader.targetScene = sceneTarget;
        SceneManager.LoadScene(Scene.LoadingScene.ToString());
    }

    public static Scene GetTargetScene() => targetScene;
}
