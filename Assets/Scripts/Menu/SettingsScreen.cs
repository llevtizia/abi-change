using MoreMountains.Tools;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class SettingsScreen : MMSingleton<SettingsScreen>
{

    CanvasGroup _canvasGroup;

    protected override void Awake()
    {
        base.Awake();

        if (_instance != this) return;

        _canvasGroup = GetComponent<CanvasGroup>();
    }

    void Start()
    {
        _canvasGroup.Hide();
        InputManager.OnPause.AddListener(Open);
    }

    void OnDestroy()
    {
        InputManager.OnPause.RemoveListener(Open);
    }

    public void Open()
    {
        PauseUtility.Pause();
        _canvasGroup.Show();
    }

    public void Close()
    {
        PauseUtility.Unpause();
        _canvasGroup.Hide();
    }

    public void GoToMainMenu()
    {
        PauseUtility.Unpause();
        LevelManager.Instance.GoToMenu();
    }
}
