using System.Collections.Generic;
using System.Linq;
using Unity.VectorGraphics;
using UnityEngine;

[CreateAssetMenu(fileName = "GameSettings", menuName = "Hero Blocks/Settings", order = 0)]
public class GameSettings : ScriptableObject
{
    [field: SerializeField]
    public string[] LevelNames { get; private set; }
    [field: SerializeField]
    public Switch[] Switches { get; private set; }
    [field: SerializeField]
    public Material HitMaterial { get; private set; }


#if UNITY_EDITOR

    public void SetData(string[] levelNames, Switch[] switches)
    {
        LevelNames = levelNames;
        Switches = switches;
    }

    public void AddScene(string sceneName)
    {
        LevelNames = LevelNames.Append(sceneName).ToArray();
    }

#endif
}
