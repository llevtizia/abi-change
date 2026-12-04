using System.Collections;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Opening sequence for the ABI.change pitch demo.
///
/// 1. The tower, alone in a misty landscape.
/// 2. Abi wakes up in its room and climbs the stairs to the balcony on top of the tower.
/// 3. Abi takes the spyglass and looks at the landscape.
/// 4. The camera follows its gaze: forests, mountains and a mysterious path.
/// 5. Abi decides to leave, walks down the tower and reaches the first path.
/// 6. Closing line and logo.
///
/// Poses and paths are empty Transforms in the scene and every timing is a field,
/// so the whole sequence can be tuned from the Inspector. Camera shots are
/// CinemachineCameras: activating one makes the CinemachineBrain blend to it.
/// </summary>
[AddComponentMenu("ABI/Intro Sequence")]
public class IntroSequence : MonoBehaviour
{
    /// <summary>Moments of the sequence a narration caption can be tied to.</summary>
    public enum Beat { Establish, Sleeping, Parapet, GazeTrees, GazeMountains, Decision }

    [System.Serializable]
    public class Caption
    {
        public Beat beat;
        [Tooltip("Seconds after the beat starts, or after the previous caption of the same beat.")]
        public float delay;
        public float duration = 3.6f;
        [TextArea(1, 3)]
        public string text;

        public Caption() { }

        public Caption(Beat beat, float delay, string text)
        {
            this.beat = beat;
            this.delay = delay;
            this.text = text;
        }
    }

    [Header("Mascot")]
    [Tooltip("Root of the mascot. Its pivot must be at the feet, facing +Z.")]
    public Transform mascot;
    public Transform poseLying;
    public Transform poseStanding;
    [Tooltip("Where Abi stands before climbing the room stairs.")]
    public Transform stairsFoot;
    [Tooltip("Children = top of each step of the stairs inside the room, bottom to top.")]
    public Transform roomStairs;
    [Tooltip("Where Abi appears on the balcony, out of the hatch.")]
    public Transform poseHatch;
    [Tooltip("At the parapet, looking at the landscape.")]
    public Transform poseParapet;
    [Tooltip("Children = the way down: the gap in the parapet, then every step of the outside stairs.")]
    public Transform descentPath;
    [Tooltip("Children = the first stretch of the path, walked at the end.")]
    public Transform pathWalk;

    [Header("Spyglass (children of the mascot)")]
    public Transform spyglass;
    public Transform spyglassPocket;
    public Transform spyglassEye;

    [Header("Camera shots (CinemachineCamera GameObjects)")]
    public CinemachineBrain brain;
    public GameObject camEstablish;
    public GameObject camBed;
    public GameObject camHatch;
    public GameObject camOverShoulder;
    public GameObject camBalconyFront;
    public GameObject camDescentWide;
    public GameObject camDescentLow;
    public GameObject camPath;
    [Tooltip("Moving shots that follow Abi's gaze over the landscape.")]
    public TrailerDirector gazeDirector;

    [Header("UI")]
    public CanvasGroup fade;
    public CanvasGroup spyglassOverlay;
    [Tooltip("Round lens image inside the spyglass overlay. Its see-through mask is generated at runtime.")]
    public Image spyglassLens;
    public CanvasGroup dialogueGroup;
    public GameObject speakerPanel;
    public TMP_Text speakerText;
    public TMP_Text bodyText;
    public TMP_Text hintText;
    public CanvasGroup titleGroup;
    public CanvasGroup quoteLine1;
    public CanvasGroup quoteLine2;
    public CanvasGroup logoGroup;

    [Header("Narration captions (one at a time, never during the dialogue)")]
    public Caption[] captions =
    {
        new Caption(Beat.Establish, 1f, "Long ago, a group of explorers built this tower to watch over the world."),
        new Caption(Beat.Establish, 0f, "One day they set off... and never came back."),
        new Caption(Beat.Sleeping, 0.5f, "Abi has lived here alone ever since, counting the days."),
        new Caption(Beat.Parapet, 0.2f, "Every morning, Abi climbs to the top and looks out at the world."),
        new Caption(Beat.GazeTrees, 0.3f, "Nature has taken back everything the explorers left behind."),
        new Caption(Beat.GazeMountains, 0.3f, "Somewhere out there, their path is still waiting."),
        new Caption(Beat.Decision, 0.3f, "But today, something is different. Today, Abi is not alone."),
    };
    public CanvasGroup captionGroup;
    public TMP_Text captionText;
    public TMP_Text captionShadow;
    public float captionFadeTime = 0.5f;

    [Header("Dialogue (Abi turns to the player on the balcony; empty = skipped)")]
    public string speakerName = "Abi";
    [TextArea(2, 5)]
    public string[] lines =
    {
        "I've been waiting for someone to explore this world with me.",
        "Are you ready for an adventure?"
    };
    [Tooltip("Hint shown under the last line: the player's answer.")]
    public string lastLineHint = "Let's go!  >";
    [Tooltip("Seconds per character for the typewriter effect.")]
    public float charDelay = 0.04f;

    [Header("Timings (seconds)")]
    public float fadeInTime = 2.5f;
    [Tooltip("Minimum time on the tower before the cut; the sequence also waits for its captions.")]
    public float establishHoldTime = 3.5f;
    public float sleepTime = 1.5f;
    public float wakeUpTime = 0.8f;
    public float lookAroundTime = 1.4f;
    public int walkSteps = 6;
    public float stepTime = 0.3f;
    public float stepHeight = 0.1f;
    [Tooltip("Time per stair step when climbing or going down.")]
    public float stairStepTime = 0.16f;
    [Tooltip("How many room steps Abi climbs on screen before the cut to the balcony.")]
    public int roomStepsShown = 5;
    [Tooltip("How many outside steps are shown in the wide shot before jumping to the bottom.")]
    public int descentStepsWide = 22;
    [Tooltip("How many steps before the bottom the low shot starts.")]
    public int descentStepsLow = 14;
    [Tooltip("Must match the Default Blend time on the CinemachineBrain.")]
    public float cameraBlendTime = 2.5f;
    public float takeSpyglassTime = 0.8f;
    [Tooltip("How long the round spyglass view stays before zooming to full screen.")]
    public float spyglassCircleTime = 1.3f;
    public float spyglassZoomTime = 0.9f;
    public float spyglassZoomScale = 3.6f;
    public float pathWalkTime = 5f;

    [Header("Gentle camera push (metres forward)")]
    public float establishPush = 12f;
    public float bedPush = 0.4f;
    public float pathPush = 2f;

    [Header("Closing")]
    public float quoteFadeTime = 1.2f;
    public float quoteHoldTime = 2.5f;

    [Header("World trailer (optional, after the gaze)")]
    [Tooltip("Scene built by ABI > Build Trailer Scene. Leave empty to skip it.")]
    public string trailerScene = "";

    Vector3 _baseScale;
    bool _talking;
    bool _sleeping;
    int _captionsPending;
    bool _captionShowing;
    TrailerDirector _trailer;

    void Start()
    {
        _baseScale = mascot.localScale;

        SetShot(camEstablish);
        mascot.SetPositionAndRotation(poseLying.position, poseLying.rotation);
        PutSpyglassAway();

        SetupSpyglassLens();
        SetAlpha(fade, 1f);
        SetAlpha(spyglassOverlay, 0f);
        SetAlpha(dialogueGroup, 0f);
        SetAlpha(titleGroup, 0f);
        SetAlpha(quoteLine1, 0f);
        SetAlpha(quoteLine2, 0f);
        SetAlpha(logoGroup, 0f);
        SetAlpha(captionGroup, 0f);
        if (gazeDirector != null)
            gazeDirector.onShotStart = i => Cue(i == 1 ? Beat.GazeTrees : i == 2 ? Beat.GazeMountains : (Beat)(-1));
        if (hintText != null) hintText.enabled = false;

        StartCoroutine(LoadTrailer());
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        // 1. The tower, alone in the mist.
        StartCoroutine(Push(camEstablish, establishPush, fadeInTime + establishHoldTime + 10f));
        Cue(Beat.Establish);
        yield return Fade(fade, 1f, 0f, fadeInTime);
        yield return new WaitForSeconds(establishHoldTime);
        yield return WaitForCaptions();
        yield return Fade(fade, 0f, 1f, 0.6f);

        // 2. Inside: Abi wakes up, seen from behind.
        yield return CutTo(camBed);
        StartCoroutine(Push(camBed, bedPush, 0.8f + sleepTime + wakeUpTime + lookAroundTime + 3f));
        _sleeping = true;
        StartCoroutine(Breathe());
        Cue(Beat.Sleeping);
        yield return Fade(fade, 1f, 0f, 0.8f);
        yield return new WaitForSeconds(sleepTime);
        yield return WaitForCaptions();
        _sleeping = false;
        yield return null;

        yield return Squash(0.15f);
        yield return MoveTo(poseStanding.position, poseStanding.rotation, wakeUpTime, 0.5f);
        yield return LookAround();

        // ...hops off the bed and walks to the stairs that lead up to the balcony.
        Vector3 floor = new Vector3(poseStanding.position.x, stairsFoot.position.y, poseStanding.position.z + 1.3f);
        yield return MoveTo(floor, FacingTo(floor, stairsFoot.position), 0.45f, 0.4f);
        yield return Squash(0.1f);
        yield return WalkTo(stairsFoot.position, walkSteps);
        yield return FollowPath(roomStairs, 0, roomStepsShown);
        yield return Fade(fade, 0f, 1f, 0.4f);

        // 3. On the balcony: out of the hatch, to the parapet, spyglass.
        mascot.SetPositionAndRotation(poseHatch.position - Vector3.up * 0.7f, poseHatch.rotation); // still inside the hatch
        yield return CutTo(camHatch);
        yield return Fade(fade, 1f, 0f, 0.5f);
        yield return MoveTo(poseHatch.position, poseHatch.rotation, 0.35f, 0.3f); // pops out
        yield return WalkTo(poseParapet.position, walkSteps);
        yield return Rotate(mascot.rotation, poseParapet.rotation, 0.3f);
        Cue(Beat.Parapet);

        SetShot(camOverShoulder);
        yield return new WaitForSeconds(cameraBlendTime * 0.7f);
        yield return TakeSpyglass();
        yield return new WaitForSeconds(0.4f);

        // 4. Through the spyglass, the camera follows Abi's gaze over the landscape.
        yield return WaitForCaptions();
        yield return Fade(fade, 0f, 1f, 0.25f);
        if (gazeDirector != null)
        {
            yield return WithCut(() => { SetShot(null); gazeDirector.Begin(); });
            SetAlpha(spyglassOverlay, 1f);
            yield return Fade(fade, 1f, 0f, 0.3f);
            StartCoroutine(ZoomSpyglassAfter(spyglassCircleTime));
            yield return gazeDirector.Play();
            yield return WaitForCaptions();
            if (_trailer != null)
            {
                yield return Fade(fade, 0f, 1f, 0.4f);
                gazeDirector.Stop();
                yield return WithCut(() => _trailer.Begin());
                yield return Fade(fade, 1f, 0f, 0.4f);
                yield return _trailer.Play();
            }
            yield return Fade(fade, 0f, 1f, 0.6f);
            gazeDirector.Stop();
            if (_trailer != null) _trailer.Stop();
        }
        ResetSpyglassOverlay();
        PutSpyglassAway();

        // 5. Abi decides to leave.
        yield return CutTo(camBalconyFront);
        Cue(Beat.Decision);
        yield return Fade(fade, 1f, 0f, 0.5f);
        yield return WaitForCaptions();
        yield return new WaitForSeconds(0.4f);
        yield return Squash(0.15f);
        yield return MoveTo(mascot.position, mascot.rotation, 0.35f, 0.25f); // determined little hop
        yield return Squash(0.12f);
        if (lines != null && lines.Length > 0) yield return Dialogue();
        yield return new WaitForSeconds(0.3f);

        // ...walks to the gap in the parapet and down the outside stairs.
        var top = descentPath.GetChild(0).position;
        yield return Rotate(mascot.rotation, FacingTo(mascot.position, top), 0.35f);
        yield return WalkTo(top, 4);

        yield return CutTo(camDescentWide);
        int steps = descentPath.childCount;
        int wideEnd = Mathf.Clamp(descentStepsWide, 1, steps);
        yield return FollowPath(descentPath, 1, wideEnd);
        yield return Fade(fade, 0f, 1f, 0.35f);

        int lowStart = Mathf.Clamp(steps - descentStepsLow, wideEnd, steps - 1);
        var low = descentPath.GetChild(lowStart);
        var next = descentPath.GetChild(Mathf.Min(lowStart + 1, steps - 1));
        mascot.SetPositionAndRotation(low.position, FacingTo(low.position, next.position));
        yield return CutTo(camDescentLow);
        yield return Fade(fade, 1f, 0f, 0.35f);
        yield return FollowPath(descentPath, lowStart + 1, steps);
        yield return Squash(0.1f);
        yield return WalkTo(pathWalk.GetChild(0).position, walkSteps);

        // ...looks back at its new friend, "come on!", and sets off along the path into the mist.
        yield return CutTo(camPath);
        Quaternion ahead = mascot.rotation;
        yield return Rotate(ahead, FacingTo(mascot.position, camPath.transform.position), 0.35f);
        yield return Squash(0.12f);
        yield return MoveTo(mascot.position, mascot.rotation, 0.3f, 0.25f);
        yield return new WaitForSeconds(0.25f);
        yield return Rotate(mascot.rotation, ahead, 0.35f);
        StartCoroutine(Push(camPath, pathPush, pathWalkTime + 1.5f));
        StartCoroutine(FollowPathTimed(pathWalk, pathWalkTime));
        yield return new WaitForSeconds(pathWalkTime - 1.5f);
        yield return Fade(fade, 0f, 1f, 1.5f);

        // 6. Closing line and logo.
        SetAlpha(titleGroup, 1f);
        yield return Fade(quoteLine1, 0f, 1f, quoteFadeTime);
        yield return new WaitForSeconds(quoteHoldTime * 0.6f);
        yield return Fade(quoteLine2, 0f, 1f, quoteFadeTime);
        yield return new WaitForSeconds(quoteHoldTime);
        StartCoroutine(Fade(quoteLine1, 1f, 0f, quoteFadeTime));
        yield return Fade(quoteLine2, 1f, 0f, quoteFadeTime);
        yield return Fade(logoGroup, 0f, 1f, quoteFadeTime * 1.3f);
    }

    /// <summary>Loads the optional world trailer scene in the background.</summary>
    IEnumerator LoadTrailer()
    {
        if (string.IsNullOrEmpty(trailerScene)) yield break;
        if (!Application.CanStreamedLevelBeLoaded(trailerScene))
        {
            Debug.LogWarning("[ABI] Trailer scene '" + trailerScene + "' is not in the build settings. Run ABI > Build Trailer Scene.");
            yield break;
        }
        var op = SceneManager.LoadSceneAsync(trailerScene, LoadSceneMode.Additive);
        while (op != null && !op.isDone) yield return null;
        var loaded = SceneManager.GetSceneByName(trailerScene);
        foreach (var root in loaded.GetRootGameObjects())
        {
            var d = root.GetComponentInChildren<TrailerDirector>(true);
            if (d != null) { _trailer = d; break; }
        }
    }

    // ---------- Narration captions ----------

    /// <summary>Shows every caption tied to this beat, one after the other.</summary>
    void Cue(Beat beat)
    {
        if (captions == null || captionText == null) return;
        var list = new System.Collections.Generic.List<Caption>();
        foreach (var c in captions)
            if (c != null && c.beat == beat && !string.IsNullOrEmpty(c.text)) list.Add(c);
        if (list.Count == 0) return;
        _captionsPending++;
        StartCoroutine(ShowCaptions(list));
    }

    IEnumerator ShowCaptions(System.Collections.Generic.List<Caption> list)
    {
        foreach (var c in list)
        {
            if (c.delay > 0f) yield return new WaitForSeconds(c.delay);
            while (_captionShowing) yield return null; // never two captions at once
            _captionShowing = true;

            captionText.text = c.text;
            if (captionShadow != null) captionShadow.text = c.text;
            yield return Fade(captionGroup, 0f, 1f, captionFadeTime);
            yield return new WaitForSeconds(c.duration);
            yield return Fade(captionGroup, 1f, 0f, captionFadeTime);

            _captionShowing = false;
        }
        _captionsPending--;
    }

    /// <summary>Waits until every cued caption has been shown.</summary>
    IEnumerator WaitForCaptions()
    {
        while (_captionsPending > 0) yield return null;
    }

    // ---------- Dialogue ----------

    IEnumerator Dialogue()
    {
        bool hasName = !string.IsNullOrEmpty(speakerName);
        if (speakerPanel != null) speakerPanel.SetActive(hasName);
        if (speakerText != null) speakerText.text = speakerName;
        bodyText.text = "";
        yield return Fade(dialogueGroup, 0f, 1f, 0.3f);

        StartCoroutine(TalkBob());

        string defaultHint = hintText != null ? hintText.text : "";
        for (int n = 0; n < lines.Length; n++)
        {
            string line = lines[n];
            if (hintText != null)
                hintText.text = n == lines.Length - 1 && !string.IsNullOrEmpty(lastLineHint) ? lastLineHint : defaultHint;
            bodyText.text = line;
            bodyText.maxVisibleCharacters = 0;
            if (hintText != null) hintText.enabled = false;

            _talking = true;
            for (int i = 1; i <= line.Length; i++)
            {
                bodyText.maxVisibleCharacters = i;
                float t = 0f;
                while (t < charDelay)
                {
                    if (AdvancePressed()) { i = line.Length; break; }
                    t += Time.deltaTime;
                    yield return null;
                }
            }
            bodyText.maxVisibleCharacters = int.MaxValue;
            _talking = false;

            if (hintText != null) hintText.enabled = true;
            yield return null; // don't reuse the press that skipped the typewriter
            while (!AdvancePressed()) yield return null;
        }

        _talking = false;
        if (hintText != null)
        {
            hintText.enabled = false;
            hintText.text = defaultHint;
        }
        yield return Fade(dialogueGroup, 1f, 0f, 0.3f);
        yield return Squash(0.15f); // happy little bounce: the player said yes
        yield return MoveTo(mascot.position, mascot.rotation, 0.3f, 0.3f);
    }

    static bool AdvancePressed()
    {
        var kb = Keyboard.current;
        if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame)) return true;
        var mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame) return true;
        var pad = Gamepad.current;
        return pad != null && pad.buttonSouth.wasPressedThisFrame;
    }

    // ---------- Spyglass ----------

    /// <summary>Builds the lens mask in memory: black outside, see-through circle inside.</summary>
    void SetupSpyglassLens()
    {
        if (spyglassLens == null && spyglassOverlay != null)
        {
            var lensTransform = spyglassOverlay.transform.Find("Lens");
            if (lensTransform != null) spyglassLens = lensTransform.GetComponent<Image>();
        }
        if (spyglassLens == null) return;

        const int size = 256;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx = (x + 0.5f) / size * 2f - 1f, dy = (y + 0.5f) / size * 2f - 1f;
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            float a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.86f, 0.98f, d));
            pixels[y * size + x] = new Color32(0, 0, 0, (byte)(a * 255f));
        }
        tex.SetPixels32(pixels);
        tex.Apply();

        spyglassLens.sprite = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f));
        spyglassLens.color = Color.white;
    }

    void PutSpyglassAway()
    {
        if (spyglass == null) return;
        spyglass.gameObject.SetActive(false);
        if (spyglassPocket != null)
            spyglass.SetLocalPositionAndRotation(spyglassPocket.localPosition, spyglassPocket.localRotation);
    }

    IEnumerator TakeSpyglass()
    {
        if (spyglass == null || spyglassPocket == null || spyglassEye == null) yield break;
        spyglass.SetLocalPositionAndRotation(spyglassPocket.localPosition, spyglassPocket.localRotation);
        spyglass.gameObject.SetActive(true);

        // Pull it out of the pocket (up), then raise it to the eye.
        Vector3 pulled = spyglassPocket.localPosition + Vector3.up * 0.15f;
        yield return MoveLocal(spyglass, pulled, spyglassPocket.localRotation, takeSpyglassTime * 0.4f);
        yield return MoveLocal(spyglass, spyglassEye.localPosition, spyglassEye.localRotation, takeSpyglassTime * 0.6f);
        yield return Squash(0.1f);
    }

    /// <summary>The spyglass circle stays for a moment, then grows until it fills the screen.</summary>
    IEnumerator ZoomSpyglassAfter(float delay)
    {
        if (spyglassOverlay == null) yield break;
        yield return new WaitForSeconds(delay);
        var rt = (RectTransform)spyglassOverlay.transform;
        for (float t = 0f; t < spyglassZoomTime; t += Time.deltaTime)
        {
            float k = t / spyglassZoomTime;
            rt.localScale = Vector3.one * Mathf.Lerp(1f, spyglassZoomScale, k * k);
            yield return null;
        }
        ResetSpyglassOverlay();
    }

    void ResetSpyglassOverlay()
    {
        if (spyglassOverlay == null) return;
        spyglassOverlay.alpha = 0f;
        spyglassOverlay.transform.localScale = Vector3.one;
    }

    static IEnumerator MoveLocal(Transform target, Vector3 pos, Quaternion rot, float duration)
    {
        Vector3 p0 = target.localPosition;
        Quaternion r0 = target.localRotation;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / duration);
            target.SetLocalPositionAndRotation(Vector3.Lerp(p0, pos, k), Quaternion.Slerp(r0, rot, k));
            yield return null;
        }
        target.SetLocalPositionAndRotation(pos, rot);
    }

    // ---------- Mascot motion ----------

    IEnumerator MoveTo(Vector3 targetPos, Quaternion targetRot, float duration, float arcHeight)
    {
        Vector3 startPos = mascot.position;
        Quaternion startRot = mascot.rotation;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, t / duration);
            Vector3 p = Vector3.Lerp(startPos, targetPos, k);
            p.y += Mathf.Sin(k * Mathf.PI) * arcHeight;
            mascot.SetPositionAndRotation(p, Quaternion.Slerp(startRot, targetRot, k));
            yield return null;
        }
        mascot.SetPositionAndRotation(targetPos, targetRot);
    }

    /// <summary>Waddles to a point, facing where it goes.</summary>
    IEnumerator WalkTo(Vector3 target, int steps)
    {
        Vector3 start = mascot.position;
        Quaternion facing = FacingTo(start, target);
        steps = Mathf.Max(1, steps);
        for (int i = 1; i <= steps; i++)
        {
            float k = (float)i / steps;
            Quaternion rock = i == steps ? Quaternion.identity : Quaternion.Euler(0f, 0f, i % 2 == 0 ? 6f : -6f);
            yield return MoveTo(Vector3.Lerp(start, target, k), facing * rock, stepTime, stepHeight);
        }
    }

    /// <summary>Hops from one child of path to the next (stairs), facing the direction of travel.</summary>
    IEnumerator FollowPath(Transform path, int fromIndex, int toIndexExclusive)
    {
        if (path == null) yield break;
        int end = Mathf.Min(toIndexExclusive, path.childCount);
        for (int i = Mathf.Max(0, fromIndex); i < end; i++)
        {
            Vector3 target = path.GetChild(i).position;
            yield return MoveTo(target, FacingTo(mascot.position, target), stairStepTime, 0.16f);
        }
    }

    /// <summary>Walks through every child of path in the given total time.</summary>
    IEnumerator FollowPathTimed(Transform path, float totalTime)
    {
        if (path == null || path.childCount == 0) yield break;
        float perPoint = totalTime / path.childCount;
        for (int i = 0; i < path.childCount; i++)
        {
            Vector3 target = path.GetChild(i).position;
            if ((target - mascot.position).sqrMagnitude < 0.0025f) continue; // already there
            int hops = Mathf.Max(1, Mathf.RoundToInt(perPoint / stepTime));
            Vector3 start = mascot.position;
            Quaternion facing = FacingTo(start, target);
            for (int h = 1; h <= hops; h++)
            {
                Quaternion rock = Quaternion.Euler(0f, 0f, h % 2 == 0 ? 6f : -6f);
                yield return MoveTo(Vector3.Lerp(start, target, (float)h / hops), facing * rock, perPoint / hops, stepHeight);
            }
        }
    }

    Quaternion FacingTo(Vector3 from, Vector3 to)
    {
        Vector3 d = to - from;
        d.y = 0f;
        return d.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(d) : mascot.rotation;
    }

    IEnumerator LookAround()
    {
        Quaternion baseRot = mascot.rotation;
        float third = lookAroundTime / 3f;
        yield return Rotate(baseRot, baseRot * Quaternion.Euler(0f, -30f, 0f), third);
        yield return Rotate(mascot.rotation, baseRot * Quaternion.Euler(0f, 30f, 0f), third);
        yield return Rotate(mascot.rotation, baseRot, third);
    }

    IEnumerator Rotate(Quaternion from, Quaternion to, float duration)
    {
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            mascot.rotation = Quaternion.Slerp(from, to, Mathf.SmoothStep(0f, 1f, t / duration));
            yield return null;
        }
        mascot.rotation = to;
    }

    IEnumerator Squash(float duration)
    {
        Vector3 squashed = new Vector3(_baseScale.x * 1.12f, _baseScale.y * 0.88f, _baseScale.z * 1.12f);
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            mascot.localScale = Vector3.Lerp(_baseScale, squashed, Mathf.Sin(t / duration * Mathf.PI));
            yield return null;
        }
        mascot.localScale = _baseScale;
    }

    IEnumerator Breathe()
    {
        for (float t = 0f; _sleeping; t += Time.deltaTime)
        {
            float s = 1f + Mathf.Sin(t * 2.5f) * 0.04f;
            mascot.localScale = new Vector3(_baseScale.x * s, _baseScale.y, _baseScale.z * s);
            yield return null;
        }
        mascot.localScale = _baseScale;
    }

    IEnumerator TalkBob()
    {
        float t = 0f;
        while (dialogueGroup.alpha > 0f || _talking)
        {
            if (_talking)
            {
                t += Time.deltaTime;
                float s = 1f + Mathf.Abs(Mathf.Sin(t * 14f)) * 0.05f;
                mascot.localScale = new Vector3(_baseScale.x, _baseScale.y * s, _baseScale.z);
            }
            else
            {
                mascot.localScale = Vector3.Lerp(mascot.localScale, _baseScale, Time.deltaTime * 10f);
            }
            yield return null;
        }
        mascot.localScale = _baseScale;
    }

    // ---------- Camera ----------

    void SetShot(GameObject shot)
    {
        foreach (var cam in new[] { camEstablish, camBed, camHatch, camOverShoulder, camBalconyFront, camDescentWide, camDescentLow, camPath })
        {
            if (cam != null) cam.SetActive(cam == shot);
        }
    }

    /// <summary>Switches shot with no blend.</summary>
    IEnumerator CutTo(GameObject shot)
    {
        return WithCut(() => SetShot(shot));
    }

    /// <summary>Runs a camera change with the brain set to cut instead of blend.</summary>
    IEnumerator WithCut(System.Action change)
    {
        if (brain == null) { change(); yield break; }
        var previous = brain.DefaultBlend;
        brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);
        change();
        yield return null;
        yield return null;
        brain.DefaultBlend = previous;
    }

    /// <summary>Gentle dolly forward of a shot.</summary>
    static IEnumerator Push(GameObject shot, float distance, float duration)
    {
        if (shot == null || duration <= 0f) yield break;
        Transform t = shot.transform;
        Vector3 start = t.position;
        Vector3 end = start + t.forward * distance;
        for (float e = 0f; e < duration; e += Time.deltaTime)
        {
            t.position = Vector3.Lerp(start, end, Mathf.SmoothStep(0f, 1f, e / duration));
            yield return null;
        }
        t.position = end;
    }

    // ---------- UI helpers ----------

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
}
