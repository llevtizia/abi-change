using System.IO;
using System.Linq;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// <summary>
/// Builds the Intro scene for the ABI.change pitch demo.
/// Menu: ABI > Build Intro Scene
///
/// A stone tower alone in a misty landscape. Abi wakes up in the room at the top,
/// climbs to the balcony, looks through a spyglass at forests, mountains and a
/// mysterious path, then walks down the outside stairs and sets off along the path.
/// Uses Assets/Abi2.fbx as the mascot when present, otherwise a stand-in built from
/// primitives. Running it again rebuilds the scene from scratch (it asks first).
/// </summary>
public static class IntroSceneBuilder
{
    const string ScenePath = "Assets/Scenes/Intro.unity";
    const string OutFolder = "Assets/Art/Intro";
    const string KitPath = "Assets/Art/Platform/Models/kenney_platformer-kit/Models/FBX format/";
    const string FontPath = "Assets/Art/Fonts/freedoka/Fredoka-VariableFont_wdth,wght SDF.asset";
    const string MascotModelPath = "Assets/Abi2.fbx"; // used if present, otherwise a stand-in built from primitives

    // Tower
    const float E = 18f;            // height of the room floor above the ground
    const float R = 3.4f;           // inner radius (to the middle of each wall)
    const float H = 4.2f;           // room height
    const float T = 0.4f;           // wall thickness
    const int Sides = 12;
    const float WinHalf = 0.62f, WinBottom = 0.35f, WinTop = 2.7f;
    const float MattressTop = 0.63f; // above the room floor
    const float Outer = R + T;               // outer radius of the tower
    const float RoofTop = E + H + 0.5f;      // floor of the balcony on top of the tower
    const float StairR = Outer + 0.7f;       // radius of the outside spiral stairs
    const float ParapetHeight = 0.45f;       // low enough for Abi to look over it

    // ---------------------------------------------------------------------
    // Menu entries
    // ---------------------------------------------------------------------

    [MenuItem("ABI/Build Intro Scene")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
            !EditorUtility.DisplayDialog("Intro scene", ScenePath + " already exists. Rebuild it from scratch?", "Rebuild", "Cancel"))
            return;

        EnsureFolder(OutFolder);
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var m = new Mats();
        var sun = BuildLighting();
        Transform roomStairs, descent;
        BuildTower(m, out roomStairs, out descent);
        var pathWalk = BuildLandscape(m);

        // Mascot
        Transform spyglass, pocket, eye;
        var mascot = BuildMascot(m, out spyglass, out pocket, out eye);
        float lift = LyingLift(mascot);

        var poses = new GameObject("Poses").transform;
        var poseLying = MakePose("Pose_Lying", poses, new Vector3(0f, E + MattressTop + lift, -0.8f), Quaternion.Euler(-90f, 0f, 0f));
        var poseStanding = MakePose("Pose_Standing", poses, new Vector3(0f, E + MattressTop, -1.3f), Quaternion.identity);
        var stairsFoot = MakePose("Pose_StairsFoot", poses, OnCircle(2.1f, 42f, E), Quaternion.Euler(0f, 42f, 0f));
        var hatchPos = OnCircle(2.2f, 225f, RoofTop);
        var parapetPos = new Vector3(0f, RoofTop, Outer - 0.65f);
        var poseHatch = MakePose("Pose_Hatch", poses, hatchPos, Quaternion.LookRotation(Flat(parapetPos - hatchPos)));
        var poseParapet = MakePose("Pose_Parapet", poses, parapetPos, Quaternion.identity);
        mascot.SetPositionAndRotation(poseLying.position, poseLying.rotation);

        // Cameras
        var camRoot = new GameObject("Cameras").transform;
        var brain = BuildMainCamera(camRoot);
        var camEstablish = Shot("Shot_1_Establish", camRoot, new Vector3(-55f, 30f, -75f), new Vector3(0f, 15f, 0f));
        var camBed = Shot("Shot_2_Bed", camRoot, new Vector3(0.9f, E + 1.7f, -2.9f), new Vector3(0.6f, E + 0.8f, 0.8f));
        var camHatch = Shot("Shot_3_Balcony", camRoot, new Vector3(-5.5f, RoofTop + 3f, -6f), new Vector3(-0.3f, RoofTop + 0.3f, 0.8f));
        var camOverShoulder = Shot("Shot_4_OverShoulder", camRoot, parapetPos + new Vector3(0.5f, 1.3f, -1.15f), new Vector3(0f, 8f, 45f));
        var camBalconyFront = Shot("Shot_5_Decision", camRoot, parapetPos + new Vector3(0.3f, 1.1f, 2.6f), parapetPos + new Vector3(0f, 0.55f, 0f));
        var camDescentWide = Shot("Shot_6_DescentWide", camRoot, new Vector3(34f, 20f, 26f), new Vector3(0f, 15f, 0f));
        var camDescentLow = Shot("Shot_7_DescentLow", camRoot, new Vector3(-13f, 1.4f, 6f), new Vector3(-3f, 2.5f, -0.5f));
        var camPath = Shot("Shot_8_Path", camRoot, new Vector3(1.4f, 1.8f, 4.6f), new Vector3(0f, 1f, 30f));
        foreach (var c in new[] { camBed, camHatch, camOverShoulder, camBalconyFront, camDescentWide, camDescentLow, camPath })
            c.SetActive(false);

        var gaze = BuildGaze(camRoot);

        BuildVolume();

        // UI + sequence
        var seqGo = new GameObject("IntroSequence");
        var seq = seqGo.AddComponent<IntroSequence>();
        BuildUI(seq);
        seq.mascot = mascot;
        seq.poseLying = poseLying;
        seq.poseStanding = poseStanding;
        seq.stairsFoot = stairsFoot;
        seq.roomStairs = roomStairs;
        seq.poseHatch = poseHatch;
        seq.poseParapet = poseParapet;
        seq.descentPath = descent;
        seq.pathWalk = pathWalk;
        seq.spyglass = spyglass;
        seq.spyglassPocket = pocket;
        seq.spyglassEye = eye;
        seq.brain = brain;
        seq.camEstablish = camEstablish;
        seq.camBed = camBed;
        seq.camHatch = camHatch;
        seq.camOverShoulder = camOverShoulder;
        seq.camBalconyFront = camBalconyFront;
        seq.camDescentWide = camDescentWide;
        seq.camDescentLow = camDescentLow;
        seq.camPath = camPath;
        seq.gazeDirector = gaze;
        seq.trailerScene = "";

        RenderSettings.sun = sun;

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddToBuildSettings(ScenePath);
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = seqGo;
        Debug.Log("[ABI] Intro scene built at " + ScenePath + ". Press Play to watch it.");
    }

    /// <summary>The path into the mist, from the foot of the tower (t = 0) to its mysterious end (t = 1).</summary>
    static Vector3 PathPoint(float t)
    {
        return new Vector3(10f * Mathf.Sin(3f * t) * t, 0f, 8f + 175f * t);
    }

    static Vector3 OnCircle(float radius, float yawDegrees, float y)
    {
        var d = Quaternion.Euler(0f, yawDegrees, 0f) * Vector3.forward * radius;
        return new Vector3(d.x, y, d.z);
    }

    static Vector3 Flat(Vector3 v)
    {
        v.y = 0f;
        return v.sqrMagnitude > 0.0001f ? v : Vector3.forward;
    }

    /// <summary>
    /// Select a model (FBX/prefab) in the Project window, open the Intro scene, then run this
    /// to put it in place of the stand-in mascot. It is rescaled to 1 m with its pivot at the feet.
    /// The spyglass is kept.
    /// </summary>
    [MenuItem("ABI/Replace Intro Mascot With Selected Model")]
    public static void ReplaceMascot()
    {
        var model = Selection.activeObject as GameObject;
        if (model == null || !EditorUtility.IsPersistent(model))
        {
            EditorUtility.DisplayDialog("Replace mascot", "Select a model or prefab in the Project window first.", "OK");
            return;
        }

        var seq = Object.FindAnyObjectByType<IntroSequence>();
        if (seq == null || seq.mascot == null)
        {
            EditorUtility.DisplayDialog("Replace mascot", "Open the Intro scene first (ABI > Build Intro Scene).", "OK");
            return;
        }

        var old = seq.mascot.Find("Model");
        if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

        var pos = seq.mascot.position;
        var rot = seq.mascot.rotation;
        seq.mascot.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        var go = (GameObject)PrefabUtility.InstantiatePrefab(model);
        go.name = "Model";
        go.transform.SetParent(seq.mascot, false);
        FitToHeight(go.transform, 1f);
        Undo.RegisterCreatedObjectUndo(go, "Replace mascot");
        float lift = LyingLift(seq.mascot);
        seq.mascot.SetPositionAndRotation(pos, rot);

        if (seq.poseLying != null)
        {
            Undo.RecordObject(seq.poseLying, "Replace mascot");
            var p = seq.poseLying.position;
            seq.poseLying.position = new Vector3(p.x, E + MattressTop + lift, p.z);
        }

        EditorSceneManager.MarkSceneDirty(seq.gameObject.scene);
        Debug.Log("[ABI] Mascot replaced with " + model.name + ". Save the scene to keep it. If it faces the wrong way, rotate Mascot/Model by 180 on Y.");
    }

    // ---------------------------------------------------------------------
    // Lighting, sky, fog (cozy interior values from the lighting guide)
    // ---------------------------------------------------------------------

    static Light BuildLighting()
    {
        var root = new GameObject("Lighting").transform;

        // Warm key light, low enough to come in through the window.
        var sunGo = new GameObject("Sun");
        sunGo.transform.SetParent(root);
        sunGo.transform.rotation = Quaternion.Euler(38f, 200f, 0f);
        var sun = sunGo.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(1f, 0.91f, 0.78f);   // #FFE8C8
        sun.intensity = 1.15f;
        sun.shadows = LightShadows.Soft;

        // A shaft of sunlight through the window onto the floor.
        var shaft = new GameObject("SunShaft").AddComponent<Light>();
        shaft.transform.SetParent(root);
        shaft.transform.position = new Vector3(0.6f, E + 4.5f, 7f);
        shaft.transform.rotation = Quaternion.LookRotation(new Vector3(0f, E, 0.4f) - shaft.transform.position);
        shaft.type = LightType.Spot;
        shaft.spotAngle = 38f;
        shaft.innerSpotAngle = 18f;
        shaft.range = 16f;
        shaft.intensity = 28f;
        shaft.color = new Color(1f, 0.86f, 0.64f);
        shaft.shadows = LightShadows.Soft;

        var fill = new GameObject("RoomFill").AddComponent<Light>();
        fill.transform.SetParent(root);
        fill.transform.position = new Vector3(-1.4f, E + 3f, -1.5f);
        fill.type = LightType.Point;
        fill.color = new Color(1f, 0.82f, 0.62f);
        fill.range = 6f;
        fill.intensity = 0.7f;

        var sky = SaveMaterial(new Material(Shader.Find("Skybox/Procedural")), "Sky");
        sky.SetFloat("_SunSize", 0.05f);
        sky.SetFloat("_AtmosphereThickness", 1.1f);
        sky.SetColor("_SkyTint", new Color(0.6f, 0.74f, 0.82f));
        sky.SetColor("_GroundColor", new Color(0.4f, 0.45f, 0.32f));
        sky.SetFloat("_Exposure", 1.25f);
        RenderSettings.skybox = sky;

        // Gradient ambient: cool sky, neutral equator, dark warm ground.
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.6f, 0.7f, 0.78f);
        RenderSettings.ambientEquatorColor = new Color(0.55f, 0.53f, 0.47f);
        RenderSettings.ambientGroundColor = new Color(0.27f, 0.22f, 0.17f);

        // The landscape is wrapped in mist: pale, slightly cool fog.
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.0075f;
        RenderSettings.fogColor = new Color(0.78f, 0.82f, 0.84f);

        return sun;
    }

    // ---------------------------------------------------------------------
    // The tower: room, balcony on top, stairs inside and outside
    // ---------------------------------------------------------------------

    static void BuildTower(Mats m, out Transform roomStairs, out Transform descent)
    {
        var tower = new GameObject("Tower").transform;
        var rnd = new System.Random(3);
        float Rn(float a, float b) => a + (float)rnd.NextDouble() * (b - a);

        float segWidth = 2f * (R + T * 0.5f) * Mathf.Tan(Mathf.PI / Sides) + 0.08f;

        // Room walls: a ring of stone segments, the one facing +Z has the window.
        var walls = new GameObject("Walls").transform;
        walls.SetParent(tower);
        for (int i = 0; i < Sides; i++)
        {
            float yaw = i * 360f / Sides;
            var seg = new GameObject("Wall_" + i).transform;
            seg.SetParent(walls);
            seg.SetPositionAndRotation(new Vector3(0f, E + H * 0.5f, 0f) + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * (R + T * 0.5f),
                Quaternion.Euler(0f, yaw, 0f));
            var mat = i % 3 == 1 ? m.mossStone : m.stone;

            if (i != 0)
            {
                BoxLocal("Stone", seg, Vector3.zero, new Vector3(segWidth, H, T), mat);
                continue;
            }

            float side = segWidth * 0.5f - WinHalf;
            BoxLocal("Left", seg, new Vector3(-(WinHalf + side * 0.5f), 0f, 0f), new Vector3(side, H, T), mat);
            BoxLocal("Right", seg, new Vector3(WinHalf + side * 0.5f, 0f, 0f), new Vector3(side, H, T), mat);
            BoxLocal("Below", seg, new Vector3(0f, -H * 0.5f + WinBottom * 0.5f, 0f), new Vector3(WinHalf * 2f, WinBottom, T), mat);
            BoxLocal("Above", seg, new Vector3(0f, (WinTop + H) * 0.5f - H * 0.5f, 0f), new Vector3(WinHalf * 2f, H - WinTop, T), mat);
            BoxLocal("Sill", seg, new Vector3(0f, -H * 0.5f + WinBottom, -0.06f), new Vector3(WinHalf * 2f + 0.3f, 0.08f, T + 0.22f), m.stoneLight);
            BoxLocal("Lintel", seg, new Vector3(0f, -H * 0.5f + WinTop, 0f), new Vector3(WinHalf * 2f + 0.3f, 0.12f, T + 0.08f), m.stoneLight);
        }

        // Floor, ceiling, balcony floor and the trunk down to the ground.
        Disc("Floor", tower, new Vector3(0f, E - 0.1f, 0f), Outer * 2f, 0.1f, m.stoneDark);
        Disc("Ceiling", tower, new Vector3(0f, E + H + 0.1f, 0f), Outer * 2f, 0.1f, m.stoneDark);
        Disc("BalconyFloor", tower, new Vector3(0f, RoofTop - 0.15f, 0f), Outer * 2f + 0.6f, 0.15f, m.stoneLight);
        Disc("Trunk", tower, new Vector3(0f, (E - 0.2f) * 0.5f, 0f), Outer * 2f, (E - 0.2f) * 0.5f, m.stone);

        // --- Room ---
        var bed = new GameObject("Bed").transform;
        bed.SetParent(tower);
        Box("Bed_Frame", bed, new Vector3(0f, E + 0.25f, -1.5f), new Vector3(1.4f, 0.45f, 2.1f), m.wood);
        Box("Bed_Headboard", bed, new Vector3(0f, E + 0.7f, -2.6f), new Vector3(1.5f, 1.1f, 0.12f), m.wood);
        Box("Mattress", bed, new Vector3(0f, E + MattressTop - 0.09f, -1.5f), new Vector3(1.3f, 0.18f, 2f), m.mattress);
        Box("Pillow", bed, new Vector3(0f, E + MattressTop + 0.08f, -2.25f), new Vector3(0.9f, 0.16f, 0.4f), m.mattress);
        Box("Blanket", bed, new Vector3(0f, E + MattressTop + 0.02f, -0.85f), new Vector3(1.36f, 0.05f, 0.85f), m.blanket);

        Disc("Rug", tower, new Vector3(0f, E + 0.005f, 0.9f), 2.4f, 0.005f, m.rug);

        // Days counted on the wall by the bed: Abi has been alone up here for a long time.
        var tally = new GameObject("DaysOnTheWall").transform;
        tally.SetParent(tower);
        for (int g = 0; g < 14; g++)
        {
            float yaw = 262f + (g % 7) * 5.2f;
            float y = E + 1.55f - (g / 7) * 0.32f;
            var group = new GameObject("Group_" + g).transform;
            group.SetParent(tally);
            group.SetPositionAndRotation(OnCircle(R - 0.01f, yaw, y), Quaternion.Euler(0f, yaw, 0f));
            for (int k = 0; k < 4; k++)
                BoxLocal("Mark", group, new Vector3(-0.09f + k * 0.06f, 0f, 0f), new Vector3(0.018f, 0.22f, 0.02f), m.chalk);
            BoxLocal("Cross", group, Vector3.zero, new Vector3(0.018f, 0.3f, 0.02f), m.chalk).localRotation = Quaternion.Euler(0f, 0f, 62f);
        }
        Box("Crate", tower, new Vector3(-2.1f, E + 0.25f, -1.8f), new Vector3(0.5f, 0.5f, 0.5f), m.woodDark);
        Box("Crate_Small", tower, new Vector3(-2.15f, E + 0.68f, -1.75f), new Vector3(0.35f, 0.36f, 0.35f), m.wood);

        // Stairs inside the room, along the wall, up to a hatch in the ceiling.
        roomStairs = new GameObject("RoomStairs").transform;
        roomStairs.SetParent(tower);
        const int roomSteps = 12;
        float roomRise = (H - 0.35f) / roomSteps;
        for (int i = 0; i < roomSteps; i++)
        {
            float yaw = 50f + i * 8.5f, top = roomRise * (i + 1);
            var block = Box("Step_" + i, roomStairs, OnCircle(R - 0.5f, yaw, E + top * 0.5f), new Vector3(0.5f, top, 0.85f), m.stoneLight);
            block.rotation = Quaternion.Euler(0f, yaw, 0f);
            MakePose("Top_" + i, roomStairs, OnCircle(R - 0.55f, yaw, E + top), Quaternion.identity);
        }
        // Remove the stone blocks from the waypoint list: keep them under a separate parent.
        var blocks = new GameObject("RoomStairBlocks").transform;
        blocks.SetParent(tower);
        for (int i = roomStairs.childCount - 1; i >= 0; i--)
        {
            var c = roomStairs.GetChild(i);
            if (c.name.StartsWith("Step_")) c.SetParent(blocks, true);
        }
        var hatchInside = Box("HatchOpening", tower, OnCircle(R - 0.55f, 50f + (roomSteps - 1) * 8.5f, E + H - 0.02f), new Vector3(0.9f, 0.05f, 0.9f), m.dark);
        hatchInside.rotation = Quaternion.Euler(0f, 50f + (roomSteps - 1) * 8.5f, 0f);

        // Nature reclaiming the room (kept away from the stairs on the +X side)
        var nature = new GameObject("Overgrowth").transform;
        nature.SetParent(tower);
        for (int i = 0; i < 10; i++)
        {
            float a = Rn(150f, 380f), d = Rn(2.3f, 3f);
            Disc("Moss", nature, OnCircle(d, a, E + 0.006f), Rn(0.6f, 1.4f), 0.006f, m.moss);
        }
        for (int i = 0; i < 14; i++)
        {
            float a = Rn(0f, 360f), len = Rn(0.6f, 2f);
            if (Mathf.Abs(Mathf.DeltaAngle(a, 0f)) < 20f) continue;              // keep the window clear
            if (Mathf.DeltaAngle(40f, a) > 0f && Mathf.DeltaAngle(a, 155f) > 0f) continue; // and the stairs
            var p = OnCircle(R - 0.08f, a, 0f);
            var vine = Box("Vine", nature, new Vector3(p.x, E + H - len * 0.5f, p.z), new Vector3(0.06f, len, 0.06f), m.leaf);
            vine.rotation = Quaternion.Euler(0f, a, Rn(-4f, 4f));
        }
        Prop("plant.fbx", nature, new Vector3(-2.4f, E, 1.6f), 30f, 1.6f);
        Prop("plant.fbx", nature, new Vector3(-2.5f, E, -0.6f), 200f, 1.4f);
        Prop("flowers.fbx", nature, new Vector3(-0.48f, E + WinBottom + 0.04f, R + 0.1f), 0f, 0.5f);
        Prop("flowers-tall.fbx", nature, new Vector3(0.48f, E + WinBottom + 0.04f, R + 0.1f), 90f, 0.45f);
        Prop("mushrooms.fbx", nature, new Vector3(-1.6f, E, -2.6f), 40f, 0.6f);
        Prop("stones.fbx", nature, new Vector3(-2.6f, E, 0.2f), 0f, 0.8f);
        Prop("flowers.fbx", nature, new Vector3(-2.7f, E, 0.8f), 70f, 0.7f);

        // --- Balcony on top: low parapet with a gap to the outside stairs, open hatch ---
        var balcony = new GameObject("Balcony").transform;
        balcony.SetParent(tower);
        float pr = Outer - 0.15f;
        float pWidth = 2f * pr * Mathf.Tan(Mathf.PI / Sides) + 0.06f;
        for (int i = 0; i < Sides; i++)
        {
            float yaw = i * 360f / Sides;
            if (Mathf.Abs(Mathf.DeltaAngle(yaw, 90f)) < 1f) continue; // gap towards the stairs
            var seg = Box("Parapet_" + i, balcony, OnCircle(pr, yaw, RoofTop + ParapetHeight * 0.5f), new Vector3(pWidth, ParapetHeight, 0.3f), i % 2 == 0 ? m.stoneLight : m.mossStone);
            seg.rotation = Quaternion.Euler(0f, yaw, 0f);
            if (i % 2 == 0) // a few taller merlons, away from where Abi looks out
            {
                if (Mathf.Abs(Mathf.DeltaAngle(yaw, 0f)) < 40f) continue;
                var merlon = Box("Merlon_" + i, balcony, OnCircle(pr, yaw, RoofTop + ParapetHeight + 0.25f), new Vector3(0.6f, 0.5f, 0.32f), m.stoneLight);
                merlon.rotation = Quaternion.Euler(0f, yaw, 0f);
            }
        }
        var hatchPos = OnCircle(2.2f, 225f, RoofTop);
        Box("HatchFrame", balcony, hatchPos + Vector3.up * 0.04f, new Vector3(1.05f, 0.08f, 1.05f), m.woodDark).rotation = Quaternion.Euler(0f, 45f, 0f);
        Box("HatchHole", balcony, hatchPos + Vector3.up * 0.081f, new Vector3(0.85f, 0.01f, 0.85f), m.dark).rotation = Quaternion.Euler(0f, 45f, 0f);
        var lid = new GameObject("HatchLid").transform;
        lid.SetParent(balcony);
        lid.SetPositionAndRotation(hatchPos + Quaternion.Euler(0f, 45f, 0f) * new Vector3(0f, 0.08f, -0.45f), Quaternion.Euler(-70f, 45f, 0f));
        BoxLocal("Lid", lid, new Vector3(0f, 0f, 0.43f), new Vector3(0.85f, 0.06f, 0.86f), m.wood);
        Prop("plant.fbx", balcony, OnCircle(2.6f, 300f, RoofTop), 10f, 1.3f);
        Prop("flowers.fbx", balcony, OnCircle(2.8f, 160f, RoofTop), 80f, 0.9f);
        Prop("mushrooms.fbx", balcony, OnCircle(2.4f, 260f, RoofTop), 0f, 0.6f);

        // --- Spiral stairs outside, from the gap in the parapet down to the ground ---
        var stairs = new GameObject("OutsideStairs").transform;
        stairs.SetParent(tower);
        descent = new GameObject("DescentPath").transform;
        descent.SetParent(tower);
        MakePose("0_Gap", descent, OnCircle(Outer - 0.35f, 90f, RoofTop), Quaternion.identity);

        int steps = Mathf.CeilToInt(RoofTop / 0.3f);
        float rise = RoofTop / steps;
        for (int i = 0; i < steps; i++)
        {
            float yaw = 90f + i * 7.6f;
            float top = RoofTop - (i + 1) * rise;
            var step = Box("Step_" + i, stairs, OnCircle(StairR, yaw, top - 0.1f), new Vector3(0.62f, 0.2f, 1f), i % 4 == 0 ? m.mossStone : m.stone);
            step.rotation = Quaternion.Euler(0f, yaw, 0f);
            var corbel = Box("Corbel_" + i, stairs, OnCircle(Outer + 0.1f, yaw, top - 0.25f), new Vector3(0.45f, 0.35f, 0.4f), m.stoneDark);
            corbel.rotation = Quaternion.Euler(0f, yaw, 0f);
            MakePose((i + 1).ToString("00") + "_Step", descent, OnCircle(StairR, yaw, top), Quaternion.identity);
        }

        // Outside: vines climbing the trunk, bushes around its foot, a lantern by the door of the path
        for (int i = 0; i < 16; i++)
        {
            float a = Rn(0f, 360f), len = Rn(3f, 12f);
            var p = OnCircle(Outer + 0.04f, a, 0f);
            var vine = Box("OuterVine", nature, new Vector3(p.x, Rn(len * 0.5f, E - len * 0.5f), p.z), new Vector3(0.18f, len, 0.06f), m.leaf);
            vine.rotation = Quaternion.Euler(0f, a, Rn(-6f, 6f));
        }
        for (int i = 0; i < 10; i++)
        {
            float a = i * 36f;
            if (Mathf.Abs(Mathf.DeltaAngle(a, 0f)) < 25f) continue; // keep the way to the path clear
            Prop("plant.fbx", nature, OnCircle(Outer + 2.8f, a, 0f), Rn(0f, 360f), Rn(2.5f, 4f));
        }
    }

    // ---------------------------------------------------------------------
    // The landscape: meadow, forest, mountains and a mysterious path
    // ---------------------------------------------------------------------

    /// <summary>Builds the landscape and returns the waypoints of the first stretch of the path.</summary>
    static Transform BuildLandscape(Mats m)
    {
        var land = new GameObject("Landscape").transform;
        var rnd = new System.Random(11);
        float Rn(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
        float PathX(float z) => PathPoint(Mathf.Clamp01((z - 8f) / 175f)).x;

        Box("Ground", land, new Vector3(0f, -0.5f, 0f), new Vector3(1200f, 1f, 1200f), m.grass);

        // The path, from the foot of the tower into the forest
        var path = new GameObject("Path").transform;
        path.SetParent(land);
        const int pathDiscs = 130;
        for (int i = 0; i <= pathDiscs; i++)
        {
            float t = (float)i / pathDiscs;
            Disc("Dirt", path, PathPoint(t) + Vector3.up * 0.012f, Rn(2f, 2.5f), 0.012f, m.dirt);
            if (i % 4 == 0)
            {
                float t2 = Mathf.Min(1f, t + 0.005f);
                var dir = Flat(PathPoint(t2) - PathPoint(t)).normalized;
                var sideways = new Vector3(dir.z, 0f, -dir.x) * ((i / 4) % 2 == 0 ? 1.6f : -1.6f);
                Prop("stones.fbx", path, PathPoint(t) + sideways, Rn(0f, 360f), Rn(0.5f, 0.9f));
            }
        }

        // Meadow around the tower
        var meadow = new GameObject("Meadow").transform;
        meadow.SetParent(land);
        string[] small = { "flowers.fbx", "flowers-tall.fbx", "flowers.fbx", "mushrooms.fbx" };
        for (int i = 0; i < 45; i++)
        {
            var p = OnCircle(Rn(7f, 24f), Rn(0f, 360f), 0f);
            if (p.z > 6f && Mathf.Abs(p.x - PathX(p.z)) < 1.8f) continue;
            Prop(small[i % small.Length], meadow, p, Rn(0f, 360f), Rn(0.9f, 1.8f));
        }

        // Forest: dense in front of the tower, around the path; sparser all around
        var forest = new GameObject("Forest").transform;
        forest.SetParent(land);
        for (int i = 0; i < 320; i++)
        {
            var p = new Vector3(Rn(-170f, 170f), 0f, Rn(22f, 215f));
            if (Mathf.Abs(p.x - PathX(p.z)) < 5.5f) continue;
            if (p.magnitude < 24f) continue;
            Prop(i % 4 == 0 ? "tree-pine.fbx" : "tree.fbx", forest, p, Rn(0f, 360f), Rn(7f, 13f));
        }
        for (int i = 0; i < 90; i++)
        {
            var p = OnCircle(Rn(26f, 160f), Rn(0f, 360f), 0f);
            if (p.z > 22f && Mathf.Abs(p.x) < 170f) continue;
            Prop(i % 3 == 0 ? "tree-pine.fbx" : "tree.fbx", forest, p, Rn(0f, 360f), Rn(7f, 12f));
        }

        // Ruins along the path
        var ruins = new GameObject("Ruins").transform;
        ruins.SetParent(land);
        for (int i = 0; i < 6; i++)
        {
            float t = 0.25f + i * 0.1f;
            var dir = Flat(PathPoint(t + 0.01f) - PathPoint(t)).normalized;
            var p = PathPoint(t) + new Vector3(dir.z, 0f, -dir.x) * (i % 2 == 0 ? 4.2f : -4.2f) + Vector3.down * 0.3f;
            var col = Column("Column_" + i, ruins, p, Rn(1f, 1.5f), Rn(2.5f, 6f), i % 2 == 0 ? m.stone : m.mossStone);
            col.rotation = Quaternion.Euler(Rn(-12f, 12f), Rn(0f, 360f), Rn(-12f, 12f));
            Prop("plant.fbx", ruins, col.TransformPoint(new Vector3(0f, 1f, 0f)), Rn(0f, 360f), 1.6f);
        }

        // The mysterious end of the path: an old arch, a soft light and floating glowing motes
        var mystery = new GameObject("Mystery").transform;
        mystery.SetParent(land);
        var archPos = PathPoint(0.93f);
        var archDir = Flat(PathPoint(0.94f) - archPos);
        ArchAt(mystery, archPos, 5.5f, 6.5f, m, Quaternion.LookRotation(archDir).eulerAngles.y);
        var glow = new GameObject("PathLight").AddComponent<Light>();
        glow.transform.SetParent(mystery);
        glow.transform.position = PathPoint(0.97f) + Vector3.up * 3f;
        glow.type = LightType.Point;
        glow.color = new Color(0.55f, 0.95f, 1f);
        glow.range = 30f;
        glow.intensity = 12f;
        for (int i = 0; i < 10; i++)
        {
            var p = PathPoint(Rn(0.72f, 0.98f)) + new Vector3(Rn(-2.5f, 2.5f), Rn(1f, 3.2f), Rn(-2f, 2f));
            Part("Mote", mystery, PrimitiveType.Sphere, Vector3.zero, Vector3.one * Rn(0.2f, 0.35f), m.glow).position = p;
        }

        // Mountains: misty silhouettes behind the forest, with snowy tops
        var mountains = new GameObject("Mountains").transform;
        mountains.SetParent(land);
        for (int i = 0; i < 15; i++)
        {
            bool ahead = i < 10;
            float yaw = ahead ? Rn(-65f, 65f) : Rn(100f, 260f);
            float dist = Rn(230f, 330f), w = Rn(110f, 200f), h = Rn(70f, 140f);
            var p = OnCircle(dist, yaw, 0f);
            Part("Mountain", mountains, PrimitiveType.Sphere, Vector3.zero, new Vector3(w, h * 2f, w * Rn(0.7f, 1f)), m.mountain).position = p;
            Part("Snow", mountains, PrimitiveType.Sphere, Vector3.zero, new Vector3(w * 0.32f, h * 0.45f, w * 0.3f), m.snow).position = p + Vector3.up * (h * 0.84f);
        }

        // Red butterflies near the tower and over the meadow
        var red = Unlit("ButterflyRed", new Color(0.92f, 0.12f, 0.1f));
        Swarm("Butterflies_Meadow", land, new Vector3(0f, 0f, 16f), red, 16, 8f, 1.6f, 0.3f);
        Swarm("Butterflies_Balcony", land, new Vector3(0f, RoofTop - 1f, 7f), red, 6, 3f, 1.2f, 0.22f);

        // Waypoints for the first stretch of the path, walked at the end
        var walk = new GameObject("PathWalk").transform;
        walk.SetParent(land);
        for (int i = 0; i <= 4; i++)
            MakePose("Walk_" + i, walk, PathPoint(i * 0.02f), Quaternion.identity);
        return walk;
    }

    static void Swarm(string name, Transform parent, Vector3 center, Material mat, int count, float radius, float height, float size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = center;
        var b = go.AddComponent<Butterflies>();
        b.wingMaterial = mat;
        b.count = count;
        b.radius = radius;
        b.height = height;
        b.wingSize = size;
    }

    static void ArchAt(Transform parent, Vector3 center, float span, float height, Mats m, float yaw)
    {
        var arch = new GameObject("Arch").transform;
        arch.SetParent(parent);
        arch.SetPositionAndRotation(center, Quaternion.Euler(0f, yaw, 0f));
        const float w = 1.4f;
        var l = Column("Pillar_L", arch, Vector3.zero, w, height, m.mossStone);
        l.localPosition = new Vector3(-span * 0.5f, height * 0.5f, 0f);
        var r = Column("Pillar_R", arch, Vector3.zero, w, height * 0.85f, m.stone);
        r.localPosition = new Vector3(span * 0.5f, height * 0.425f, 0f);
        var lintel = Box("Lintel", arch, Vector3.zero, new Vector3(span + w, w * 0.7f, w), m.stone);
        lintel.localPosition = new Vector3(0f, height + w * 0.2f, 0f);
        lintel.localRotation = Quaternion.Euler(0f, 0f, -4f);
        Prop("plant.fbx", arch, arch.TransformPoint(new Vector3(-span * 0.35f, height + w * 0.6f, 0f)), 0f, 2.2f);
        Prop("flowers-tall.fbx", arch, arch.TransformPoint(new Vector3(span * 0.5f, height * 0.85f, 0f)), 0f, 1.4f);
    }

    // ---------------------------------------------------------------------
    // Mascot: stand-in built from primitives
    // ---------------------------------------------------------------------

    static Transform BuildMascot(Mats m, out Transform spyglass, out Transform pocket, out Transform eye)
    {
        var root = new GameObject("Mascot").transform;
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>(MascotModelPath);
        if (asset != null)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            go.name = "Model";
            go.transform.SetParent(root, false);
            FitToHeight(go.transform, 1f);
        }
        else
        {
            BuildStandIn(m, root);
        }

        // Spyglass (brass), held at the eye during the sequence. Its long axis is local +Y.
        spyglass = new GameObject("Spyglass").transform;
        spyglass.SetParent(root, false);
        Part("Tube_Wide", spyglass, PrimitiveType.Cylinder, new Vector3(0f, 0.2f, 0f), new Vector3(0.085f, 0.09f, 0.085f), m.brass);
        Part("Tube_Narrow", spyglass, PrimitiveType.Cylinder, new Vector3(0f, 0.05f, 0f), new Vector3(0.06f, 0.08f, 0.06f), m.brass);
        Part("Ring", spyglass, PrimitiveType.Cylinder, new Vector3(0f, 0.3f, 0f), new Vector3(0.1f, 0.015f, 0.1f), m.brassDark);

        pocket = MakePose("Spyglass_Pocket", root, Vector3.zero, Quaternion.identity);
        pocket.localPosition = new Vector3(0.3f, 0.2f, 0.2f);
        pocket.localRotation = Quaternion.identity;
        eye = MakePose("Spyglass_Eye", root, Vector3.zero, Quaternion.identity);
        eye.localPosition = new Vector3(0.12f, 0.55f, 0.42f);
        eye.localRotation = Quaternion.Euler(90f, 0f, 0f); // long axis forward
        spyglass.localPosition = pocket.localPosition;
        spyglass.gameObject.SetActive(false);

        return root;
    }

    /// <summary>Round white character with a light blue hood, purple scarf, teal backpack and brown boots,
    /// built from primitives. Faces +Z, feet at y = 0, about 0.9 m tall.</summary>
    static void BuildStandIn(Mats m, Transform root)
    {
        var model = new GameObject("Model").transform;
        model.SetParent(root, false);

        Part("Body", model, PrimitiveType.Sphere, new Vector3(0f, 0.47f, 0f), new Vector3(0.8f, 0.78f, 0.78f), m.white);
        Part("Hood", model, PrimitiveType.Sphere, new Vector3(0f, 0.62f, -0.07f), new Vector3(0.86f, 0.68f, 0.8f), m.hood);
        Part("HoodTip", model, PrimitiveType.Sphere, new Vector3(0f, 0.9f, -0.22f), new Vector3(0.22f, 0.22f, 0.22f), m.hood);
        Part("Scarf", model, PrimitiveType.Cylinder, new Vector3(0f, 0.3f, 0f), new Vector3(0.82f, 0.05f, 0.82f), m.scarf);
        Part("ScarfTail", model, PrimitiveType.Cube, new Vector3(0.2f, 0.19f, 0.36f), new Vector3(0.13f, 0.24f, 0.05f), m.scarf)
            .localRotation = Quaternion.Euler(0f, 0f, 12f);
        Part("Backpack", model, PrimitiveType.Cube, new Vector3(0f, 0.45f, -0.42f), new Vector3(0.46f, 0.46f, 0.22f), m.backpack);
        Part("BackpackFlap", model, PrimitiveType.Cube, new Vector3(0f, 0.6f, -0.535f), new Vector3(0.44f, 0.18f, 0.03f), m.backpackDark);
        Part("Boot_L", model, PrimitiveType.Sphere, new Vector3(-0.16f, 0.07f, 0.06f), new Vector3(0.24f, 0.15f, 0.32f), m.boots);
        Part("Boot_R", model, PrimitiveType.Sphere, new Vector3(0.16f, 0.07f, 0.06f), new Vector3(0.24f, 0.15f, 0.32f), m.boots);
        Part("Arm_L", model, PrimitiveType.Sphere, new Vector3(-0.39f, 0.36f, 0.06f), new Vector3(0.16f, 0.2f, 0.16f), m.white);
        Part("Arm_R", model, PrimitiveType.Sphere, new Vector3(0.39f, 0.36f, 0.06f), new Vector3(0.16f, 0.2f, 0.16f), m.white);
        Part("Eye_L", model, PrimitiveType.Sphere, new Vector3(-0.12f, 0.5f, 0.37f), new Vector3(0.075f, 0.09f, 0.05f), m.eyes);
        Part("Eye_R", model, PrimitiveType.Sphere, new Vector3(0.12f, 0.5f, 0.37f), new Vector3(0.075f, 0.09f, 0.05f), m.eyes);
        Part("Cheek_L", model, PrimitiveType.Sphere, new Vector3(-0.2f, 0.42f, 0.34f), new Vector3(0.08f, 0.04f, 0.02f), m.cheeks);
        Part("Cheek_R", model, PrimitiveType.Sphere, new Vector3(0.2f, 0.42f, 0.34f), new Vector3(0.08f, 0.04f, 0.02f), m.cheeks);
        Part("Pocket", model, PrimitiveType.Cube, new Vector3(0.3f, 0.24f, 0.2f), new Vector3(0.14f, 0.12f, 0.03f), m.backpack)
            .localRotation = Quaternion.Euler(0f, 35f, 0f);
    }

    static Transform Part(string name, Transform parent, PrimitiveType type, Vector3 localPos, Vector3 localScale, Material mat)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go.transform;
    }

    /// <summary>Scales a model to the given height and moves it so its parent's pivot is at its feet.
    /// The parent must be at the origin, unrotated.</summary>
    static void FitToHeight(Transform model, float height)
    {
        model.localPosition = Vector3.zero;
        var renderers = model.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return;
        var b = renderers[0].bounds;
        foreach (var r in renderers) b.Encapsulate(r.bounds);
        float s = b.size.y > 0.0001f ? height / b.size.y : 1f;
        model.localScale = model.localScale * s;
        model.localPosition = new Vector3(-b.center.x, -b.min.y, -b.center.z) * s;
    }

    /// <summary>How far above the mattress the root must sit when lying on its back
    /// (the distance from the pivot to the back of the model). Root must be at the origin, unrotated.</summary>
    static float LyingLift(Transform root)
    {
        var model = root.Find("Model");
        if (model == null) return 0.4f;
        var renderers = model.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return 0.4f;
        var b = renderers[0].bounds;
        foreach (var r in renderers) b.Encapsulate(r.bounds);
        return Mathf.Max(0.05f, -b.min.z);
    }

    // ---------------------------------------------------------------------
    // Cameras and post-processing
    // ---------------------------------------------------------------------

    static CinemachineBrain BuildMainCamera(Transform parent)
    {
        var go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        go.transform.SetParent(parent);
        var cam = go.AddComponent<Camera>();
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 1500f;
        go.AddComponent<AudioListener>();
        cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;

        var brain = go.AddComponent<CinemachineBrain>();
        brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 2.5f);
        return brain;
    }

    static GameObject Shot(string name, Transform parent, Vector3 position, Vector3 lookAt)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.SetPositionAndRotation(position, Quaternion.LookRotation(lookAt - position));
        go.AddComponent<CinemachineCamera>();
        return go;
    }

    /// <summary>The moving shots that follow Abi's gaze over the landscape, played by a TrailerDirector.</summary>
    static TrailerDirector BuildGaze(Transform parent)
    {
        var go = new GameObject("GazeDirector");
        go.transform.SetParent(parent);
        var director = go.AddComponent<TrailerDirector>();

        var cam = new GameObject("GazeCam");
        cam.transform.SetParent(go.transform);
        cam.AddComponent<CinemachineCamera>();
        cam.SetActive(false);
        director.trailerCamera = cam;

        var shots = new GameObject("Shots").transform;
        shots.SetParent(go.transform);
        Vector3 up(float y) => Vector3.up * y;
        director.shots = new[]
        {
            // Out from the balcony, gliding down towards the forest along the path
            GazeShot(shots, "1_ToTheForest", new Vector3(0f, 17f, 13f), PathPoint(0.22f) + up(1f),
                PathPoint(0.2f) + up(8f), PathPoint(0.42f) + up(2f), 4.5f),
            // Low along the path, between the trees
            GazeShot(shots, "2_ThroughTheTrees", PathPoint(0.3f) + up(3.2f), PathPoint(0.44f) + up(2.5f),
                PathPoint(0.55f) + up(3.2f), PathPoint(0.7f) + up(2.5f), 4.5f),
            // The path vanishes into the mist, then we rise to the mountains
            GazeShot(shots, "3_TheMountains", PathPoint(0.62f) + up(4f), PathPoint(0.95f) + up(3f),
                PathPoint(0.55f) + new Vector3(0f, 32f, -14f), new Vector3(0f, 50f, 300f), 5f),
        };

        // Minimal UI: just the dip to black between shots
        var canvasGo = new GameObject("GazeUI", typeof(RectTransform));
        canvasGo.transform.SetParent(go.transform);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5; // below the Intro UI
        canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        director.canvasGroup = canvasGo.AddComponent<CanvasGroup>();
        director.canvasGroup.blocksRaycasts = false;
        director.canvasGroup.alpha = 0f;
        var dip = MakeRect("Dip", canvasGo.transform, Vector2.zero, Vector2.one);
        Fill(dip, Color.black);
        director.dip = dip.gameObject.AddComponent<CanvasGroup>();
        director.dip.alpha = 0f;
        director.dipTime = 0.3f;
        return director;
    }

    static TrailerDirector.Shot GazeShot(Transform parent, string name, Vector3 fromPos, Vector3 fromLook, Vector3 toPos, Vector3 toLook, float duration)
    {
        var root = new GameObject("Gaze_" + name).transform;
        root.SetParent(parent);
        var from = MakePose("From", root, fromPos, Quaternion.LookRotation(fromLook - fromPos));
        var to = MakePose("To", root, toPos, Quaternion.LookRotation(toLook - toPos));
        return new TrailerDirector.Shot { from = from, to = to, duration = duration, title = "" };
    }

    static void BuildVolume()
    {
        string path = OutFolder + "/IntroVolumeProfile.asset";
        AssetDatabase.DeleteAsset(path);

        var profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, path);

        var tonemap = profile.Add<Tonemapping>(true);
        tonemap.mode.Override(TonemappingMode.ACES);

        var bloom = profile.Add<Bloom>(true);
        bloom.threshold.Override(1.1f);
        bloom.intensity.Override(0.3f);
        bloom.scatter.Override(0.7f);

        var color = profile.Add<ColorAdjustments>(true);
        color.saturation.Override(8f);
        color.contrast.Override(5f);

        var white = profile.Add<WhiteBalance>(true);
        white.temperature.Override(10f);

        var vignette = profile.Add<Vignette>(true);
        vignette.intensity.Override(0.25f);
        vignette.smoothness.Override(0.5f);

        foreach (var component in profile.components)
            AssetDatabase.AddObjectToAsset(component, profile);
        EditorUtility.SetDirty(profile);

        var volume = new GameObject("Post Processing").AddComponent<Volume>();
        volume.isGlobal = true;
        volume.sharedProfile = profile;
    }

    // ---------------------------------------------------------------------
    // UI: visual novel dialogue box, spyglass overlay, fade, title
    // ---------------------------------------------------------------------

    static void BuildUI(IntroSequence seq)
    {
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);

        var canvasGo = new GameObject("IntroUI", typeof(RectTransform));
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Spyglass view: round hole in the middle, black bars on the sides
        var spy = MakeRect("SpyglassView", canvasGo.transform, Vector2.zero, Vector2.one);
        seq.spyglassOverlay = spy.gameObject.AddComponent<CanvasGroup>();
        seq.spyglassOverlay.blocksRaycasts = false;
        var circle = MakeRect("Lens", spy, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        circle.sizeDelta = new Vector2(1080f, 1080f);
        var lens = circle.gameObject.AddComponent<Image>();
        lens.raycastTarget = false; // its mask is generated at runtime by IntroSequence
        seq.spyglassLens = lens;
        seq.spyglassOverlay.alpha = 0f;
        Fill(MakeRect("BarLeft", spy, new Vector2(0f, 0f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(-539f, 0f)), Color.black);
        Fill(MakeRect("BarRight", spy, new Vector2(0.5f, 0f), new Vector2(1f, 1f), new Vector2(539f, 0f), Vector2.zero), Color.black);

        // Visual novel dialogue box
        var box = MakeRect("DialogueBox", canvasGo.transform, new Vector2(0.1f, 0.04f), new Vector2(0.9f, 0.26f));
        Fill(box, new Color(0.11f, 0.09f, 0.08f, 0.88f));
        seq.dialogueGroup = box.gameObject.AddComponent<CanvasGroup>();
        Fill(MakeRect("TopLine", box, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -4f), Vector2.zero), new Color(0.93f, 0.74f, 0.4f));

        var speaker = MakeRect("NameTag", box, new Vector2(0f, 1f), new Vector2(0f, 1f));
        speaker.pivot = new Vector2(0f, 0f);
        speaker.sizeDelta = new Vector2(380f, 60f);
        speaker.anchoredPosition = new Vector2(30f, -6f);
        Fill(speaker, new Color(0.93f, 0.74f, 0.4f));
        seq.speakerPanel = speaker.gameObject;
        seq.speakerText = Label(MakeRect("Name", speaker, Vector2.zero, Vector2.one, new Vector2(20f, 0f), new Vector2(-20f, 0f)),
            "", 34f, TextAlignmentOptions.Left, new Color(0.16f, 0.11f, 0.06f), font);
        seq.speakerText.fontStyle = FontStyles.Bold;

        seq.bodyText = Label(MakeRect("Body", box, Vector2.zero, Vector2.one, new Vector2(48f, 40f), new Vector2(-48f, -36f)),
            "", 44f, TextAlignmentOptions.TopLeft, new Color(0.98f, 0.96f, 0.9f), font);

        seq.hintText = Label(MakeRect("Hint", box, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-420f, 12f), new Vector2(-28f, 56f)),
            "Space / Click  >", 26f, TextAlignmentOptions.BottomRight, new Color(0.93f, 0.74f, 0.4f), font);

        // Narration captions: storybook text near the bottom, soft shadow, no box
        var caption = MakeRect("Caption", canvasGo.transform, new Vector2(0.1f, 0.08f), new Vector2(0.9f, 0.22f));
        seq.captionGroup = caption.gameObject.AddComponent<CanvasGroup>();
        seq.captionGroup.blocksRaycasts = false;
        seq.captionGroup.alpha = 0f;
        seq.captionShadow = Label(MakeRect("Shadow", caption, Vector2.zero, Vector2.one, new Vector2(3f, -3f), new Vector2(3f, -3f)),
            "", 46f, TextAlignmentOptions.Center, new Color(0f, 0f, 0f, 0.65f), font);
        seq.captionText = Label(MakeRect("Text", caption, Vector2.zero, Vector2.one),
            "", 46f, TextAlignmentOptions.Center, new Color(0.98f, 0.95f, 0.86f), font);

        // Fade to/from black
        var fade = MakeRect("Fade", canvasGo.transform, Vector2.zero, Vector2.one);
        Fill(fade, Color.black);
        seq.fade = fade.gameObject.AddComponent<CanvasGroup>();
        seq.fade.blocksRaycasts = false;

        // Title card (on top of the fade)
        var title = MakeRect("Title", canvasGo.transform, Vector2.zero, Vector2.one);
        seq.titleGroup = title.gameObject.AddComponent<CanvasGroup>();
        seq.titleGroup.alpha = 0f;

        // Closing line, in two parts, then the logo
        var q1 = MakeRect("Quote_1", title, new Vector2(0.08f, 0.53f), new Vector2(0.92f, 0.66f));
        seq.quoteLine1 = q1.gameObject.AddComponent<CanvasGroup>();
        Label(q1, "Beyond the mist, a world is waiting to be discovered.", 56f, TextAlignmentOptions.Center, new Color(0.96f, 0.93f, 0.85f), font);
        var q2 = MakeRect("Quote_2", title, new Vector2(0.08f, 0.38f), new Vector2(0.92f, 0.5f));
        seq.quoteLine2 = q2.gameObject.AddComponent<CanvasGroup>();
        Label(q2, "Every journey begins with a single step.", 50f, TextAlignmentOptions.Center, new Color(0.93f, 0.8f, 0.55f), font);
        var logo = MakeRect("Logo", title, new Vector2(0f, 0.42f), new Vector2(1f, 0.62f));
        seq.logoGroup = logo.gameObject.AddComponent<CanvasGroup>();
        var logoText = Label(logo, "ABI.change", 140f, TextAlignmentOptions.Center, new Color(0.95f, 0.85f, 0.6f), font);
        logoText.fontStyle = FontStyles.Bold;
        seq.quoteLine1.alpha = 0f;
        seq.quoteLine2.alpha = 0f;
        seq.logoGroup.alpha = 0f;
    }

    static void Fill(RectTransform rt, Color color)
    {
        var img = rt.gameObject.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
    }

    static RectTransform MakeRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
    {
        return MakeRect(name, parent, anchorMin, anchorMax, Vector2.zero, Vector2.zero);
    }

    static RectTransform MakeRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
        return rt;
    }

    static TextMeshProUGUI Label(RectTransform rt, string text, float size, TextAlignmentOptions align, Color color, TMP_FontAsset font)
    {
        var tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.alignment = align;
        tmp.color = color;
        tmp.raycastTarget = false;
        return tmp;
    }

    // ---------------------------------------------------------------------
    // Materials and geometry helpers
    // ---------------------------------------------------------------------

    class Mats
    {
        public readonly Material stone = Lit("Stone", new Color(0.66f, 0.62f, 0.55f));
        public readonly Material stoneLight = Lit("StoneLight", new Color(0.78f, 0.74f, 0.66f));
        public readonly Material stoneDark = Lit("StoneDark", new Color(0.42f, 0.38f, 0.33f));
        public readonly Material mossStone = Lit("MossStone", new Color(0.47f, 0.53f, 0.36f));
        public readonly Material moss = Lit("Moss", new Color(0.32f, 0.5f, 0.22f));
        public readonly Material leaf = Lit("Leaf", new Color(0.26f, 0.48f, 0.2f));
        public readonly Material wood = Lit("Wood", new Color(0.55f, 0.36f, 0.22f));
        public readonly Material woodDark = Lit("WoodDark", new Color(0.36f, 0.24f, 0.16f));
        public readonly Material mattress = Lit("Mattress", new Color(0.93f, 0.91f, 0.86f));
        public readonly Material blanket = Lit("Blanket", new Color(0.78f, 0.45f, 0.35f));
        public readonly Material rug = Lit("Rug", new Color(0.62f, 0.32f, 0.28f));
        public readonly Material grass = Lit("Grass", new Color(0.33f, 0.55f, 0.24f));
        public readonly Material grassLight = Lit("GrassLight", new Color(0.46f, 0.66f, 0.3f));
        public readonly Material water = Lit("Water", new Color(0.3f, 0.55f, 0.62f), 0.85f);
        public readonly Material dirt = Lit("Dirt", new Color(0.56f, 0.45f, 0.32f));
        public readonly Material chalk = Lit("Chalk", new Color(0.92f, 0.9f, 0.84f));
        public readonly Material dark = Lit("Dark", new Color(0.05f, 0.04f, 0.04f));
        public readonly Material mountain = Lit("Mountain", new Color(0.47f, 0.52f, 0.58f));
        public readonly Material snow = Lit("Snow", new Color(0.93f, 0.95f, 0.97f), 0.3f);
        public readonly Material glow = Unlit("Glow", new Color(1.6f, 3f, 3f)); // HDR, so bloom picks it up

        // Mascot
        public readonly Material white = Lit("MascotWhite", new Color(0.97f, 0.96f, 0.94f), 0.3f);
        public readonly Material hood = Lit("MascotHood", new Color(0.62f, 0.82f, 0.96f), 0.2f);
        public readonly Material scarf = Lit("MascotScarf", new Color(0.56f, 0.34f, 0.76f));
        public readonly Material backpack = Lit("MascotBackpack", new Color(0.13f, 0.6f, 0.57f));
        public readonly Material backpackDark = Lit("MascotBackpackDark", new Color(0.08f, 0.44f, 0.42f));
        public readonly Material boots = Lit("MascotBoots", new Color(0.46f, 0.29f, 0.16f));
        public readonly Material eyes = Lit("MascotEyes", new Color(0.06f, 0.06f, 0.08f), 0.8f);
        public readonly Material cheeks = Lit("MascotCheeks", new Color(0.96f, 0.6f, 0.64f));
        public readonly Material brass = Lit("Brass", new Color(0.82f, 0.62f, 0.3f), 0.6f, 0.9f);
        public readonly Material brassDark = Lit("BrassDark", new Color(0.55f, 0.4f, 0.2f), 0.5f, 0.9f);
    }

    static Material Lit(string name, Color color, float smoothness = 0.12f, float metallic = 0f)
    {
        string path = OutFolder + "/M_Intro_" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Smoothness", smoothness);
        mat.SetFloat("_Metallic", metallic);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material Unlit(string name, Color color)
    {
        string path = OutFolder + "/M_Intro_" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Cull", 0f); // wings are visible from both sides
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material SaveMaterial(Material mat, string name)
    {
        string path = OutFolder + "/M_Intro_" + name + ".mat";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    static Transform Box(string name, Transform parent, Vector3 position, Vector3 size, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = position;
        go.transform.localScale = size;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go.transform;
    }

    static Transform BoxLocal(string name, Transform parent, Vector3 localPosition, Vector3 size, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;
        go.transform.localScale = size;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go.transform;
    }

    /// <summary>Flat cylinder. halfHeight is half its thickness.</summary>
    static Transform Disc(string name, Transform parent, Vector3 center, float diameter, float halfHeight, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = center;
        go.transform.localScale = new Vector3(diameter, halfHeight, diameter);
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go.transform;
    }

    static Transform Column(string name, Transform parent, Vector3 basePosition, float width, float height, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = basePosition + Vector3.up * height * 0.5f;
        go.transform.localScale = new Vector3(width, height * 0.5f, width);
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go.transform;
    }

    static void Prop(string file, Transform parent, Vector3 position, float yaw, float scale)
    {
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>(KitPath + file);
        if (asset == null)
        {
            Debug.LogWarning("[ABI] Missing model " + KitPath + file);
            return;
        }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
        go.transform.SetParent(parent);
        go.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
        go.transform.localScale = go.transform.localScale * scale;
    }

    static Transform MakePose(string name, Transform parent, Vector3 position, Quaternion rotation)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.SetPositionAndRotation(position, rotation);
        return go.transform;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    static void AddToBuildSettings(string path)
    {
        var scenes = EditorBuildSettings.scenes.ToList();
        if (scenes.Any(s => s.path == path)) return;
        scenes.Add(new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
