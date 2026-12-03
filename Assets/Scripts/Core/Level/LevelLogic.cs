using System.Collections;
using System.Linq;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLogic : MMSingleton<LevelLogic>, MMEventListener<ActionEvent>, MMEventListener<InventoryEvent>, MMEventListener<HealthEvent>
{
    [field: SerializeField]
    public string LevelDescription { get; private set; }

    [field: SerializeReference]
    public Condition EndCondition { get; private set; }

    [field: SerializeReference]
    public Switch[] LevelSwitches { get; private set; }

    float _timer;

    void Start()
    {
        LevelManager.Instance.SetLevelSwitches(LevelSwitches);
        _timer = 0;
    }

    void Update()
    {
        _timer += Time.deltaTime;
    }

    void OnEnable()
    {
        this.MMEventStartListening<ActionEvent>();
        this.MMEventStartListening<InventoryEvent>();
        this.MMEventStartListening<HealthEvent>();
    }

    void OnDisable()
    {
        this.MMEventStopListening<ActionEvent>();
        this.MMEventStopListening<InventoryEvent>();
        this.MMEventStopListening<HealthEvent>();
    }

    public void WinLevel()
    {
        StartCoroutine(EndLevel());
    }

    public void LoseLevel()
    {
        StartCoroutine(FailLevel());
    }

    IEnumerator EndLevel()
    {
        yield return new WaitUntil(() => !PauseUtility.IsPaused());
        LevelEvent.Trigger(LevelEventType.Completed);
        ReportUtil.SaveReport(SceneManager.GetActiveScene().name, _timer, true,
            LevelSwitches.Select(s => LevelManager.Instance.GetSwitch(s.ID)));

        enabled = false;
    }

    IEnumerator FailLevel()
    {
        yield return new WaitUntil(() => !PauseUtility.IsPaused());
        LevelEvent.Trigger(LevelEventType.Failed);
        ReportUtil.SaveReport(SceneManager.GetActiveScene().name, _timer, false,
            LevelSwitches.Select(s => LevelManager.Instance.GetSwitch(s.ID)));

        enabled = false;
    }

    public void OnMMEvent(InventoryEvent eventType)
    {
        if (EndCondition.Evaluate())
            StartCoroutine(EndLevel());
    }

    public void OnMMEvent(ActionEvent eventType)
    {
        if (EndCondition.Evaluate())
        {
            WinLevel();
        }
    }

    public void OnMMEvent(HealthEvent eventType)
    {
        if (eventType.type == HealthEventType.Death && eventType.target.IsPlayer)
        {
            LoseLevel();
        }
    }

#if UNITY_EDITOR

    public void SetData(string levelDescription, Condition endCondition, Switch[] switches)
    {
        LevelDescription = levelDescription;
        EndCondition = endCondition;
        LevelSwitches = switches;
    }

#endif

}
