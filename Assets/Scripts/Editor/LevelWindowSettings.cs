using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

[FilePathAttribute("Assets/Settings/LevelWindowSettings.asset", FilePathAttribute.Location.ProjectFolder)]
public class LevelWindowSettings : ScriptableSingleton<LevelWindowSettings>
{
    public GameSettings gameSettings;

    public SceneAsset[] levels;
    public List<InventoryItem> startingInventory;
    public Switch[] levelSwitches;
    public Switch[] gameSwitches;

    [TextArea(3, 10)]
    public string levelDescription;

    [SerializeReference]
    public Condition endCondition;

    public void AddScene(SceneAsset scene)
    {
        levels = levels.Append(scene).ToArray();
    }

    public void UpdateSettings(LevelLogic levelLogic, InventoryManager inventoryManager)
    {
        endCondition = levelLogic.EndCondition;
        levelSwitches = levelLogic.LevelSwitches;
        levelDescription = levelLogic.LevelDescription;
        startingInventory = inventoryManager.Items;

        if (gameSettings == null) return;
        gameSwitches = gameSettings.Switches;

        var scenes = gameSettings.LevelNames.Select(x => AssetDatabase.FindAssetGUIDs($"t:Scene {x}").FirstOrDefault()).ToArray();
        levels = scenes.Select(x => x != null ? AssetDatabase.LoadAssetByGUID<SceneAsset>(x) : null).ToArray();

    }

    public void SaveSettings(LevelLogic levelLogic, InventoryManager inventoryManager)
    {
        if (Application.isPlaying) return;

        gameSettings.SetData(levels.Select(x => x != null ? x.name : "").ToArray(), gameSwitches);
        EditorUtility.SetDirty(gameSettings);

        levelLogic.SetData(levelDescription, endCondition, levelSwitches);

        foreach (SceneAsset scene in levels)
        {
            string path = AssetDatabase.GetAssetPath(scene);
            if (!EditorBuildSettings.scenes.Any(x => x.path == path))
            {
                EditorBuildSettings.scenes = EditorBuildSettings.scenes.Append(new EditorBuildSettingsScene(path, true)).ToArray();
            }
        }

        inventoryManager.SetItems(startingInventory);

        // Record the modification as a Prefab override
        PrefabUtility.RecordPrefabInstancePropertyModifications(levelLogic);
        PrefabUtility.RecordPrefabInstancePropertyModifications(inventoryManager);

        // Mark the scene as dirty so Unity knows it needs saving
        EditorUtility.SetDirty(levelLogic);
        EditorUtility.SetDirty(inventoryManager);
    }

    public void SaveAsset()
    {
        SaveSettings(FindAnyObjectByType<LevelLogic>(), FindAnyObjectByType<InventoryManager>());
        Save(true);
    }
}
