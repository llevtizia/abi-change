using MoreMountains.Feedbacks;
using UnityEngine;

public static class PauseUtility
{
    /// <summary>
    /// Pauses the game and disables player input, multiple calls to this method will stack, 
    /// and the game will only unpause when <see cref="Unpause"/> is called the same number of times as Pause.
    /// </summary>
    public static void Pause()
    {
        InputManager.Instance.ChangePlayerInput(false);
        MMTimeScaleEvent.Trigger(MMTimeScaleMethods.For, 0f, 0, false, 0, true);
    }

    /// <summary>
    /// Unpauses the game and restores the previous input state, this does not guarantee that the game is unpaused, 
    /// it only restores the previous input state and unfreezes time.
    /// To be sure the game is unpaused, you should call this method the same number of times as <see cref="Pause"/>.
    /// </summary>
    public static void Unpause()
    {
        InputManager.Instance.SetPreviousPlayerInput();
        MMTimeScaleEvent.Unfreeze();
    }

    public static void UnpauseAll()
    {
        InputManager.Instance.ResetPlayerInput();
        MMTimeScaleEvent.Unfreeze();
    }

    public static bool IsPaused() => !InputManager.Instance.IsInputEnabled && Mathf.Approximately(Time.timeScale, 0f);
    public static bool IsPlaying() => InputManager.Instance.IsInputEnabled && !Mathf.Approximately(Time.timeScale, 0f);
}
