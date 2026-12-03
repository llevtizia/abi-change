using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [SerializeField] GameSettings gameSettings;

    [SerializeField] MenuLevel levelButtonPrefab;
    [SerializeField] Transform levelButtonParent;

    [SerializeField] CanvasGroup mainGroup;
    [SerializeField] CanvasGroup levelGroup;

    public void CloseLevelGroup()
    {
        mainGroup.alpha = 1;
        mainGroup.interactable = true;
        mainGroup.blocksRaycasts = true;

        levelGroup.alpha = 0;
        levelGroup.interactable = false;
        levelGroup.blocksRaycasts = false;
    }

    public void OpenLevelGroup()
    {
        mainGroup.alpha = 0;
        mainGroup.interactable = false;
        mainGroup.blocksRaycasts = false;

        levelGroup.alpha = 1;
        levelGroup.interactable = true;
        levelGroup.blocksRaycasts = true;

        foreach (Transform child in levelButtonParent)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < gameSettings.LevelNames.Length; i++)
        {

            MenuLevel button = Instantiate(levelButtonPrefab, levelButtonParent);
            button.SetData(i + 1, gameSettings.LevelNames[i]);
        }
    }

    public void OpenReportDirectory()
    {
        ReportUtil.OpenDirectory();
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
