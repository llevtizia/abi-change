using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Builds the world trailer scene from the colleague's level (Assets/Scenes/abi-1.unity).
/// Menu: ABI > Build Trailer Scene
///
/// Makes a copy of the level, strips everything that belongs to gameplay (player, cameras,
/// UI, the Required prefab, coin counter, fog zones), moves the level far from the Intro tower,
/// and adds a TrailerDirector with five 4-second shots aimed at the level's landmarks,
/// titles, letterbox bars and an AudioSource for the music.
/// The source level is never modified. Running it again rebuilds the trailer scene.
/// </summary>
public static class TrailerSceneBuilder
{
    const string SourceScenePath = "Assets/Scenes/abi-1.unity";
    const string TrailerScenePath = "Assets/Scenes/Trailer_World.unity";
    const string FontPath = "Assets/Art/Fonts/freedoka/Fredoka-VariableFont_wdth,wght SDF.asset";

    // Far from the Intro tower and glade, beyond the Intro cameras' far clip plane.
    static readonly Vector3 WorldOffset = new Vector3(3000f, 0f, 0f);

    static readonly string[] StripRootNames = { "Required", "Platform Character", "FogZone", "Main Camera", "EventSystem" };
    static readonly string[] StripComponentNames = { "CoinCounter", "FogZone" };

    [MenuItem("ABI/Build Trailer Scene")]
    public static void Build()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SourceScenePath) == null)
        {
            EditorUtility.DisplayDialog("Trailer", "Source level not found: " + SourceScenePath, "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        AssetDatabase.DeleteAsset(TrailerScenePath);
        if (!AssetDatabase.CopyAsset(SourceScenePath, TrailerScenePath))
        {
            EditorUtility.DisplayDialog("Trailer", "Could not copy " + SourceScenePath, "OK");
            return;
        }

        var scene = EditorSceneManager.OpenScene(TrailerScenePath, OpenSceneMode.Single);

        // 1. Strip gameplay
        int removed = 0;
        foreach (var root in scene.GetRootGameObjects())
        {
            if (ShouldStrip(root))
            {
                Object.DestroyImmediate(root);
                removed++;
            }
        }
        // Inside the level, switch off (not delete: they may be inside prefab instances)
        // anything that would fight with the Intro: cameras, UI, listeners, players, sun lights, coin counter.
        int disabled = 0;
        foreach (var root in scene.GetRootGameObjects())
        {
            var kill = new HashSet<GameObject>();
            foreach (var c in root.GetComponentsInChildren<Camera>(true)) kill.Add(c.gameObject);
            foreach (var c in root.GetComponentsInChildren<Canvas>(true)) kill.Add(c.gameObject);
            foreach (var c in root.GetComponentsInChildren<EventSystem>(true)) kill.Add(c.gameObject);
            foreach (var c in root.GetComponentsInChildren<AudioListener>(true)) kill.Add(c.gameObject);
            foreach (var c in root.GetComponentsInChildren<CharacterController>(true)) kill.Add(c.gameObject);
            foreach (var l in root.GetComponentsInChildren<Light>(true))
                if (l.type == LightType.Directional) kill.Add(l.gameObject); // the Intro scene provides the sun
            foreach (var go in kill)
            {
                if (go.activeSelf) { go.SetActive(false); disabled++; }
            }
            foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (mb != null && StripComponentNames.Contains(mb.GetType().Name)) mb.enabled = false;
            }
        }

        // 2. Group the level and move it away from the tower
        var world = new GameObject("TrailerWorld").transform;
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.transform != world) root.transform.SetParent(world, true);
        }
        world.position = WorldOffset;

        var all = BoundsOf(world);
        if (all.size == Vector3.zero)
        {
            EditorUtility.DisplayDialog("Trailer", "The level has no visible geometry after stripping.", "OK");
            return;
        }

        // 3. Director, camera, shots, UI
        var directorGo = new GameObject("TrailerDirector");
        var director = directorGo.AddComponent<TrailerDirector>();

        var camGo = new GameObject("TrailerCam");
        camGo.transform.SetParent(directorGo.transform);
        camGo.AddComponent<CinemachineCamera>();
        camGo.SetActive(false);
        director.trailerCamera = camGo;

        var shotsRoot = new GameObject("Shots").transform;
        shotsRoot.SetParent(directorGo.transform);
        director.shots = BuildShots(world, all, shotsRoot).ToArray();

        BuildUI(director, directorGo.transform);

        var music = directorGo.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.loop = false;
        music.spatialBlend = 0f;
        director.music = music;

        EditorSceneManager.SaveScene(scene);
        AddToBuildSettings(TrailerScenePath);
        Selection.activeGameObject = directorGo;
        Debug.Log("[ABI] Trailer scene built at " + TrailerScenePath + " (" + removed + " gameplay objects removed, " + disabled + " switched off). " +
                  "Open the Intro scene and press Play: the trailer starts when Abi looks through the spyglass.");
    }

    static bool ShouldStrip(GameObject root)
    {
        return StripRootNames.Any(n => root.name.Contains(n));
    }

    // ---------------------------------------------------------------------
    // Shots: five 4-second shots aimed at the level's landmarks
    // ---------------------------------------------------------------------

    static List<TrailerDirector.Shot> BuildShots(Transform world, Bounds all, Transform parent)
    {
        var shots = new List<TrailerDirector.Shot>();
        float span = Mathf.Max(all.extents.x, all.extents.z);
        Vector3 c = all.center;

        // 1. Establishing: high and wide over the whole level, slow orbit and push.
        shots.Add(MakeShot(parent, "1_Establishing",
            Orbit(c, span * 1.1f + 8f, all.max.y + 10f, 210f), c,
            Orbit(c, span * 0.85f + 6f, all.max.y + 7f, 232f), c,
            4f, "Nature has taken it back"));

        // 2. Low glide over the water.
        var water = Landmark(world, "Water", "WaterBed");
        Bounds w = water ?? new Bounds(c, all.size * 0.4f);
        float wr = Mathf.Max(w.extents.x, w.extents.z) + 6f;
        shots.Add(MakeShot(parent, "2_Water",
            Orbit(w.center, wr, w.max.y + 1.4f, 160f), w.center + Vector3.up,
            Orbit(w.center, wr * 0.55f, w.max.y + 1.1f, 175f), w.center + Vector3.up,
            4f, ""));

        // 3. Dolly alongside the viaduct.
        var viaduct = Landmark(world, "Viaduct", "ViaductStructure");
        if (viaduct.HasValue)
        {
            Bounds v = viaduct.Value;
            bool alongX = v.extents.x >= v.extents.z;
            Vector3 axis = alongX ? Vector3.right : Vector3.forward;
            Vector3 side = alongX ? Vector3.forward : Vector3.right;
            float len = (alongX ? v.extents.x : v.extents.z) * 0.8f;
            float off = (alongX ? v.extents.z : v.extents.x) + 7f;
            Vector3 h = Vector3.up * (v.extents.y * 0.4f);
            Vector3 a = v.center - axis * len - side * off + h;
            Vector3 b = v.center + axis * len - side * off + h;
            shots.Add(MakeShot(parent, "3_Viaduct", a, v.center - axis * len * 0.3f, b, v.center + axis * len * 0.6f, 4f, "The sunken line"));
        }
        else
        {
            shots.Add(MakeShot(parent, "3_Side",
                Orbit(c, span * 0.7f, c.y + 3f, 300f), c,
                Orbit(c, span * 0.7f, c.y + 3f, 330f), c, 4f, "The sunken line"));
        }

        // 4. Low angle crane up on a greenhouse (or the solar panels).
        var green = Landmark(world, "Greenhouse", "SolarPanel");
        Bounds g = green ?? new Bounds(c, all.size * 0.3f);
        float gr = Mathf.Max(g.extents.x, g.extents.z) + 4f;
        shots.Add(MakeShot(parent, "4_Greenhouse",
            Orbit(g.center, gr, g.min.y + 0.6f, 140f), g.center + Vector3.up * 0.5f,
            Orbit(g.center, gr * 0.9f, g.max.y + 2.5f, 150f), g.center,
            4f, ""));

        // 5. From a roof garden, pull back high to reveal the whole level.
        var roof = Landmark(world, "RoofGarden", "RuinHouse");
        Bounds r = roof ?? new Bounds(c, Vector3.one * 4f);
        shots.Add(MakeShot(parent, "5_Reveal",
            Orbit(r.center, Mathf.Max(r.extents.x, r.extents.z) + 5f, r.max.y + 2f, 30f), r.center,
            Orbit(c, span * 1.3f + 10f, all.max.y + 18f, 40f), c,
            4f, "Every step you take grows the world back"));

        return shots;
    }

    static TrailerDirector.Shot MakeShot(Transform parent, string name, Vector3 fromPos, Vector3 fromLook, Vector3 toPos, Vector3 toLook, float duration, string title)
    {
        var shotRoot = new GameObject("Shot_" + name).transform;
        shotRoot.SetParent(parent);
        var from = MakePose(shotRoot, "From", fromPos, fromLook);
        var to = MakePose(shotRoot, "To", toPos, toLook);
        return new TrailerDirector.Shot { from = from, to = to, duration = duration, title = title };
    }

    static Transform MakePose(Transform parent, string name, Vector3 pos, Vector3 look)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent);
        Vector3 dir = look - pos;
        t.SetPositionAndRotation(pos, dir.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(dir) : Quaternion.identity);
        return t;
    }

    static Vector3 Orbit(Vector3 center, float radius, float height, float yawDegrees)
    {
        var dir = Quaternion.Euler(0f, yawDegrees, 0f) * Vector3.forward;
        return new Vector3(center.x + dir.x * radius, height, center.z + dir.z * radius);
    }

    /// <summary>Bounds of the first object under world whose name matches one of the names (largest if several).</summary>
    static Bounds? Landmark(Transform world, params string[] names)
    {
        foreach (var n in names)
        {
            Bounds? best = null;
            foreach (var t in world.GetComponentsInChildren<Transform>(true))
            {
                if (t.name != n) continue;
                var b = BoundsOf(t);
                if (b.size == Vector3.zero) continue;
                if (!best.HasValue || b.size.sqrMagnitude > best.Value.size.sqrMagnitude) best = b;
            }
            if (best.HasValue) return best;
        }
        return null;
    }

    static Bounds BoundsOf(Transform t)
    {
        var renderers = t.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return new Bounds(t.position, Vector3.zero);
        var b = renderers[0].bounds;
        foreach (var r in renderers) b.Encapsulate(r.bounds);
        return b;
    }

    // ---------------------------------------------------------------------
    // UI: letterbox bars, dip to black, titles
    // ---------------------------------------------------------------------

    static void BuildUI(TrailerDirector director, Transform parent)
    {
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);

        var canvasGo = new GameObject("TrailerUI", typeof(RectTransform));
        canvasGo.transform.SetParent(parent);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5; // below the Intro UI, so the Intro fade and spyglass cover it
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        director.canvasGroup = canvasGo.AddComponent<CanvasGroup>();
        director.canvasGroup.blocksRaycasts = false;

        // Cinematic letterbox
        Fill(MakeRect("BarTop", canvasGo.transform, new Vector2(0f, 0.9f), new Vector2(1f, 1f)), Color.black);
        Fill(MakeRect("BarBottom", canvasGo.transform, new Vector2(0f, 0f), new Vector2(1f, 0.1f)), Color.black);

        // Title, lower third
        var title = MakeRect("Title", canvasGo.transform, new Vector2(0.06f, 0.13f), new Vector2(0.94f, 0.3f));
        director.titleGroup = title.gameObject.AddComponent<CanvasGroup>();
        var tmp = title.gameObject.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.fontSize = 64f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.BottomLeft;
        tmp.color = new Color(0.98f, 0.94f, 0.82f);
        tmp.raycastTarget = false;
        tmp.text = "";
        director.titleText = tmp;

        // Dip to black between shots
        var dip = MakeRect("Dip", canvasGo.transform, Vector2.zero, Vector2.one);
        Fill(dip, Color.black);
        director.dip = dip.gameObject.AddComponent<CanvasGroup>();
        director.dip.alpha = 0f;

        director.canvasGroup.alpha = 0f;
        director.titleGroup.alpha = 0f;
    }

    static RectTransform MakeRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return rt;
    }

    static void Fill(RectTransform rt, Color color)
    {
        var img = rt.gameObject.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
    }

    static void AddToBuildSettings(string path)
    {
        var scenes = EditorBuildSettings.scenes.ToList();
        if (scenes.Any(s => s.path == path)) return;
        scenes.Add(new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
