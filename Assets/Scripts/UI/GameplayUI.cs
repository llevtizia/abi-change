using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class GameplayUI : MMSingleton<GameplayUI>
{
    [Header("SprintUI")]
    [SerializeField] CanvasGroup _sprintUI;
    [SerializeField] Slider _sprintSlider;


    protected override void Awake()
    {
        base.Awake();

        if (_instance != this) return;

        _sprintUI.Hide();
    }

    SprintAbility _sprintAbility;
    public void SetSprintUI(SprintAbility sprintAbility)
    {
        _sprintAbility = sprintAbility;

        if (_sprintAbility != null)
        {
            _sprintUI.Show();
            _sprintSlider.value = _sprintAbility.NormalizedBar;
        }
        else
            _sprintUI.Hide();
    }

    void Update()
    {
        if (_sprintAbility != null)
        {
            _sprintSlider.value = _sprintAbility.NormalizedBar;
        }
    }
}
