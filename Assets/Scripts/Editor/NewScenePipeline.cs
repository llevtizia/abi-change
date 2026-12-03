using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.SceneTemplate;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NewScenePipeline : ISceneTemplatePipeline
{
    public virtual bool IsValidTemplateForInstantiation(SceneTemplateAsset sceneTemplateAsset)
    {
        return true;
    }

    public virtual void BeforeTemplateInstantiation(SceneTemplateAsset sceneTemplateAsset, bool isAdditive, string sceneName)
    {

    }

    public virtual void AfterTemplateInstantiation(SceneTemplateAsset sceneTemplateAsset, Scene scene, bool isAdditive, string sceneName)
    {
        if (!EditorUtility.DisplayDialog("Save", "Save the scene?", "Yes", "No"))
            return;

        string path = EditorUtility.SaveFilePanel("Save Scene As", "Assets/Scenes", sceneName, "unity");
        string[] fileSections = path.Split('/', '\\').Last().Split('.');
        string fileName = "";
        for (int i = 0; i < fileSections.Length - 1; i++)
        {
            fileName += fileSections[i];
        }

        if (string.IsNullOrEmpty(path))
            return;

        path = FileUtil.GetProjectRelativePath(path);
        EditorSceneManager.SaveScene(scene, path);
        AssetDatabase.Refresh();

        GameSettings settings = AssetDatabase.LoadAssetAtPath<GameSettings>("Assets/Settings/GameSettings.asset");
        SceneAsset sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
        if (settings != null)
        {
            LevelWindowSettings.instance.AddScene(sceneAsset);
            settings.AddScene(fileName);
        }


    }
}
