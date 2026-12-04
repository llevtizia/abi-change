using System;
using System.Collections.Generic;
using System.Linq;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MMPersistentSingleton<LevelManager>, MMEventListener<SwitchEvent>
{
    [field: SerializeField]
    public GameSettings GameSettings { get; private set; }

    // static List<Switch> switches = new List<Switch>();

    Dictionary<string, Switch> _switchReferences = new Dictionary<string, Switch>();
    int _currentLevel;

    public bool IsCurrentLevelLast()
    {
        return _currentLevel == GameSettings.LevelNames.Length - 1;
    }

    void OnEnable()
    {
        this.MMEventStartListening();
        // foreach (Switch s in switches)
        // {
        //     _switchReferences.Add(s.ID, s);
        // }
    }

    void OnDisable()
    {
        this.MMEventStopListening();
    }

    void Start()
    {
        string currentLevelName = SceneManager.GetActiveScene().name;

        _currentLevel = -1;

        if (GameSettings.LevelNames.Contains(currentLevelName))
        {
            _currentLevel = Array.IndexOf(GameSettings.LevelNames, currentLevelName);
        }
    }

    public void SetLevelSwitches(Switch[] switches)
    {
        foreach (Switch s in switches)
        {
            if (!_switchReferences.ContainsKey(s.ID))
            {
                AddNewSwitch(s);
            }
            else
            {
                // LevelManager.switches.Remove(_switchReferences[s.ID]);
                // LevelManager.switches.Add(s);
                _switchReferences[s.ID] = s;
            }
        }
    }

    void AddNewSwitch(Switch s)
    {
        // switches.Add(s);
        _switchReferences.Add(s.ID, s);
    }

    public void NextLevel()
    {
        _currentLevel++;
        SceneManager.LoadScene(GameSettings.LevelNames[_currentLevel]);
    }

    public void GoToMenu()
    {
        Destroy(gameObject);
        // switches.Clear();
        _switchReferences.Clear();
        InventoryManager.ClearCarriedItems();
        SceneManager.LoadScene("Menu");
        PauseUtility.UnpauseAll();
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(GameSettings.LevelNames[_currentLevel]);
        PauseUtility.UnpauseAll();
    }

    public void OnMMEvent(SwitchEvent e)
    {
        if (!_switchReferences.ContainsKey(e.switchID))
            AddNewSwitch(new Switch(e.switchID, e.type == SwitchEventType.BooleanSet ? SwitchType.Boolean : SwitchType.Counter));

        _switchReferences[e.switchID].HandleEvent(e);
    }

    public Switch GetSwitch(string switchID)
    {
        if (!_switchReferences.ContainsKey(switchID))
        {
            AddNewSwitch(new Switch(switchID, SwitchType.Boolean));
            Debug.LogWarning("Switch " + switchID + " not found. Defaulting to false.");
        }

        return _switchReferences[switchID];
    }

    internal static void LoadLevel(string levelName)
    {
        SceneManager.LoadScene(levelName);
        PauseUtility.UnpauseAll();
    }
}
