using System.Globalization;
using TMPro;
using UnityEngine;

/// Mostra nel HUD i passi rimasti (StepTracker).
public class StepCounterUI : MonoBehaviour
{
    [SerializeField] StepTracker _tracker;
    [SerializeField] TMP_Text _stepsText;

    static readonly CultureInfo Italian = CultureInfo.GetCultureInfo("it-IT");
    int _shownSteps = -1;

    void Update()
    {
        var tracker = _tracker != null ? _tracker : StepTracker.Instance;
        int steps = tracker != null ? tracker.RemainingSteps : 0;
        if (steps == _shownSteps) return;

        _shownSteps = steps;
        _stepsText.text = steps.ToString("#,0", Italian);   // 1.234
    }
}
