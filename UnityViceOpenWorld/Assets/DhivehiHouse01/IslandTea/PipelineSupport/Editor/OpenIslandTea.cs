using UnityEditor;
using UnityEditor.SceneManagement;
namespace Certainity.IslandTea.Editor {
 public static class OpenIslandTea {
  [MenuItem("Tools/Certainity/Dhivehi House/Open Island Tea")]
  public static void Open() {if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene("Assets/DhivehiHouse01/IslandTea/IslandTea.unity");}
 }
}
