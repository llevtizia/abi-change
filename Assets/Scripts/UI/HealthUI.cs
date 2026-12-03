using MoreMountains.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class HealthUI : MonoBehaviour, MMEventListener<HealthEvent>
{
    [SerializeField] TMP_Text _healthText;
    [SerializeField] Slider _healthBar;

    Health _playerHealth;
    CanvasGroup _canvasGroup;

    void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    void OnEnable()
    {
        this.MMEventStartListening();
    }
    void OnDisable()
    {
        this.MMEventStopListening();
    }

    void Start()
    {
        var player = PlayerController.Instance;
        _playerHealth = player.GetComponent<Health>();
        if (_playerHealth != null)
        {
            UpdateHealthText(_playerHealth);
            _canvasGroup.Show();
        }
        else
        {
            _canvasGroup.Hide();
            enabled = false;
        }
    }

    public void UpdateHealthText(Health health)
    {
        if (_healthText != null && StepTracker.Instance == null)
            _healthText.text = health.CurrentHealth.ToString();

        if (_healthBar != null && StepTracker.Instance == null)
            _healthBar.value = health.MaxHealth > 0 ? (float)health.CurrentHealth / health.MaxHealth : 0f;
    }

    void Update()
    {
        // con i passi la vita sono i passi: la barra scende in modo continuo mentre si cammina
        var steps = StepTracker.Instance;
        if (steps == null) return;
        if (_healthBar != null) _healthBar.value = steps.NormalizedSteps;
        if (_healthText != null) _healthText.SetText("{0}", steps.Hearts);
    }

    public void OnMMEvent(HealthEvent eventType)
    {
        if (eventType.target != _playerHealth) return;

        UpdateHealthText(_playerHealth);
    }
}
