using System.Collections;
using DG.Tweening;
using MoreMountains.Tools;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class LevelWinScreen : MonoBehaviour, MMEventListener<LevelEvent>
{
	[SerializeField] EndLevelEntry endLevelPrefab;
	[SerializeField] Transform endLevelParent;
	[SerializeField] CanvasGroup blackScreen;
	[Tooltip("Mostra sotto \"Level Complete\" l'elenco degli switch del livello e il loro stato.")]
	[SerializeField] bool showSwitches = true;

	CanvasGroup _canvasGroup;
	Coroutine _displayCoroutine;

	void Awake()
	{
		_canvasGroup = GetComponent<CanvasGroup>();
		_canvasGroup.Hide();
		blackScreen.Hide();
	}

	void OnEnable()
	{
		this.MMEventStartListening();
	}

	void OnDisable()
	{
		this.MMEventStopListening();
	}

	public void ContinueLevel()
	{
		if (LevelManager.Instance.IsCurrentLevelLast())
		{
			blackScreen.DOFade(1, 1f).SetUpdate(true).OnComplete(() =>
			{
				PauseUtility.Unpause();
				LevelManager.Instance.GoToMenu();
			});
			return;
		}

		PauseUtility.Unpause();
		LevelManager.Instance.NextLevel();
	}

	IEnumerator DisplayCo()
	{
		yield return new WaitUntil(() => !PauseUtility.IsPaused());
		_canvasGroup.Show();
	}


	public void OnMMEvent(LevelEvent eventType)
	{
		if (eventType.type != LevelEventType.Completed || _displayCoroutine != null) return;

		if (showSwitches)
		{
			foreach (var levelSwitch in LevelLogic.Instance.LevelSwitches)
			{
				var endLevelEntry = Instantiate(endLevelPrefab, endLevelParent);
				endLevelEntry.SetData(LevelManager.Instance.GetSwitch(levelSwitch.ID));
			}
		}

		_displayCoroutine = StartCoroutine(DisplayCo());
		PauseUtility.Pause();
	}
}
