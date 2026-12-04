using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CanvasGroup))]
public class LevelStartScreen : MonoBehaviour
{
    [SerializeField] TMP_Text titleLabel;
    [SerializeField] TMP_Text descriptionLabel;
    [Tooltip("Titolo mostrato all'inizio del livello. Vuoto = nome della scena.")]
    [SerializeField] string title;

    CanvasGroup _canvasGroup;

    void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvasGroup.Hide();
    }

    void Start()
    {
        titleLabel.text = string.IsNullOrWhiteSpace(title) ? SceneManager.GetActiveScene().name : title;
        descriptionLabel.text = LevelLogic.Instance.LevelDescription;
        StartCoroutine(DisplayCo());
    }

    IEnumerator DisplayCo()
    {
        yield return null;
        _canvasGroup.Show();
        PauseUtility.Pause();
    }

    public void StartLevel()
    {
        PauseUtility.Unpause();
        _canvasGroup.Hide();
    }
}
