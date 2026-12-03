using System;
using Unity.AI.Navigation;
using Unity.VectorGraphics;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class LevelWindow : EditorWindow
{

    [MenuItem("HeroBlocks/Window")]
    public static void ShowWindow()
    {
        GetWindow<LevelWindow>("Hero Block Wizard", false).Show();
    }

    void BakeNavMesh()
    {
        NavMeshSurface navMeshSurface = FindAnyObjectByType<NavMeshSurface>();
        if (navMeshSurface == null)
        {
            GameObject navMeshSurfaceGO = new GameObject("NavMeshSurface");
            navMeshSurface = navMeshSurfaceGO.AddComponent<NavMeshSurface>();
            navMeshSurface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            navMeshSurface.layerMask = LayerMask.GetMask("Default");
        }
        navMeshSurface.BuildNavMesh();
    }
    private void OnEnable()
    {
        EditorSceneManager.activeSceneChangedInEditMode += OnSceneChanged;
    }

    private void OnDisable()
    {
        EditorSceneManager.activeSceneChangedInEditMode -= OnSceneChanged;
    }

    private void OnSceneChanged(UnityEngine.SceneManagement.Scene arg0, UnityEngine.SceneManagement.Scene arg1)
    {
        PaintGUI();
    }

    void CreateGUI()
    {
        PaintGUI();
    }

    void PaintGUI()
    {
        var settings = LevelWindowSettings.instance;
        var levelLogic = FindAnyObjectByType<LevelLogic>();
        var inventoryManager = FindAnyObjectByType<InventoryManager>();
        if (levelLogic != null)
            settings.UpdateSettings(levelLogic, inventoryManager);

        // Each editor window contains a root VisualElement object
        VisualElement root = rootVisualElement;
        root.Clear();

        TabView tabView = new TabView();
        var levelTab = new Tab("Level");
        var gameTab = new Tab("Game Settings");

        var serializedObject = new SerializedObject(settings);
        levelTab.Add(new LevelSectionVE(serializedObject, BakeNavMesh));
        gameTab.Add(new GameSettingsVE(serializedObject));

        tabView.Add(levelTab);
        tabView.Add(gameTab);
        root.Add(tabView);

        root.TrackSerializedObjectValue(
            serializedObject,
            _ => settings.SaveAsset()
        );
    }
}
