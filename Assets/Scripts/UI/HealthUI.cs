using MoreMountains.Tools;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class HealthUI : MonoBehaviour, MMEventListener<HealthEvent>
{
    [SerializeField] TMP_Text _healthText;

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
        _healthText.text = health.CurrentHealth.ToString();
    }

    public void OnMMEvent(HealthEvent eventType)
    {
        if (eventType.target != _playerHealth) return;

        UpdateHealthText(_playerHealth);
    }
}
