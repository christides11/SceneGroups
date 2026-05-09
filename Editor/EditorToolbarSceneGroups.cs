using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.Toolbars;
using UnityEngine;

namespace CT.SceneGroups
{
    public class EditorToolbarSceneGroups
    {
        [MainToolbarElement("Scene Groups", defaultDockPosition = MainToolbarDockPosition.Right)]
        public static MainToolbarElement GetSceneGroupButton()
        {
            Texture2D assetIcon = EditorGUIUtility.IconContent("SceneAsset Icon").image as Texture2D;
            return new MainToolbarButton(new MainToolbarContent("Scene Groups", assetIcon, ""), OpenSearchableMenu);
        }

        private static void OpenSearchableMenu()
        {
            SearchWindow.Open(new SearchWindowContext(EditorGUIUtility.GUIToScreenPoint(Event.current.mousePosition)), new SceneSearchableMenu());
        }

        private static void OnOpenSceneGroupsMenu()
        {
            string[] guilds = AssetDatabase.FindAssets("t:SceneGroup");
            GenericMenu menu = new GenericMenu();

            foreach (string guid in guilds)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneGroup>(path);
                menu.AddItem(new GUIContent(sceneAsset.name), false, () => { sceneAsset.Open(); });
            }
            menu.ShowAsContext();
        }
    }
}