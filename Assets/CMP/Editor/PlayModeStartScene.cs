using UnityEditor;
using UnityEditor.SceneManagement;

namespace CMP.Editor
{
    // Makes Play Mode start from the main menu, like a build, whichever scene is open.
    [InitializeOnLoad]
    public static class PlayModeStartScene
    {
        private const string MainMenuScenePath = "Assets/Scenes/MainMenuScene.unity";

        static PlayModeStartScene()
        {
            EditorApplication.delayCall += () =>
            {
                EditorSceneManager.playModeStartScene =
                    UnityEditor.AssetDatabase.LoadAssetAtPath<SceneAsset>(MainMenuScenePath);
            };
        }
    }
}
