using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CT.SceneGroups
{
    [CreateAssetMenu(fileName = "Scene Group", menuName = "Scene/Scene Group")]
    public class SceneGroup : ScriptableObject
    {
        [SerializeField] private SceneAsset[] sceneAssets;

        public void Open()
        {
            for (var index = 0; index < sceneAssets.Length; index++)
            {
                var sceneAsset = sceneAssets[index];
                string path = AssetDatabase.GetAssetPath(sceneAsset);
                EditorSceneManager.OpenScene(path, index == 0 ? OpenSceneMode.Single : OpenSceneMode.Additive);
            }
        }
    }
}