using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CanvasGroup))]
public class LevelStartScreen : MonoBehaviour
{
    [SerializeField] TMP_Text titleLabel;
    [SerializeField] TMP_Text descriptionLabel;

    CanvasGroup _canvasGroup;

    void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvasGroup.Hide();
    }

    void Start()
    {
        titleLabel.text = SceneManager.GetActiveScene().name;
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
