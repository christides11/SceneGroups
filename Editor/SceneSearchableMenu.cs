using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CT.SceneGroups
{
    public class SceneSearchableMenu : ScriptableObject, ISearchWindowProvider
    {
        public List<SearchTreeEntry> CreateSearchTree(SearchWindowContext context)
        {
            List<SearchTreeEntry> tree = new List<SearchTreeEntry>();

            SearchTreeGroupEntry group = new SearchTreeGroupEntry(new GUIContent("Scene Assets"), 0);
            tree.Add(group);

            SearchTreeGroupEntry collections = new SearchTreeGroupEntry(new GUIContent("Scene Groups", EditorGUIUtility.IconContent("SceneSet Icon").image), 1);
            tree.Add(collections);

            string[] guilds = AssetDatabase.FindAssets("t:SceneGroup");
            foreach (string guid in guilds)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var sceneGroupAsset = AssetDatabase.LoadAssetAtPath<SceneGroup>(path);
                SearchTreeEntry entry = new SearchTreeEntry(new GUIContent(sceneGroupAsset.name,
                    EditorGUIUtility.ObjectContent(sceneGroupAsset, typeof(SceneGroup)).image));
                entry.level = 2;
                entry.userData = sceneGroupAsset;
                tree.Add(entry);
            }
            
            SearchTreeGroupEntry scenes = new SearchTreeGroupEntry(new GUIContent("Scenes", EditorGUIUtility.IconContent("SceneAsset Icon").image), 1);
            tree.Add(scenes);
            
            string[] sceneGuids = AssetDatabase.FindAssets("t:SceneAsset");
            foreach (string guid in sceneGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
                SearchTreeEntry entry = new SearchTreeEntry(new GUIContent(sceneAsset.name,
                    EditorGUIUtility.ObjectContent(sceneAsset, typeof(SceneAsset)).image));
                entry.level = 2;
                entry.userData = sceneAsset;
                tree.Add(entry);
            }
            
            return tree;
        }

        public bool OnSelectEntry(SearchTreeEntry SearchTreeEntry, SearchWindowContext context)
        {
            if (SearchTreeEntry.userData is SceneGroup sceneGroup)
            {
                sceneGroup.Open();
                return true;
            }else if (SearchTreeEntry.userData is SceneAsset asset)
            {
                EditorSceneManager.OpenScene(AssetDatabase.GetAssetPath(asset));
                return true;
            }
            return false;
        }
    }
}