using System;
using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Plays a short world trailer: one CinemachineCamera moved through a list of shots,
/// each from a start pose to an end pose, with a dip to black between shots,
/// optional titles, letterbox bars and music.
///
/// Lives in the trailer scene (built by ABI > Build Trailer Scene). IntroSequence loads that
/// scene additively and calls Begin / Play / Stop. To edit a shot, select its From or To object,
/// frame the view you want in the Scene view and use GameObject > Align With View.
/// </summary>
[AddComponentMenu("ABI/Trailer Director")]
public class TrailerDirector : MonoBehaviour
{
    [Serializable]
    public class Shot
    {
        public Transform from;
        public Transform to;
        public float duration = 4f;
        [Tooltip("Optional title shown during this shot.")]
        public string title;
    }

    [Tooltip("CinemachineCamera GameObject used for every shot. Keep it inactive.")]
    public GameObject trailerCamera;
    public Shot[] shots;

    [Header("UI")]
    public CanvasGroup canvasGroup;
    public CanvasGroup dip;
    public CanvasGroup titleGroup;
    public TMP_Text titleText;

    [Header("Music (optional)")]
    public AudioSource music;
    public float musicFadeTime = 1.2f;

    /// <summary>Called with the shot index when each shot starts (used to time narration captions).</summary>
    public Action<int> onShotStart;

    [Header("Timing")]
    public float dipTime = 0.2f;
    public float titleFadeTime = 0.5f;

    public float TotalDuration
    {
        get
        {
            float total = 0f;
            if (shots != null) foreach (var s in shots) total += s.duration;
            return total;
        }
    }

    void Awake()
    {
        if (trailerCamera != null) trailerCamera.SetActive(false);
        SetAlpha(canvasGroup, 0f);
        SetAlpha(titleGroup, 0f);
        SetAlpha(dip, 0f);
    }

    /// <summary>Puts the camera on the first frame of the first shot and makes it live.</summary>
    public void Begin()
    {
        if (shots != null && shots.Length > 0) Pose(shots[0], 0f);
        if (trailerCamera != null) trailerCamera.SetActive(true);
        SetAlpha(canvasGroup, 1f);
        SetAlpha(dip, 0f);
        SetAlpha(titleGroup, 0f);
        if (music != null && music.clip != null)
        {
            music.volume = 1f;
            music.Play();
        }
    }

    /// <summary>Runs every shot. Call Begin first.</summary>
    public IEnumerator Play()
    {
        if (shots == null) yield break;
        for (int i = 0; i < shots.Length; i++)
        {
            var shot = shots[i];
            if (shot.from == null || shot.to == null) continue;

            if (i > 0) yield return Fade(dip, 0f, 1f, dipTime);
            Pose(shot, 0f);
            if (i > 0) StartCoroutine(Fade(dip, 1f, 0f, dipTime));
            onShotStart?.Invoke(i);

            bool hasTitle = !string.IsNullOrEmpty(shot.title) && titleText != null;
            if (hasTitle)
            {
                titleText.text = shot.title;
                StartCoroutine(TitleInOut(shot.duration));
            }

            for (float t = 0f; t < shot.duration; t += Time.deltaTime)
            {
                Pose(shot, t / shot.duration);
                yield return null;
            }
            Pose(shot, 1f);
        }
        if (music != null && music.isPlaying) StartCoroutine(FadeMusic());
    }

    /// <summary>Hides everything and releases the camera.</summary>
    public void Stop()
    {
        StopAllCoroutines();
        if (trailerCamera != null) trailerCamera.SetActive(false);
        SetAlpha(canvasGroup, 0f);
        if (music != null) music.Stop();
    }

    void Pose(Shot shot, float k)
    {
        if (trailerCamera == null || shot.from == null || shot.to == null) return;
        float e = Mathf.SmoothStep(0f, 1f, k);
        trailerCamera.transform.SetPositionAndRotation(
            Vector3.Lerp(shot.from.position, shot.to.position, e),
            Quaternion.Slerp(shot.from.rotation, shot.to.rotation, e));
    }

    IEnumerator TitleInOut(float shotDuration)
    {
        float hold = Mathf.Max(0f, shotDuration - titleFadeTime * 2f - 0.6f);
        yield return new WaitForSeconds(0.3f);
        yield return Fade(titleGroup, 0f, 1f, titleFadeTime);
        yield return new WaitForSeconds(hold);
        yield return Fade(titleGroup, 1f, 0f, titleFadeTime);
    }

    IEnumerator FadeMusic()
    {
        float v0 = music.volume;
        for (float t = 0f; t < musicFadeTime; t += Time.deltaTime)
        {
            music.volume = Mathf.Lerp(v0, 0f, t / musicFadeTime);
            yield return null;
        }
        music.Stop();
        music.volume = v0;
    }

    static IEnumerator Fade(CanvasGroup group, float from, float to, float duration)
    {
        if (group == null) yield break;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            group.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        group.alpha = to;
    }

    static void SetAlpha(CanvasGroup group, float alpha)
    {
        if (group != null) group.alpha = alpha;
    }

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        if (shots == null) return;
        foreach (var s in shots)
        {
            if (s.from == null || s.to == null) continue;
            Gizmos.color = new Color(1f, 0.8f, 0.3f);
            Gizmos.DrawLine(s.from.position, s.to.position);
            Gizmos.DrawWireSphere(s.from.position, 0.4f);
            Gizmos.DrawRay(s.from.position, s.from.forward * 3f);
            Gizmos.DrawWireCube(s.to.position, Vector3.one * 0.6f);
            Gizmos.DrawRay(s.to.position, s.to.forward * 3f);
        }
    }
#endif
}
