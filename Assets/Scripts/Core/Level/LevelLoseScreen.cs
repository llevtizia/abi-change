using System.Collections;
using MoreMountains.Tools;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class LevelLoseScreen : MonoBehaviour, MMEventListener<LevelEvent>
{
	[SerializeField] EndLevelEntry endLevelPrefab;
	[SerializeField] Transform endLevelParent;

	CanvasGroup _canvasGroup;
	Coroutine _displayCoroutine;

	void Awake()
	{
		_canvasGroup = GetComponent<CanvasGroup>();
		_canvasGroup.Hide();
	}

	void OnEnable()
	{
		this.MMEventStartListening();
	}

	void OnDisable()
	{
		this.MMEventStopListening();
	}

	public void RestartLevel()
	{
		PauseUtility.Unpause();
		LevelManager.Instance.RestartLevel();
	}

	IEnumerator DisplayCo()
	{
		yield return new WaitUntil(() => !PauseUtility.IsPaused());
		_canvasGroup.Show();
	}


	public void OnMMEvent(LevelEvent e)
	{
		if (e.type != LevelEventType.Failed || _displayCoroutine != null) return;

		Debug.Log(LevelLogic.Instance.LevelSwitches.Length);
		foreach (var levelSwitch in LevelLogic.Instance.LevelSwitches)
		{
			var endLevelEntry = Instantiate(endLevelPrefab, endLevelParent);
			Debug.Log($"Creating end level entry");
			endLevelEntry.SetData(LevelManager.Instance.GetSwitch(levelSwitch.ID));
		}
		_displayCoroutine = StartCoroutine(DisplayCo());
		PauseUtility.Pause();
	}
}
