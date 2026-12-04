// WinterLevelBuilder.cs  —  livello "Frostlight Village"
// Mettilo in:  Assets/Editor/WinterLevelBuilder.cs   (accanto agli altri builder)
// Menu:        Tools > Build Winter Level (Frostlight Village)
//
// Un villaggio d'inverno di notte: altipiani innevati con i ghiaccioli, un fiume blu con il
// ponte ad arco bianco e azzurro, casette con le finestre accese e il fumo dai camini,
// l'albero di Natale in piazza, un boschetto di lanterne appese, un lago ghiacciato con la
// capanna da pesca, il faro in cima (traguardo), montagne innevate, aurora boreale e neve che cade.
// Gli stessi pezzi Kenney degli altri livelli (piattaforme, mattoni, monete, bandiera, erba),
// ricolorati con la palette invernale. Niente treno.
// Se cadi finisci sulla neve: ci sono scalinate per risalire sugli altipiani.
// Se un modello Kenney manca compare un segnaposto rosa "MISSING_<nome>".

using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class WinterLevelBuilder
{
    // ---------------------------------------------------------------- settings
    const string ModelsFolder = "Assets/Art/Platform/Models";
    const string MaterialsFolder = "Assets/Art/Platform/Materials/Winter";
    const string RootName = "Frostlight Village Level";
    static readonly string[] OtherLevelNames = { "Solarpunk Level", "Valley of Falls Level", "Sakura Shrine Level" };
    const float LevelScale = 2f;                        // pezzi Kenney piccoli, Character alto 2 m
    const string GroundObjectName = "Grass Block";      // la neve viene messa 5 cm sopra questo pavimento
    const bool AlignToCamera = true;                    // percorso nella direzione della camera, spawn sotto il personaggio
    const float LevelYaw = -90f;                        // usato solo se AlignToCamera = false
    const string CharacterObjectName = "Platform Character";
    const float LevelHeight = 0.65f;                    // usato solo se il Grass Block non c'e'
    const bool RecolorKenney = true;                    // ricolora i pezzi Kenney con la palette invernale
    const bool ApplyLighting = true;                    // luce di luna, ambiente blu notte, nebbia
    const bool NightSky = true;                         // cielo notturno con stelle, luna e aurora (Assets/Art/Sky/Frostlight Sky.mat)
    const bool WarmLights = true;                       // luci calde in lampioni, case, faro, lanterne
    const bool Snowfall = true;                         // particelle di neve che cade
    const bool NorthernLights = true;                   // aurora boreale e stelle sullo sfondo

    // ---------------------------------------------------------------- palette
    // dalle tue reference: neve azzurrina, fiume blu, finestre calde, case nordiche, aurora verde
    static readonly Color32 Snow = new Color32(236, 241, 252, 255);
    static readonly Color32 SnowShade = new Color32(204, 214, 238, 255);
    static readonly Color32 Frost = new Color32(186, 218, 246, 255);
    static readonly Color32 Ice = new Color32(156, 204, 238, 255);
    static readonly Color32 River = new Color32(34, 124, 206, 255);
    static readonly Color32 RiverDeep = new Color32(22, 72, 140, 255);
    static readonly Color32[] Stones = { new Color32(98, 104, 136, 255), new Color32(84, 90, 120, 255), new Color32(112, 118, 150, 255) };
    static readonly Color32 StoneWarm = new Color32(132, 102, 92, 255);   // basamento delle case
    static readonly Color32 Brick = new Color32(150, 74, 62, 255);
    static readonly Color32 Wood = new Color32(132, 90, 64, 255);
    static readonly Color32 WoodDark = new Color32(86, 58, 46, 255);
    static readonly Color32 Bark = new Color32(58, 52, 70, 255);
    static readonly Color32 PineDark = new Color32(34, 70, 82, 255);
    static readonly Color32 PineMid = new Color32(48, 94, 98, 255);
    static readonly Color32 DirtPath = new Color32(148, 104, 78, 255);        // sentieri di terra battuta
    static readonly Color32 Straw = new Color32(204, 166, 98, 255);       // erba secca dorata
    static readonly Color32 Trim = new Color32(42, 112, 196, 255);        // bordi blu dei tetti e del ponte
    static readonly Color32 WallWhite = new Color32(232, 234, 244, 255);
    static readonly Color32[] Nordic =
    {
        new Color32(214, 160, 64, 255),  // senape
        new Color32(170, 58, 52, 255),   // rosso
        new Color32(70, 104, 150, 255),  // blu
        new Color32(72, 122, 94, 255),   // verde
        WallWhite,
    };
    static readonly Color32 Red = new Color32(190, 62, 54, 255);
    static readonly Color32 RedDark = new Color32(130, 40, 40, 255);
    static readonly Color32 Gold = new Color32(240, 196, 96, 255);
    static readonly Color32 Black = new Color32(34, 34, 46, 255);
    static readonly Color32 Mountain = new Color32(62, 72, 112, 255);
    static readonly Color32 WindowWarm = new Color32(255, 204, 120, 255);
    static readonly Color32 LanternWarm = new Color32(255, 176, 96, 255);
    static readonly Color32 Carrot = new Color32(236, 120, 40, 255);

    const float GroundY = -0.55f;   // superficie della neve (coordinate interne al livello)

    // Altipiani innevati: centro (x, z), dimensioni (x, z), altezza della cima
    struct Plateau
    {
        public float x, z, sx, sz, top;
        public Plateau(float x, float z, float sx, float sz, float top) { this.x = x; this.z = z; this.sx = sx; this.sz = sz; this.top = top; }
    }
    static readonly Plateau[] Plateaus =
    {
        new Plateau(0f, 0f, 5f, 5f, 0.5f),          // 0 partenza (pupazzo di neve, cartello)
        new Plateau(7f, -1.5f, 4.5f, 4f, 1.2f),     // 1 prima casetta
        new Plateau(13.5f, 1.5f, 5f, 4.5f, 2.0f),   // 2 piazza con l'albero di Natale
        new Plateau(21f, -0.5f, 5.5f, 6f, 3.2f),    // 3 faro (traguardo)
        new Plateau(5f, 7.5f, 4.5f, 4f, 2.2f),      // 4 boschetto delle lanterne
        new Plateau(14f, 7.6f, 3.6f, 3.2f, 1.0f),   // 5 isoletta della capanna da pesca
    };

    // Il fiume (x, z): passa sotto il ponte ad arco tra la partenza e la prima casetta
    static readonly Vector2[] RiverPath =
    {
        new Vector2(0.5f, 17f), new Vector2(0.8f, 9f), new Vector2(1.2f, 5f), new Vector2(3.4f, 3f),
        new Vector2(3.6f, 0.5f), new Vector2(3.6f, -3.5f), new Vector2(5.2f, -5.6f), new Vector2(9f, -6.4f),
        new Vector2(14f, -6f), new Vector2(19f, -7f), new Vector2(26f, -6.6f), new Vector2(33f, -8f),
    };
    const float RiverWidth = 1.7f;
    static readonly Vector2 LakeCenter = new Vector2(15f, 10f);
    static readonly Vector2 LakeRadius = new Vector2(5.5f, 3f);

    // ---------------------------------------------------------------- state
    static Dictionary<string, GameObject> models;
    static Dictionary<string, Material> materials;
    static Dictionary<string, Material> winterMaterials;
    static Dictionary<string, Texture2D> winterTextures;
    static System.Random rng;
    static Transform root;
    static Transform spawnPoint;
    static Material windowMat, lanternMat, riverMat, iceMat, smokeMat;

    [MenuItem("Tools/Build Winter Level (Frostlight Village)")]
    public static void Build()
    {
        if (!AssetDatabase.IsValidFolder(ModelsFolder))
        {
            EditorUtility.DisplayDialog("Frostlight Village", "Cartella non trovata:\n" + ModelsFolder +
                "\n\nControlla il percorso in cima allo script (ModelsFolder).", "OK");
            return;
        }
        var existing = GameObject.Find(RootName);
        if (existing != null)
        {
            if (!EditorUtility.DisplayDialog("Frostlight Village",
                    "Nella scena c'e' gia' \"" + RootName + "\". Vuoi sostituirlo?", "Sostituisci", "Annulla"))
                return;
            Undo.DestroyObjectImmediate(existing);
        }
        foreach (var otherName in OtherLevelNames)
        {
            var other = GameObject.Find(otherName);
            if (other != null && EditorUtility.DisplayDialog("Frostlight Village",
                    "Nella scena c'e' anche \"" + otherName + "\": i livelli finirebbero uno sopra l'altro.\n" +
                    "Lo disattivo? Puoi riattivarlo quando vuoi dalla spunta nell'Inspector.", "Disattiva", "Lascia attivo"))
            {
                Undo.RecordObject(other, "Hide " + otherName);
                other.SetActive(false);
            }
        }

        LoadModels();
        materials = new Dictionary<string, Material>();
        winterMaterials = new Dictionary<string, Material>();
        winterTextures = new Dictionary<string, Texture2D>();
        meshes = new Dictionary<string, Mesh>();
        rng = new System.Random(47);
        windowMat = MatEmissive(WindowWarm, new Color(1.7f, 0.95f, 0.38f), 0.3f);
        lanternMat = MatEmissive(LanternWarm, new Color(1.8f, 0.8f, 0.3f), 0.3f);
        riverMat = MatEmissive(River, new Color(0.02f, 0.12f, 0.3f), 0.85f);
        iceMat = Mat(Ice, 0.92f);
        smokeMat = MatTransparent("Smoke", new Color(0.62f, 0.68f, 0.84f, 0.45f));

        var rootGo = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(rootGo, "Build Frostlight Village");
        root = rootGo.transform;

        BuildLevel();
        root.localScale = Vector3.one * LevelScale;
        PlaceLevel(ComputeLevelHeight());
        if (ApplyLighting) SetupLighting();

        EditorSceneManager.MarkSceneDirty(rootGo.scene);
        Selection.activeGameObject = rootGo;
        AssetDatabase.SaveAssets();
        Debug.Log("[Winter] Livello Frostlight Village creato.");
    }

    // ================================================================= LEVEL
    static void BuildLevel()
    {
        Transform ground = Group("Snow Field"), backdrop = Group("Backdrop"), plat = Group("Plateaus"),
                  paths = Group("Stairs & Bridges"), plats = Group("Platforms"), coins = Group("Coins"),
                  nature = Group("Nature"), village = Group("Village"), lights = Group("Lamps & Lanterns"),
                  gameplay = Group("Gameplay");

        // --- campo di neve (ci si cammina) + fiume + lago ghiacciato
        // grande quanto basta a coprire tutto il prato del template (Grass Block, ~208 m)
        Prim(PrimitiveType.Cube, ground, "Snow Field", new Vector3(12f, GroundY - 0.25f, 3f), new Vector3(140f, 0.5f, 140f), Snow, true);
        BuildRiver(ground);
        PrimM(PrimitiveType.Cylinder, ground, "Frozen Lake", new Vector3(LakeCenter.x, GroundY + 0.006f, LakeCenter.y),
              new Vector3(LakeRadius.x * 2f, 0.006f, LakeRadius.y * 2f), iceMat);
        for (int k = 0; k < 7; k++)   // segni dei pattini sul ghiaccio
            Prim(PrimitiveType.Cube, ground, "Skate Mark", new Vector3(LakeCenter.x + Rand(-3.5f, 3.5f), GroundY + 0.014f, LakeCenter.y + Rand(-1.8f, 1.8f)),
                 new Vector3(Rand(1.2f, 2.6f), 0.004f, 0.03f), Snow, false, new Vector3(0f, Rand(-30f, 30f), 0f));
        for (int k = 0; k < 26; k++)  // neve ammucchiata sulla riva del lago
        {
            float a = k / 26f * Mathf.PI * 2f;
            var p = new Vector3(LakeCenter.x + Mathf.Cos(a) * LakeRadius.x, GroundY, LakeCenter.y + Mathf.Sin(a) * LakeRadius.y);
            MeshObj(Ico(), ground, "Snow Bank", p, new Vector3(Rand(0.8f, 1.4f), Rand(0.25f, 0.45f), Rand(0.8f, 1.4f)), rng.NextDouble() < 0.7 ? Snow : SnowShade);
        }
        IceHole(ground, new Vector3(17f, GroundY, 9.4f));

        // --- montagne innevate e aurora sullo sfondo (in fondo al percorso, oltre il faro)
        MountainPeak(backdrop, new Vector3(38f, GroundY, -6f), 7f, 10f);
        MountainPeak(backdrop, new Vector3(41f, GroundY, 4f), 9f, 14f);
        MountainPeak(backdrop, new Vector3(37f, GroundY, 13.5f), 6f, 8.5f);
        MountainPeak(backdrop, new Vector3(44f, GroundY, -15f), 7.5f, 11f);
        if (NorthernLights) { Aurora(backdrop); Stars(backdrop); }

        // --- altipiani
        foreach (var p in Plateaus) BuildPlateau(plat, p);

        // --- percorso: ponte ad arco, piattaforma, scalinate con i lampioni, pontile
        ArchedBridge(paths, new Vector3(2.4f, 0.5f, -0.8f), new Vector3(4.75f, 1.2f, -0.8f), 0.32f);           // P0 -> P1 sopra il fiume
        Kenney(new[] { "platform" }, plats, new Vector3(10.1f, 1.05f, 0f), recolor: 1);                          // P1 -> P2
        var stairsFaro = StoneStairs(paths, new Vector3(16f, 2.0f, 0.4f), new Vector3(18.25f, 3.2f, 0.4f), 1.5f, 2); // P2 -> P3 (faro)
        StoneStairs(paths, new Vector3(5.6f, 1.2f, 0.5f), new Vector3(5.6f, 2.2f, 5.5f), 1.3f, 1);             // P1 -> P4 (lanterne)
        WoodBridge(paths, new Vector3(14f, 2.0f, 3.75f), new Vector3(14f, 1.0f, 6f), 1.1f);                    // P2 -> P5 (pontile)

        // --- scalinate per risalire dalla neve
        var stairsStart = StoneStairs(paths, new Vector3(0f, GroundY, -4.4f), new Vector3(0f, 0.5f, -2.5f), 1.5f, 0);        // -> partenza
        var stairsPiazza = StoneStairs(paths, new Vector3(13.5f, GroundY, -4.6f), new Vector3(13.5f, 2.0f, -0.75f), 1.5f, 0); // -> piazza
        StoneStairs(paths, new Vector3(28.6f, GroundY, 0.2f), new Vector3(23.75f, 3.2f, 0.2f), 1.6f, 2);      // -> faro (dal retro)
        Kenney(new[] { "brick" }, plats, new Vector3(11.5f, GroundY, 7.8f), recolor: 1);                       // -> capanna da pesca
        Kenney(new[] { "brick" }, plats, new Vector3(11.5f, GroundY, 8.8f), recolor: 1);

        // --- sentieri di terra battuta sugli altipiani
        PathStrip(paths, new Vector2(-1f, 0.6f), new Vector2(2.4f, -0.8f), 0.5f);
        PathStrip(paths, new Vector2(4.75f, -0.8f), new Vector2(9.25f, 0f), 1.2f);
        PathStrip(paths, new Vector2(5.6f, -0.6f), new Vector2(5.6f, 0.5f), 1.2f);
        PathStrip(paths, new Vector2(11f, 0f), new Vector2(16f, 0.4f), 2.0f);
        PathStrip(paths, new Vector2(14f, 0.4f), new Vector2(14f, 3.75f), 2.0f);
        var pathFaro = PathStrip(paths, new Vector2(18.25f, 0.4f), new Vector2(22.4f, 0.8f), 3.2f);
        PathStrip(paths, new Vector2(21.6f, 0.6f), new Vector2(22.2f, -1.4f), 3.2f);

        // --- ritocchi fatti a mano nella scena (dic 2026), riportati qui per non perderli ricostruendo.
        // Si applicano dopo la costruzione, cosi' la sequenza casuale (rng) del resto del livello non cambia.
        SetY(StairStep(stairsFaro, 7), 0.41f);                     // ultimo gradino verso il faro
        var snowFaro = StairSnow(stairsFaro, 7);                   // neve sull'ultimo gradino: centrata e larga quanto il gradino
        snowFaro.localPosition = new Vector3(0.034f, snowFaro.localPosition.y, snowFaro.localPosition.z);
        snowFaro.localScale = new Vector3(1f, snowFaro.localScale.y, snowFaro.localScale.z);
        SetY(StairStep(stairsStart, 5), 0.3251f);
        SetY(StairStep(stairsPiazza, 12), 1.0749f);
        SetY(StairSnow(stairsPiazza, 12), 2.5651f);
        SetY(pathFaro, 3.2061f);

        // --- spawn + traguardo
        var spawn = new GameObject("PlayerSpawn").transform;
        spawn.SetParent(gameplay, false);
        spawn.localPosition = new Vector3(-1f, 0.6f, 0.6f);
        spawnPoint = spawn;
        var flag = Kenney(new[] { "flag" }, gameplay, new Vector3(22.8f, 3.2f, 1.4f), -30f, 1.2f, collider: false);
        SolarpunkLevelBuilder.FlagGoal(flag);   // toccando la bandiera si accende lo switch "Good" -> livello vinto
        DoubleSidedFlag(flag);                  // il telo del modello Kenney si vede da un lato solo: cosi' da tutti e due

        // --- monete (10)
        Vector3[] coinPos =
        {
            new Vector3(1.2f, .5f, -1.4f),     // 01 partenza, vicino al pupazzo di neve
            new Vector3(3.55f, 1.2f, -.8f),    // 02 in cima al ponte ad arco
            new Vector3(8.6f, 1.2f, .1f),      // 03 davanti alla prima casetta
            new Vector3(10.1f, 1.6f, 0f),      // 04 sulla piattaforma
            new Vector3(12.2f, 2f, .3f),       // 05 piazza, accanto all'albero di Natale
            new Vector3(17.1f, 2.65f, .4f),    // 06 a meta' della scalinata del faro
            new Vector3(5f, 2.2f, 8.2f),       // 07 boschetto delle lanterne
            new Vector3(15f, 1f, 6.8f),        // 08 capanna da pesca
            new Vector3(17f, -.5f, 10.6f),     // 09 sul lago ghiacciato, accanto al buco
            new Vector3(19.6f, 3.2f, -2.6f),   // 10 dietro il faro
        };
        var coinType = System.Type.GetType("Coin, Assembly-CSharp");
        if (coinType == null)
            Debug.LogWarning("[Winter] Script 'Coin' non trovato: le monete non saranno raccoglibili. Metti Coin.cs e CoinCounter.cs in Assets/Scripts.");
        for (int i = 0; i < coinPos.Length; i++)
        {
            var coin = Kenney(new[] { "coin", "coin-gold" }, coins, coinPos[i], 30f, 1f, collider: false);
            if (coin != null) coin.name = $"Coin {i + 1:00}";
            if (coinType != null && coin != null) coin.AddComponent(coinType);
        }
        var counterType = System.Type.GetType("CoinCounter, Assembly-CSharp");
        if (counterType != null)
        {
            var counter = new GameObject("CoinCounter");
            counter.transform.SetParent(gameplay, false);
            counter.AddComponent(counterType);
        }

        // --- villaggio: casette sugli altipiani e sulla neve
        Cottage(village, new Vector3(7.7f, 1.2f, -2.5f), 0f, WallWhite, 0.9f);           // P1
        Cottage(village, new Vector3(12.2f, 2.0f, 3.0f), 180f, Nordic[0], 0.85f);       // P2 senape
        Cottage(village, new Vector3(20.4f, 3.2f, 1.5f), 180f, Nordic[1], 0.9f);        // P3 rossa
        Cottage(village, new Vector3(14.9f, 1.0f, 8.3f), 180f, Nordic[2], 0.6f);        // P5 capanna da pesca
        Cottage(village, new Vector3(-5f, GroundY, 5f), 90f, Nordic[2], 1f);
        Cottage(village, new Vector3(-5.5f, GroundY, -5f), 30f, Nordic[3], 1f);
        Cottage(village, new Vector3(9.5f, GroundY, -9.8f), 0f, WallWhite, 1f);
        Cottage(village, new Vector3(1.5f, GroundY, -8.6f), -20f, Nordic[1], 0.95f);
        Cottage(village, new Vector3(26f, GroundY, 6f), 180f, Nordic[0], 1f);
        Cottage(village, new Vector3(26.5f, GroundY, -10.2f), 0f, WallWhite, 1f);
        Lighthouse(village, new Vector3(22.4f, 3.2f, -2.2f));
        ChristmasTree(village, new Vector3(14.4f, 2.0f, 1.9f), 1f);
        Snowman(village, new Vector3(1.0f, 0.5f, 1.4f), -60f);
        Signpost(village, new Vector3(0.6f, 0.5f, -2.1f), 90f);
        Bench(village, new Vector3(-1.4f, 0.5f, -1.6f), 0f);
        Bench(village, new Vector3(5f, 2.2f, 9.2f), 180f);
        Boat(village, new Vector3(12.6f, GroundY, 11.2f), 70f, Red);
        Boat(village, new Vector3(18.6f, GroundY, 11.6f), -40f, Nordic[2]);
        Fence(village, new Vector3(-2.3f, 0.5f, -2.3f), new Vector3(-2.3f, 0.5f, 2.3f));

        // --- lampioni (stile via acciottolata) e lanterne appese
        Vector3[] lamps =
        {
            new Vector3(2.1f, .5f, .2f), new Vector3(2.1f, .5f, -1.9f), new Vector3(-1.6f, .5f, 2f), new Vector3(9f, 1.2f, -1f), new Vector3(11.4f, 2f, -.4f),
            new Vector3(15.7f, 2f, -.4f), new Vector3(18.8f, 3.2f, -.6f), new Vector3(18.8f, 3.2f, 1.5f), new Vector3(13.2f, 1f, 6.4f),
            new Vector3(-3f, GroundY, 3f), new Vector3(8f, GroundY, -8.2f), new Vector3(25f, GroundY, 3.6f),
        };
        foreach (var p in lamps) LampPost(lights, p);
        StringLights(lights, new Vector3(14.4f, 4.4f, 1.9f), new Vector3(11.4f, 3.35f, -.4f), 0.35f, 9);
        StringLights(lights, new Vector3(14.4f, 4.4f, 1.9f), new Vector3(15.7f, 3.35f, -.4f), 0.35f, 9);
        StringLights(lights, new Vector3(2.1f, 2.0f, .2f), new Vector3(-1.6f, 2.0f, 2f), 0.3f, 10);
        LanternGrove(lights);

        // --- pini innevati
        Vector3[] pinesOnTop = { new Vector3(-1.8f, .5f, -.4f), new Vector3(5.6f, 1.2f, -3.0f), new Vector3(23.3f, 3.2f, 2.3f), new Vector3(11.6f, 2f, 1.2f) };
        foreach (var p in pinesOnTop) SnowPine(nature, p, Rand(0.7f, 0.95f));
        for (int k = 0, guard = 0; k < 48 && guard < 2000; guard++)
        {
            float x = Rand(-10f, 31f), z = Rand(-12f, 17f);
            if (!FreeGround(x, z, 0.9f)) continue;
            SnowPine(nature, new Vector3(x, GroundY, z), Rand(0.8f, 1.5f));
            k++;
        }
        for (int k = 0; k < 24; k++)   // ciuffi d'erba Kenney: erba secca dorata che spunta dalla neve
        {
            var p = Plateaus[rng.Next(Plateaus.Length)];
            KenneyOptional(new[] { rng.NextDouble() < 0.5 ? "grass" : "grass-small" }, nature,
                new Vector3(p.x + Rand(-p.sx / 2f + 0.4f, p.sx / 2f - 0.4f), p.top, p.z + Rand(-p.sz / 2f + 0.4f, p.sz / 2f - 0.4f)), Rand(0f, 360f), 1f, false, 2);
        }
        if (Snowfall) SnowParticles(gameplay);
    }

    // ================================================================= GROUND
    static void BuildRiver(Transform parent)
    {
        var g = Group("River", parent);
        for (int i = 0; i < RiverPath.Length; i++)
        {
            var a = RiverPath[i];
            PrimM(PrimitiveType.Cylinder, g, "River Bend", new Vector3(a.x, GroundY + 0.004f, a.y), new Vector3(RiverWidth, 0.004f, RiverWidth), riverMat);
            if (i == RiverPath.Length - 1) continue;
            var b = RiverPath[i + 1];
            var d = b - a;
            float yaw = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
            var mid = (a + b) / 2f;
            PrimM(PrimitiveType.Cube, g, "River", new Vector3(mid.x, GroundY + 0.004f, mid.y), new Vector3(RiverWidth, 0.008f, d.magnitude), riverMat, false, new Vector3(0f, yaw, 0f));
            // lastre di ghiaccio galleggianti e neve sulle sponde
            int floes = Mathf.CeilToInt(d.magnitude / 1.6f);
            for (int k = 0; k < floes; k++)
            {
                float f = (k + Rand(0.1f, 0.9f)) / floes;
                var p = Vector2.Lerp(a, b, f);
                var side = new Vector2(d.y, -d.x).normalized;
                if (rng.NextDouble() < 0.6)
                {
                    var q = p + side * Rand(-0.45f, 0.45f);
                    Prim(PrimitiveType.Cube, g, "Ice Floe", new Vector3(q.x, GroundY + 0.02f, q.y), new Vector3(Rand(0.2f, 0.45f), 0.03f, Rand(0.15f, 0.35f)), Snow, false, new Vector3(0f, Rand(0f, 180f), 0f));
                }
                float s = rng.NextDouble() < 0.5 ? -1f : 1f;
                var bank = p + side * s * (RiverWidth / 2f + 0.1f);
                if (FreePlateau(bank.x, bank.y, 0.2f))
                    MeshObj(Ico(), g, "Snow Bank", new Vector3(bank.x, GroundY, bank.y), new Vector3(Rand(0.5f, 0.9f), Rand(0.18f, 0.3f), Rand(0.5f, 0.9f)), Snow);
            }
        }
    }

    static void IceHole(Transform parent, Vector3 pos)
    {
        var t = Prop(parent, "Ice Fishing Hole", pos, 0f);
        Prim(PrimitiveType.Cylinder, t, "Hole", new Vector3(0f, 0.012f, 0f), new Vector3(0.6f, 0.004f, 0.6f), RiverDeep);
        Prim(PrimitiveType.Cylinder, t, "Rim", new Vector3(0f, 0.008f, 0f), new Vector3(0.8f, 0.004f, 0.8f), Snow);
        Prim(PrimitiveType.Cube, t, "Bucket", new Vector3(0.6f, 0.12f, 0.2f), new Vector3(0.2f, 0.24f, 0.2f), Red);
        Prim(PrimitiveType.Cylinder, t, "Rod", new Vector3(0.25f, 0.3f, 0f), new Vector3(0.02f, 0.4f, 0.02f), WoodDark, false, new Vector3(0f, 0f, 55f));
    }

    static Transform PathStrip(Transform parent, Vector2 a, Vector2 b, float y)
    {
        var d = b - a;
        var mid = (a + b) / 2f;
        return Prim(PrimitiveType.Cube, parent, "Dirt Path", new Vector3(mid.x, y + 0.006f, mid.y), new Vector3(0.7f, 0.012f, d.magnitude + 0.5f), DirtPath, false,
             new Vector3(0f, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 0f)).transform;
    }

    static void SetY(Transform t, float y) => t.localPosition = new Vector3(t.localPosition.x, y, t.localPosition.z);
    // In "Snowy Stairs" i figli sono creati a coppie: gradino i -> figlio 2i, la sua neve -> figlio 2i+1.
    static Transform StairStep(Transform stairs, int i) => stairs.GetChild(2 * i);
    static Transform StairSnow(Transform stairs, int i) => stairs.GetChild(2 * i + 1);

    // ================================================================= PLATEAUS, STAIRS, BRIDGES
    static void BuildPlateau(Transform parent, Plateau p)
    {
        var g = Prop(parent, "Plateau", new Vector3(p.x, 0f, p.z), 0f);
        float bottom = GroundY - 0.3f, wallTop = p.top - 0.25f;
        float h = wallTop - bottom;
        // muro di pietra blu-grigia a corsi sfalsati
        int courses = Mathf.Max(2, Mathf.RoundToInt(h / 0.45f));
        float ch = h / courses;
        for (int i = 0; i < courses; i++)
        {
            float inset = Rand(-0.04f, 0.04f);
            Prim(PrimitiveType.Cube, g, "Stone Course", new Vector3(Rand(-0.04f, 0.04f), bottom + ch * (i + 0.5f), Rand(-0.04f, 0.04f)),
                 new Vector3(p.sx + inset, ch * 1.01f, p.sz + inset), Stones[(i + rng.Next(3)) % Stones.Length], true);
        }
        // spessa coltre di neve che sporge sui bordi
        Prim(PrimitiveType.Cube, g, "Snow Cap", new Vector3(0f, p.top - 0.15f, 0f), new Vector3(p.sx + 0.2f, 0.3f, p.sz + 0.2f), Snow, true);
        for (int k = 0; k < 8; k++)
        {
            bool alongX = rng.NextDouble() < 0.5;
            float sgn = rng.NextDouble() < 0.5 ? -1f : 1f;
            var q = alongX ? new Vector3(Rand(-p.sx / 2f, p.sx / 2f), p.top - 0.16f, sgn * (p.sz / 2f + 0.08f))
                           : new Vector3(sgn * (p.sx / 2f + 0.08f), p.top - 0.16f, Rand(-p.sz / 2f, p.sz / 2f));
            MeshObj(Ico(), g, "Snow Lump", q, new Vector3(Rand(0.6f, 1.0f), Rand(0.3f, 0.42f), Rand(0.6f, 1.0f)), rng.NextDouble() < 0.75 ? Snow : SnowShade);
        }
        // ghiaccioli sotto il bordo
        for (int k = 0; k < 14; k++)
        {
            bool alongX = rng.NextDouble() < 0.5;
            float sgn = rng.NextDouble() < 0.5 ? -1f : 1f;
            var q = alongX ? new Vector3(Rand(-p.sx / 2f, p.sx / 2f), p.top - 0.3f, sgn * (p.sz / 2f + 0.06f))
                           : new Vector3(sgn * (p.sx / 2f + 0.06f), p.top - 0.3f, Rand(-p.sz / 2f, p.sz / 2f));
            float len = Rand(0.18f, 0.42f);
            MeshObj(Cone(5), g, "Icicle", q, new Vector3(0.09f, len, 0.09f), Frost, false, new Vector3(180f, 0f, 0f));
        }
    }

    // Scalinata da "a" (in basso) a "b" (in alto). I gradini sono decorativi:
    // il personaggio cammina su una rampa invisibile (pendenza sempre sotto i 45 gradi).
    static Transform StoneStairs(Transform parent, Vector3 a, Vector3 b, float width, int lampCount)
    {
        Vector3 flat = new Vector3(b.x - a.x, 0f, b.z - a.z);
        float run = flat.magnitude, rise = b.y - a.y;
        var t = Prop(parent, "Snowy Stairs", a, Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg);
        int n = Mathf.Max(3, Mathf.CeilToInt(run / 0.32f));
        for (int i = 0; i < n; i++)
        {
            float y = rise * (i + 1) / n;
            Prim(PrimitiveType.Cube, t, "Step", new Vector3(0f, (y - 0.4f) / 2f, run * (i + 0.5f) / n),
                 new Vector3(width, y + 0.4f, run / n * 1.02f), i % 2 == 0 ? Stones[1] : Stones[0]);
            Prim(PrimitiveType.Cube, t, "Step Snow", new Vector3(Rand(-0.2f, 0.2f), y + 0.015f, run * (i + 0.5f) / n),
                 new Vector3(width * Rand(0.4f, 0.8f), 0.03f, run / n * 0.8f), Snow);
        }
        foreach (float side in new[] { -1f, 1f })   // muretti laterali coperti di neve
        {
            var ang = new Vector3(-Mathf.Atan2(rise, run) * Mathf.Rad2Deg, 0f, 0f);
            float L = Mathf.Sqrt(run * run + rise * rise);
            Prim(PrimitiveType.Cube, t, "Stair Wall", new Vector3(side * (width / 2f + 0.08f), rise / 2f - 0.15f, run / 2f), new Vector3(0.16f, 0.3f, L), Stones[2], false, ang);
            Prim(PrimitiveType.Cube, t, "Stair Wall Snow", new Vector3(side * (width / 2f + 0.08f), rise / 2f + 0.02f, run / 2f), new Vector3(0.22f, 0.07f, L), Snow, false, ang);
        }
        var ramp = Prim(PrimitiveType.Cube, t, "Ramp Collider", new Vector3(0f, rise / 2f + 0.02f, run / 2f),
                        new Vector3(width, 0.1f, Mathf.Sqrt(run * run + rise * rise) + 0.3f), Stones[0], true,
                        new Vector3(-Mathf.Atan2(rise, run) * Mathf.Rad2Deg, 0f, 0f));
        Object.DestroyImmediate(ramp.GetComponent<MeshRenderer>());
        Object.DestroyImmediate(ramp.GetComponent<MeshFilter>());
        for (int k = 0; k < lampCount; k++)
        {
            float f = (k + 1f) / (lampCount + 1f);
            LampPost(t, new Vector3(width / 2f + 0.3f, rise * f, run * f));
        }
        return t;
    }

    // Ponte ad arco bianco e blu: le assi seguono la curva e hanno ciascuna il proprio collider.
    static void ArchedBridge(Transform parent, Vector3 a, Vector3 b, float archHeight)
    {
        Vector3 flat = new Vector3(b.x - a.x, 0f, b.z - a.z);
        float span = flat.magnitude, rise = b.y - a.y;
        var t = Prop(parent, "Arched Bridge", a, Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg);
        System.Func<float, float> Y = s => rise * s + archHeight * Mathf.Sin(Mathf.PI * s);
        int n = 12;
        for (int i = 0; i < n; i++)
        {
            float s0 = (float)i / n, s1 = (float)(i + 1) / n, sm = (s0 + s1) / 2f;
            float y0 = Y(s0), y1 = Y(s1);
            float len = Mathf.Sqrt((span / n) * (span / n) + (y1 - y0) * (y1 - y0));
            var pitch = new Vector3(-Mathf.Atan2(y1 - y0, span / n) * Mathf.Rad2Deg, 0f, 0f);
            Prim(PrimitiveType.Cube, t, "Deck", new Vector3(0f, Y(sm) - 0.04f, span * sm), new Vector3(1.2f, 0.08f, len * 1.04f), Wood, true, pitch);
            Prim(PrimitiveType.Cube, t, "Deck Snow", new Vector3(0f, Y(sm) + 0.005f, span * sm), new Vector3(0.5f, 0.02f, len * 1.04f), SnowShade, false, pitch);
            foreach (float side in new[] { -1f, 1f })
            {
                Prim(PrimitiveType.Cube, t, "Rail Panel", new Vector3(side * 0.6f, Y(sm) + 0.22f, span * sm), new Vector3(0.06f, 0.36f, len * 1.04f), Trim, false, pitch);
                Prim(PrimitiveType.Cube, t, "Rail Snow", new Vector3(side * 0.6f, Y(sm) + 0.44f, span * sm), new Vector3(0.14f, 0.1f, len * 1.04f), Snow, false, pitch);
            }
        }
        for (int i = 0; i <= n; i += 3)
            foreach (float side in new[] { -1f, 1f })
                Prim(PrimitiveType.Cube, t, "Post", new Vector3(side * 0.6f, Y((float)i / n) + 0.22f, span * i / n), new Vector3(0.1f, 0.46f, 0.1f), WallWhite);
        for (int i = 1; i < n; i += 2)
            Prim(PrimitiveType.Cube, t, "Beam", new Vector3(0f, Y((float)i / n) - 0.16f, span * i / n), new Vector3(1.0f, 0.12f, 0.12f), WoodDark);
    }

    // Pontile di legno con le ringhiere innevate
    static void WoodBridge(Transform parent, Vector3 a, Vector3 b, float width)
    {
        Vector3 dir = b - a;
        float len = dir.magnitude;
        var t = new GameObject("Wood Pier").transform;
        t.SetParent(parent, false);
        t.localPosition = a;
        t.localRotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
        int planks = Mathf.CeilToInt(len / 0.3f);
        float step = len / planks;
        for (int i = 0; i < planks; i++)
            Prim(PrimitiveType.Cube, t, "Plank", new Vector3(0f, -0.03f, (i + 0.5f) * step), new Vector3(width, 0.06f, step * 0.9f), i % 2 == 0 ? Wood : WoodDark, true);
        foreach (float side in new[] { -1f, 1f })
        {
            Prim(PrimitiveType.Cube, t, "Rail", new Vector3(side * width / 2f, 0.42f, len / 2f), new Vector3(0.06f, 0.06f, len), WoodDark);
            Prim(PrimitiveType.Cube, t, "Rail Snow", new Vector3(side * width / 2f, 0.47f, len / 2f), new Vector3(0.1f, 0.05f, len), Snow);
            for (int i = 0; i <= planks; i += 3)
                Prim(PrimitiveType.Cube, t, "Post", new Vector3(side * width / 2f, 0.2f, i * step), new Vector3(0.07f, 0.44f, 0.07f), WoodDark);
        }
    }

    // ================================================================= BUILDINGS
    // Casetta con tetto a capanna innevato, bordo blu, camino che fuma e finestre accese.
    // Il colmo del tetto e' lungo X, la porta e' sul lato -Z.
    static void Cottage(Transform parent, Vector3 pos, float yaw, Color32 wall, float s)
    {
        var t = Prop(parent, "Cottage", pos, yaw);
        t.localScale = Vector3.one * s;
        Prim(PrimitiveType.Cube, t, "Stone Base", new Vector3(0f, 0.15f, 0f), new Vector3(2.0f, 0.3f, 1.6f), StoneWarm, true);
        Prim(PrimitiveType.Cube, t, "Walls", new Vector3(0f, 0.85f, 0f), new Vector3(1.9f, 1.1f, 1.5f), wall, true);
        MeshObj(Prism(), t, "Roof Trim", new Vector3(0f, 1.3f, 0f), new Vector3(2.3f, 1.0f, 2.06f), Trim);
        MeshObj(Prism(), t, "Roof Snow", new Vector3(0f, 1.38f, 0f), new Vector3(2.36f, 0.98f, 1.96f), Snow, true);
        Prim(PrimitiveType.Cube, t, "Chimney", new Vector3(0.55f, 2.05f, 0.35f), new Vector3(0.28f, 0.7f, 0.28f), Brick);
        Prim(PrimitiveType.Cube, t, "Chimney Snow", new Vector3(0.55f, 2.42f, 0.35f), new Vector3(0.36f, 0.08f, 0.36f), Snow);
        for (int k = 0; k < 3; k++)   // sbuffi di fumo
            PrimM(PrimitiveType.Sphere, t, "Smoke", new Vector3(0.55f + k * 0.14f, 2.72f + k * 0.34f, 0.35f + k * 0.05f), Vector3.one * (0.22f + k * 0.1f), smokeMat);
        // porta con la lucina
        Prim(PrimitiveType.Cube, t, "Door", new Vector3(-0.45f, 0.66f, -0.76f), new Vector3(0.42f, 0.72f, 0.06f), WoodDark);
        PrimM(PrimitiveType.Cube, t, "Door Lamp", new Vector3(-0.45f, 1.16f, -0.8f), new Vector3(0.12f, 0.14f, 0.08f), lanternMat);
        // finestre accese su tutti i lati
        Window(t, new Vector3(0.2f, 0.9f, -0.76f), 0f);
        Window(t, new Vector3(0.65f, 0.9f, -0.76f), 0f);
        foreach (float x in new[] { -0.55f, 0f, 0.55f }) Window(t, new Vector3(x, 0.9f, 0.76f), 0f);
        foreach (float x in new[] { -0.96f, 0.96f }) Window(t, new Vector3(x, 0.9f, 0f), 90f);
        if (WarmLights)
        {
            var l = new GameObject("Window Glow").AddComponent<Light>();
            l.transform.SetParent(t, false);
            l.transform.localPosition = new Vector3(0f, 0.9f, -1.3f);
            l.type = LightType.Point;
            l.color = new Color(1f, 0.72f, 0.42f);
            l.range = 4f;
            l.intensity = 1.2f;
        }
    }

    static void Window(Transform parent, Vector3 pos, float yaw)
    {
        var t = Prop(parent, "Window", pos, yaw);
        Prim(PrimitiveType.Cube, t, "Frame", Vector3.zero, new Vector3(0.36f, 0.42f, 0.05f), WoodDark);
        PrimM(PrimitiveType.Cube, t, "Glass", Vector3.zero, new Vector3(0.28f, 0.34f, 0.07f), windowMat);
        Prim(PrimitiveType.Cube, t, "Mullion", Vector3.zero, new Vector3(0.03f, 0.34f, 0.08f), WoodDark);
        Prim(PrimitiveType.Cube, t, "Sill Snow", new Vector3(0f, -0.23f, 0f), new Vector3(0.42f, 0.05f, 0.12f), Snow);
    }

    static void Lighthouse(Transform parent, Vector3 pos)
    {
        var t = Prop(parent, "Lighthouse", pos, 0f);
        Prim(PrimitiveType.Cylinder, t, "Base", new Vector3(0f, 0.2f, 0f), new Vector3(1.8f, 0.2f, 1.8f), Stones[2], true);
        float y = 0.4f;
        for (int i = 0; i < 5; i++)
        {
            float r = 1.25f - i * 0.1f;
            Prim(PrimitiveType.Cylinder, t, "Tower", new Vector3(0f, y + 0.3f, 0f), new Vector3(r, 0.3f, r), i % 2 == 0 ? WallWhite : Red, i < 2);
            y += 0.6f;
        }
        PrimM(PrimitiveType.Cube, t, "Door Lamp", new Vector3(0f, 1.25f, -0.66f), new Vector3(0.12f, 0.14f, 0.08f), lanternMat);
        Prim(PrimitiveType.Cube, t, "Door", new Vector3(0f, 0.75f, -0.62f), new Vector3(0.36f, 0.62f, 0.06f), WoodDark);
        Window(t, new Vector3(0f, 2.3f, -0.55f), 0f);
        Prim(PrimitiveType.Cylinder, t, "Gallery", new Vector3(0f, y + 0.04f, 0f), new Vector3(1.25f, 0.04f, 1.25f), Black);
        Prim(PrimitiveType.Cylinder, t, "Gallery Snow", new Vector3(0f, y + 0.1f, 0f), new Vector3(1.15f, 0.02f, 1.15f), Snow);
        for (int k = 0; k < 10; k++)
        {
            float a = k * 36f * Mathf.Deg2Rad;
            Prim(PrimitiveType.Cube, t, "Railing", new Vector3(Mathf.Cos(a) * 0.6f, y + 0.25f, Mathf.Sin(a) * 0.6f), new Vector3(0.04f, 0.36f, 0.04f), Black);
        }
        Prim(PrimitiveType.Cylinder, t, "Railing Ring", new Vector3(0f, y + 0.42f, 0f), new Vector3(1.24f, 0.015f, 1.24f), Black);
        PrimM(PrimitiveType.Cylinder, t, "Lantern Room", new Vector3(0f, y + 0.38f, 0f), new Vector3(0.62f, 0.3f, 0.62f), windowMat);
        MeshObj(Cone(8), t, "Cap", new Vector3(0f, y + 0.66f, 0f), new Vector3(1.0f, 0.62f, 1.0f), RedDark);
        MeshObj(Cone(8), t, "Cap Snow", new Vector3(0f, y + 0.84f, 0f), new Vector3(0.66f, 0.46f, 0.66f), Snow);
        Prim(PrimitiveType.Sphere, t, "Finial", new Vector3(0f, y + 1.34f, 0f), Vector3.one * 0.12f, Gold);
        if (WarmLights)
        {
            var l = new GameObject("Beacon").AddComponent<Light>();
            l.transform.SetParent(t, false);
            l.transform.localPosition = new Vector3(0f, y + 0.38f, 0f);
            l.type = LightType.Point;
            l.color = new Color(1f, 0.8f, 0.5f);
            l.range = 10f;
            l.intensity = 2.5f;
        }
    }

    static void ChristmasTree(Transform parent, Vector3 pos, float s)
    {
        var t = Prop(parent, "Christmas Tree", pos, 0f);
        t.localScale = Vector3.one * s;
        Prim(PrimitiveType.Cylinder, t, "Trunk", new Vector3(0f, 0.25f, 0f), new Vector3(0.22f, 0.25f, 0.22f), WoodDark, true);
        Prim(PrimitiveType.Cylinder, t, "Snow Ring", new Vector3(0f, 0.03f, 0f), new Vector3(1.4f, 0.03f, 1.4f), Snow);
        float[,] tiers = { { 0.35f, 1.7f, 1.1f }, { 0.95f, 1.35f, 1.0f }, { 1.5f, 1.0f, 0.9f }, { 2.0f, 0.62f, 0.75f } };   // y, diametro, altezza
        Color32[] baubles = { Red, Gold, WindowWarm, new Color32(120, 190, 255, 255) };
        for (int k = 0; k < 4; k++)
        {
            float ty = tiers[k, 0], d = tiers[k, 1], h = tiers[k, 2];
            MeshObj(Cone(8), t, "Tier", new Vector3(0f, ty, 0f), new Vector3(d, h, d), k % 2 == 0 ? PineDark : PineMid, k == 0, new Vector3(0f, k * 22f, 0f));
            MeshObj(Cone(8), t, "Tier Snow", new Vector3(0f, ty + h * 0.45f, 0f), new Vector3(d * 0.5f, h * 0.55f, d * 0.5f), Snow, false, new Vector3(0f, k * 22f, 0f));
            int count = 7 - k;
            for (int i = 0; i < count; i++)   // palline luminose sul bordo di ogni piano
            {
                float a = (i + k * 0.5f) / count * Mathf.PI * 2f;
                float rad = d * 0.5f * 0.82f;
                var c = baubles[(i + k) % baubles.Length];
                PrimM(PrimitiveType.Sphere, t, "Bauble", new Vector3(Mathf.Cos(a) * rad, ty + h * 0.12f, Mathf.Sin(a) * rad), Vector3.one * 0.11f,
                      MatEmissive(c, (Color)c * 1.4f, 0.4f));
            }
        }
        MeshObj(Ico(), t, "Star", new Vector3(0f, 2.75f, 0f), Vector3.one * 0.32f, Gold);
        PrimM(PrimitiveType.Sphere, t, "Star Glow", new Vector3(0f, 2.75f, 0f), Vector3.one * 0.18f, MatEmissive(Gold, new Color(2f, 1.5f, 0.6f), 0.4f));
        if (WarmLights)
        {
            var l = new GameObject("Tree Glow").AddComponent<Light>();
            l.transform.SetParent(t, false);
            l.transform.localPosition = new Vector3(0f, 1.4f, 0f);
            l.type = LightType.Point;
            l.color = new Color(1f, 0.75f, 0.45f);
            l.range = 5f;
            l.intensity = 1.6f;
        }
    }

    static void LampPost(Transform parent, Vector3 pos)
    {
        var t = Prop(parent, "Lamp Post", pos, 0f);
        Prim(PrimitiveType.Cylinder, t, "Base", new Vector3(0f, 0.08f, 0f), new Vector3(0.22f, 0.08f, 0.22f), Black, true);
        Prim(PrimitiveType.Cylinder, t, "Pole", new Vector3(0f, 0.75f, 0f), new Vector3(0.07f, 0.7f, 0.07f), Black);
        Prim(PrimitiveType.Cube, t, "Lantern Bottom", new Vector3(0f, 1.47f, 0f), new Vector3(0.24f, 0.05f, 0.24f), Black);
        PrimM(PrimitiveType.Cube, t, "Lantern", new Vector3(0f, 1.62f, 0f), new Vector3(0.2f, 0.26f, 0.2f), lanternMat);
        MeshObj(Cone(4), t, "Lantern Cap", new Vector3(0f, 1.75f, 0f), new Vector3(0.42f, 0.2f, 0.42f), Black, false, new Vector3(0f, 45f, 0f));
        MeshObj(Cone(4), t, "Lantern Snow", new Vector3(0f, 1.8f, 0f), new Vector3(0.3f, 0.16f, 0.3f), Snow, false, new Vector3(0f, 45f, 0f));
        if (WarmLights)
        {
            var l = new GameObject("Glow").AddComponent<Light>();
            l.transform.SetParent(t, false);
            l.transform.localPosition = new Vector3(0f, 1.62f, 0f);
            l.type = LightType.Point;
            l.color = new Color(1f, 0.74f, 0.42f);
            l.range = 4.5f;
            l.intensity = 1.6f;
        }
    }

    // Lucine appese a filo tra due punti, con un po' di curva
    static void StringLights(Transform parent, Vector3 a, Vector3 b, float sag, int n)
    {
        var g = Group("String Lights", parent);
        Color32[] cols = { WindowWarm, Gold, LanternWarm };
        for (int i = 1; i < n; i++)
        {
            float f = (float)i / n;
            var p = Vector3.Lerp(a, b, f) + Vector3.down * sag * 4f * f * (1f - f);
            PrimM(PrimitiveType.Sphere, g, "Bulb", p, Vector3.one * 0.08f, MatEmissive(cols[i % cols.Length], (Color)cols[i % cols.Length] * 1.6f, 0.3f));
        }
    }

    // Boschetto di alberi spogli con le lanterne appese (come nella reference del bosco)
    static void LanternGrove(Transform parent)
    {
        var g = Group("Lantern Grove", parent);
        Vector3[] trees = { new Vector3(3.6f, 2.2f, 6.4f), new Vector3(6.5f, 2.2f, 6.5f), new Vector3(3.8f, 2.2f, 8.7f), new Vector3(6.4f, 2.2f, 8.8f) };
        foreach (var p in trees) BareTree(g, p, Rand(0.95f, 1.15f));
        // fili di lanterne tra un albero e l'altro
        int[,] links = { { 0, 1 }, { 1, 3 }, { 3, 2 }, { 2, 0 }, { 0, 3 } };
        for (int k = 0; k < links.GetLength(0); k++)
        {
            var a = trees[links[k, 0]] + Vector3.up * 2.3f;
            var b = trees[links[k, 1]] + Vector3.up * 2.3f;
            for (int i = 1; i < 4; i++)
            {
                float f = i / 4f;
                var top = Vector3.Lerp(a, b, f) + Vector3.down * 0.35f * 4f * f * (1f - f);
                HangingLantern(g, top, Rand(0.25f, 0.6f), Rand(0.8f, 1.2f));
            }
        }
    }

    static void BareTree(Transform parent, Vector3 pos, float s)
    {
        var t = Prop(parent, "Bare Tree", pos, Rand(0f, 360f));
        t.localScale = Vector3.one * s;
        Prim(PrimitiveType.Cylinder, t, "Trunk", new Vector3(0f, 1.3f, 0f), new Vector3(0.24f, 1.3f, 0.24f), Bark, true);
        float[,] br = { { 0.35f, 2.1f, 0f, -38f, 0f }, { -0.3f, 2.3f, 0.1f, 40f, 20f }, { 0.05f, 2.5f, 0.32f, 10f, -35f }, { 0f, 1.75f, -0.3f, -5f, 42f } };
        for (int k = 0; k < 4; k++)
        {
            Prim(PrimitiveType.Cylinder, t, "Branch", new Vector3(br[k, 0], br[k, 1], br[k, 2]), new Vector3(0.09f, 0.5f, 0.09f), Bark, false, new Vector3(br[k, 4], 0f, br[k, 3]));
            Prim(PrimitiveType.Cube, t, "Branch Snow", new Vector3(br[k, 0], br[k, 1] + 0.06f, br[k, 2]), new Vector3(0.1f, 0.03f, 0.5f), Snow, false, new Vector3(br[k, 4], 90f, br[k, 3]));
        }
        Prim(PrimitiveType.Cylinder, t, "Snow Ring", new Vector3(0f, 0.02f, 0f), new Vector3(0.8f, 0.02f, 0.8f), SnowShade);
        if (WarmLights)
        {
            var l = new GameObject("Lantern Glow").AddComponent<Light>();
            l.transform.SetParent(t, false);
            l.transform.localPosition = new Vector3(0f, 1.8f, 0f);
            l.type = LightType.Point;
            l.color = new Color(1f, 0.68f, 0.38f);
            l.range = 3.5f;
            l.intensity = 1.2f;
        }
    }

    static void HangingLantern(Transform parent, Vector3 top, float drop, float s)
    {
        var t = Prop(parent, "Hanging Lantern", top, Rand(0f, 90f));
        Prim(PrimitiveType.Cylinder, t, "String", new Vector3(0f, -drop / 2f, 0f), new Vector3(0.012f, drop / 2f, 0.012f), Black);
        var body = Prop(t, "Lantern", new Vector3(0f, -drop, 0f), 0f);
        body.localScale = Vector3.one * s;
        Prim(PrimitiveType.Cube, body, "Top", new Vector3(0f, -0.02f, 0f), new Vector3(0.17f, 0.04f, 0.17f), Black);
        PrimM(PrimitiveType.Cube, body, "Light", new Vector3(0f, -0.15f, 0f), new Vector3(0.13f, 0.22f, 0.13f), lanternMat);
        Prim(PrimitiveType.Cube, body, "Bottom", new Vector3(0f, -0.28f, 0f), new Vector3(0.15f, 0.04f, 0.15f), Black);
    }

    static void Snowman(Transform parent, Vector3 pos, float yaw)
    {
        var t = Prop(parent, "Snowman", pos, yaw);
        Prim(PrimitiveType.Sphere, t, "Body", new Vector3(0f, 0.32f, 0f), Vector3.one * 0.7f, Snow, true);
        Prim(PrimitiveType.Sphere, t, "Chest", new Vector3(0f, 0.8f, 0f), Vector3.one * 0.5f, Snow);
        Prim(PrimitiveType.Sphere, t, "Head", new Vector3(0f, 1.17f, 0f), Vector3.one * 0.34f, Snow);
        Prim(PrimitiveType.Cylinder, t, "Scarf", new Vector3(0f, 0.99f, 0f), new Vector3(0.36f, 0.04f, 0.36f), Red);
        Prim(PrimitiveType.Cube, t, "Scarf Tail", new Vector3(0.12f, 0.88f, -0.16f), new Vector3(0.08f, 0.22f, 0.03f), Red, false, new Vector3(0f, 0f, 12f));
        MeshObj(Cone(6), t, "Nose", new Vector3(0f, 1.18f, -0.16f), new Vector3(0.06f, 0.2f, 0.06f), Carrot, false, new Vector3(-90f, 0f, 0f));
        foreach (float x in new[] { -0.06f, 0.06f })
            Prim(PrimitiveType.Sphere, t, "Eye", new Vector3(x, 1.24f, -0.15f), Vector3.one * 0.04f, Black);
        Prim(PrimitiveType.Cylinder, t, "Hat Brim", new Vector3(0f, 1.32f, 0f), new Vector3(0.3f, 0.015f, 0.3f), Black);
        Prim(PrimitiveType.Cylinder, t, "Hat", new Vector3(0f, 1.42f, 0f), new Vector3(0.2f, 0.1f, 0.2f), Black);
        foreach (float side in new[] { -1f, 1f })
            Prim(PrimitiveType.Cylinder, t, "Arm", new Vector3(side * 0.34f, 0.88f, 0f), new Vector3(0.025f, 0.2f, 0.025f), WoodDark, false, new Vector3(0f, 0f, side * 55f));
    }

    static void Signpost(Transform parent, Vector3 pos, float yaw)
    {
        var t = Prop(parent, "Signpost", pos, yaw);
        Prim(PrimitiveType.Cube, t, "Post", new Vector3(0f, 0.6f, 0f), new Vector3(0.08f, 1.2f, 0.08f), WoodDark, true);
        Prim(PrimitiveType.Cube, t, "Sign", new Vector3(0.2f, 1.0f, 0f), new Vector3(0.5f, 0.16f, 0.04f), Wood, false, new Vector3(0f, 0f, 4f));
        Prim(PrimitiveType.Cube, t, "Sign 2", new Vector3(-0.18f, 0.76f, 0f), new Vector3(0.44f, 0.14f, 0.04f), Wood, false, new Vector3(0f, 25f, -3f));
        Prim(PrimitiveType.Cube, t, "Sign Snow", new Vector3(0.2f, 1.1f, 0f), new Vector3(0.48f, 0.04f, 0.06f), Snow);
        Prim(PrimitiveType.Cube, t, "Post Snow", new Vector3(0f, 1.22f, 0f), new Vector3(0.12f, 0.05f, 0.12f), Snow);
    }

    static void Bench(Transform parent, Vector3 pos, float yaw)
    {
        var t = Prop(parent, "Bench", pos, yaw);
        Prim(PrimitiveType.Cube, t, "Seat", new Vector3(0f, 0.32f, 0f), new Vector3(1.1f, 0.07f, 0.36f), Wood, true);
        Prim(PrimitiveType.Cube, t, "Seat Snow", new Vector3(0f, 0.37f, 0f), new Vector3(1.0f, 0.04f, 0.3f), Snow);
        Prim(PrimitiveType.Cube, t, "Back", new Vector3(0f, 0.56f, 0.16f), new Vector3(1.1f, 0.22f, 0.05f), Wood);
        foreach (float x in new[] { -0.42f, 0.42f })
            Prim(PrimitiveType.Cube, t, "Leg", new Vector3(x, 0.15f, 0f), new Vector3(0.08f, 0.3f, 0.3f), Black);
    }

    static void Fence(Transform parent, Vector3 a, Vector3 b)
    {
        Vector3 d = b - a;
        float len = d.magnitude;
        var t = new GameObject("Fence").transform;
        t.SetParent(parent, false);
        t.localPosition = a;
        t.localRotation = Quaternion.LookRotation(d.normalized, Vector3.up);
        int posts = Mathf.CeilToInt(len / 0.7f);
        for (int i = 0; i <= posts; i++)
        {
            float z = len * i / posts;
            Prim(PrimitiveType.Cube, t, "Post", new Vector3(0f, 0.3f, z), new Vector3(0.09f, 0.6f, 0.09f), WoodDark);
            Prim(PrimitiveType.Cube, t, "Post Snow", new Vector3(0f, 0.63f, z), new Vector3(0.13f, 0.06f, 0.13f), Snow);
        }
        foreach (float y in new[] { 0.22f, 0.45f })
            Prim(PrimitiveType.Cube, t, "Rail", new Vector3(0f, y, len / 2f), new Vector3(0.05f, 0.07f, len), Wood);
        Prim(PrimitiveType.Cube, t, "Rail Snow", new Vector3(0f, 0.5f, len / 2f), new Vector3(0.08f, 0.03f, len), Snow);
    }

    static void Boat(Transform parent, Vector3 pos, float yaw, Color32 hull)
    {
        var t = Prop(parent, "Frozen Boat", pos, yaw);
        Prim(PrimitiveType.Cube, t, "Hull", new Vector3(0f, 0.12f, 0f), new Vector3(0.7f, 0.26f, 1.5f), hull, true);
        Prim(PrimitiveType.Cube, t, "Bow", new Vector3(0f, 0.12f, 0.85f), new Vector3(0.5f, 0.26f, 0.5f), hull, false, new Vector3(0f, 45f, 0f));
        Prim(PrimitiveType.Cube, t, "Inside", new Vector3(0f, 0.2f, 0f), new Vector3(0.56f, 0.12f, 1.36f), WoodDark);
        Prim(PrimitiveType.Cube, t, "Snow", new Vector3(0f, 0.27f, -0.1f), new Vector3(0.5f, 0.05f, 1.1f), Snow);
        Prim(PrimitiveType.Cube, t, "Seat", new Vector3(0f, 0.3f, 0.2f), new Vector3(0.56f, 0.05f, 0.14f), Wood);
    }

    static void MountainPeak(Transform parent, Vector3 pos, float radius, float height)
    {
        var t = Prop(parent, "Mountain", pos, Rand(0f, 60f));
        MeshObj(Cone(7), t, "Slope", Vector3.zero, new Vector3(radius * 2f, height, radius * 2f), Mountain);
        MeshObj(Cone(7), t, "Snow Cap", new Vector3(0f, height * 0.5f, 0f), new Vector3(radius * 2f * 0.52f, height * 0.51f, radius * 2f * 0.52f), Snow);
        MeshObj(Cone(7), t, "Forest Skirt", new Vector3(0f, -0.05f, 0f), new Vector3(radius * 2.2f, height * 0.22f, radius * 2.2f), PineDark);
    }

    // ================================================================= NATURE
    // Pino innevato: tre piani verde scuro con la neve sopra, come nel diorama
    static void SnowPine(Transform parent, Vector3 pos, float s)
    {
        var t = Prop(parent, "Snowy Pine", pos, Rand(0f, 360f));
        t.localScale = Vector3.one * s;
        Prim(PrimitiveType.Cylinder, t, "Trunk", new Vector3(0f, 0.2f, 0f), new Vector3(0.14f, 0.2f, 0.14f), WoodDark, true);
        float[,] tiers = { { 0.3f, 1.1f, 0.8f }, { 0.75f, 0.85f, 0.7f }, { 1.15f, 0.6f, 0.6f } };
        for (int k = 0; k < 3; k++)
        {
            float y = tiers[k, 0], d = tiers[k, 1], h = tiers[k, 2];
            MeshObj(Cone(7), t, "Needles", new Vector3(0f, y, 0f), new Vector3(d, h, d), PineDark, false, new Vector3(0f, k * 25f, 0f));
            MeshObj(Cone(7), t, "Snow", new Vector3(0f, y + h * 0.18f, 0f), new Vector3(d * 0.86f, h * 0.84f, d * 0.86f), k == 0 ? SnowShade : Snow, false, new Vector3(0f, k * 25f + 12f, 0f));
        }
    }

    static bool FreePlateau(float x, float z, float d)
    {
        foreach (var p in Plateaus)
            if (Mathf.Abs(x - p.x) < p.sx / 2f + d && Mathf.Abs(z - p.z) < p.sz / 2f + d) return false;
        return true;
    }

    static float RiverDistance(float x, float z)
    {
        float best = float.MaxValue;
        var q = new Vector2(x, z);
        for (int i = 0; i < RiverPath.Length - 1; i++)
        {
            Vector2 a = RiverPath[i], b = RiverPath[i + 1], ab = b - a;
            float f = Mathf.Clamp01(Vector2.Dot(q - a, ab) / ab.sqrMagnitude);
            best = Mathf.Min(best, (a + ab * f - q).magnitude);
        }
        return best;
    }

    static bool FreeGround(float x, float z, float d)
    {
        if (!FreePlateau(x, z, d + 0.3f)) return false;
        if (RiverDistance(x, z) < RiverWidth / 2f + d + 0.2f) return false;
        float lx = (x - LakeCenter.x) / (LakeRadius.x + d + 0.5f), lz = (z - LakeCenter.y) / (LakeRadius.y + d + 0.5f);
        if (lx * lx + lz * lz < 1f) return false;
        // scalinate, case e lampioni sulla neve
        Vector2[] keep =
        {
            new Vector2(0f, -3.6f), new Vector2(13.5f, -3f), new Vector2(26f, .2f), new Vector2(11.5f, 8.3f),
            new Vector2(-5f, 5f), new Vector2(-5.5f, -5f), new Vector2(9.5f, -9.8f), new Vector2(1.5f, -8.6f),
            new Vector2(26f, 6f), new Vector2(26.5f, -10.2f), new Vector2(-3f, 3f), new Vector2(8f, -8.2f), new Vector2(25f, 3.6f),
        };
        foreach (var k in keep) if ((new Vector2(x, z) - k).magnitude < 1.7f + d) return false;
        return x < 31f;
    }

    // ================================================================= SKY
    // Aurora boreale: nastri ondulati semitrasparenti dietro le montagne (shader Sprites/Default, senza nebbia)
    static void Aurora(Transform parent)
    {
        var tex = MakeTexture("AuroraGradient", 128, 128, (u, v) =>
        {
            float rays = 0.6f + 0.4f * Mathf.Sin(u * Mathf.PI * 2f * 9f) * Mathf.Sin(u * Mathf.PI * 2f * 3f + 1.3f);
            float alpha = Mathf.SmoothStep(0f, 1f, v / 0.1f) * Mathf.Pow(1f - v, 1.6f) * rays;
            Color low = new Color(0.35f, 1f, 0.62f), mid = new Color(0.2f, 0.85f, 0.8f), high = new Color(0.62f, 0.42f, 1f);
            Color c = v < 0.45f ? Color.Lerp(low, mid, v / 0.45f) : Color.Lerp(mid, high, (v - 0.45f) / 0.55f);
            c.a = Mathf.Clamp01(alpha);
            return c;
        }, TextureWrapMode.Repeat);
        var mat = Cached("WV_Aurora", () =>
        {
            var m = new Material(Shader.Find("Sprites/Default")) { mainTexture = tex };
            m.renderQueue = 2900;
            return m;
        });
        var g = Group("Northern Lights", parent);
        float[,] ribbons = { { 52f, -30f, 34f, 11f, 13f, 3.0f }, { 58f, -22f, 40f, 15f, 11f, 2.2f }, { 48f, -10f, 26f, 18f, 8f, 1.6f } };   // x, z0, z1, y, altezza, ampiezza
        for (int k = 0; k < ribbons.GetLength(0); k++)
        {
            var go = new GameObject("Aurora Ribbon");
            go.transform.SetParent(g, false);
            go.AddComponent<MeshFilter>().sharedMesh = AuroraMesh(k, ribbons[k, 0], ribbons[k, 1], ribbons[k, 2], ribbons[k, 3], ribbons[k, 4], ribbons[k, 5]);
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
        }
    }

    static Mesh AuroraMesh(int k, float x, float z0, float z1, float y, float height, float amp)
    {
        string key = "AuroraRibbon" + k;
        if (meshes.TryGetValue(key, out var cached)) return cached;
        int n = 48;
        var verts = new List<Vector3>();
        var uvs = new List<Vector2>();
        var tris = new List<int>();
        for (int i = 0; i <= n; i++)
        {
            float f = (float)i / n;
            float z = Mathf.Lerp(z0, z1, f);
            float xx = x + Mathf.Sin(f * 7.5f + k) * amp + Mathf.Sin(f * 17f + k * 2f) * amp * 0.3f;
            float yy = y + Mathf.Sin(f * 4f + k * 1.7f) * 2f;
            float hh = height * (0.75f + 0.25f * Mathf.Sin(f * 9f + k));
            verts.Add(new Vector3(xx, yy, z));
            verts.Add(new Vector3(xx + amp * 0.4f, yy + hh, z));
            uvs.Add(new Vector2(f * 3f, 0f));
            uvs.Add(new Vector2(f * 3f, 1f));
            if (i < n)
            {
                int b = i * 2;
                tris.AddRange(new[] { b, b + 1, b + 2, b + 1, b + 3, b + 2 });
            }
        }
        var m = new Mesh();
        m.SetVertices(verts);
        m.SetUVs(0, uvs);
        m.SetTriangles(tris, 0);
        m.RecalculateNormals();
        m.RecalculateBounds();
        return cached = SaveMesh(key, m);
    }

    static void Stars(Transform parent)
    {
        const int W = 1024, H = 512;
        var px = new Color[W * H];
        for (int i = 0; i < px.Length; i++) px[i] = new Color(0.9f, 0.94f, 1f, 0f);
        var r = new System.Random(5);
        for (int i = 0; i < 700; i++)
        {
            float cx = (float)r.NextDouble() * W, cy = (float)r.NextDouble() * H, b = (float)r.NextDouble();
            float size = 0.6f + b * 1.6f;
            float fade = Mathf.SmoothStep(0f, 1f, (cy / H - 0.05f) / 0.35f);   // meno stelle vicino all'orizzonte
            for (int y = Mathf.Max(0, (int)(cy - 4)); y < Mathf.Min(H, (int)(cy + 5)); y++)
                for (int x = Mathf.Max(0, (int)(cx - 4)); x < Mathf.Min(W, (int)(cx + 5)); x++)
                {
                    float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
                    float a = Mathf.Exp(-(dx * dx + dy * dy) / (size * size)) * (0.4f + 0.6f * b) * fade;
                    var c = px[y * W + x];
                    c.a = Mathf.Max(c.a, a);
                    px[y * W + x] = c;
                }
        }
        var tex = SaveTexture("Stars", W, H, px, TextureWrapMode.Clamp);
        var mat = Cached("WV_Stars", () =>
        {
            var m = new Material(Shader.Find("Sprites/Default")) { mainTexture = tex };
            m.renderQueue = 2890;
            return m;
        });
        var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        q.name = "Starry Sky";
        Object.DestroyImmediate(q.GetComponent<Collider>());
        q.transform.SetParent(parent, false);
        q.transform.localPosition = new Vector3(75f, 30f, 3f);
        q.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
        q.transform.localScale = new Vector3(220f, 110f, 1f);
        var mr = q.GetComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        mr.shadowCastingMode = ShadowCastingMode.Off;
    }

    // Neve che cade: particelle morbide su tutto il livello
    static void SnowParticles(Transform parent)
    {
        var go = new GameObject("Snowfall");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(12f, 13f, 3f);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.loop = true;
        main.prewarm = true;
        main.duration = 10f;
        main.startLifetime = 24f;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.2f);
        main.startColor = new Color(1f, 1f, 1f, 0.9f);
        main.maxParticles = 12000;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        var em = ps.emission;
        em.rateOverTime = 420f;
        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Box;
        sh.scale = new Vector3(50f, 1f, 36f);
        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;
        vel.x = new ParticleSystem.MinMaxCurve(-0.1f, 0.25f);
        vel.y = new ParticleSystem.MinMaxCurve(-1.4f, -0.9f);
        vel.z = new ParticleSystem.MinMaxCurve(-0.1f, 0.1f);
        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.35f;
        noise.frequency = 0.25f;
        var tex = MakeTexture("Snowflake", 32, 32, (u, v) =>
        {
            float d = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f)) * 2f;
            return new Color(1f, 1f, 1f, Mathf.Clamp01(1f - d * d));
        }, TextureWrapMode.Clamp);
        var mat = Cached("WV_Snowflake", () => new Material(Shader.Find("Sprites/Default")) { mainTexture = tex });
        var pr = go.GetComponent<ParticleSystemRenderer>();
        pr.sharedMaterial = mat;
        pr.shadowCastingMode = ShadowCastingMode.Off;
        ps.Play();
    }

    // ================================================================= LIGHTING
    static void SetupLighting()
    {
        Light sun = null;
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (l.type == LightType.Directional) { sun = l; break; }
        if (sun == null)
        {
            sun = new GameObject("Moon").AddComponent<Light>();
            sun.type = LightType.Directional;
            Undo.RegisterCreatedObjectUndo(sun.gameObject, "Create Moon");
        }
        Undo.RecordObject(sun, "Winter Lighting");
        Undo.RecordObject(sun.transform, "Winter Lighting");
        sun.color = new Color(0.62f, 0.72f, 1f);    // luce di luna fredda
        sun.intensity = 0.5f;
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(38f, -50f, 0f);

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.3f, 0.36f, 0.62f);
        RenderSettings.ambientEquatorColor = new Color(0.24f, 0.26f, 0.46f);
        RenderSettings.ambientGroundColor = new Color(0.16f, 0.16f, 0.28f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = new Color(0.1f, 0.14f, 0.3f);
        RenderSettings.fogDensity = 0.01f;

        if (NightSky)
        {
            var cam = Camera.main != null ? Camera.main : Object.FindFirstObjectByType<Camera>();
            if (cam != null)
            {
                Undo.RecordObject(cam, "Night Sky");
                cam.clearFlags = CameraClearFlags.Skybox;                  // si vede il cielo con l'aurora
                cam.backgroundColor = new Color(0.06f, 0.09f, 0.21f);      // usato solo se manca il materiale del cielo
                if (cam.farClipPlane < 400f) cam.farClipPlane = 400f;   // aurora e stelle sono lontane
            }
            var sky = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Sky/Frostlight Sky.mat");
            if (sky != null) { RenderSettings.skybox = sky; DynamicGI.UpdateEnvironment(); }
            else if (cam != null) cam.clearFlags = CameraClearFlags.SolidColor;
        }
    }

    // ================================================================= PLACEMENT
    static void PlaceLevel(float height)
    {
        float yaw = LevelYaw;
        Camera cam = Camera.main;
        if (cam == null)
        {
            var cams = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
            if (cams.Length > 0) cam = cams[0];
        }
        if (AlignToCamera && cam != null)
        {
            Vector3 f = cam.transform.forward; f.y = 0f;
            if (f.sqrMagnitude > 1e-4f) { f.Normalize(); yaw = Mathf.Atan2(-f.z, f.x) * Mathf.Rad2Deg; }
        }
        root.rotation = Quaternion.Euler(0f, yaw, 0f);
        root.position = new Vector3(0f, height, 0f);

        Transform character = FindCharacter();
        if (AlignToCamera && character != null && spawnPoint != null)
        {
            Vector3 delta = character.position - spawnPoint.position;
            root.position += new Vector3(delta.x, 0f, delta.z);
            Undo.RecordObject(character, "Move Character to Spawn");
            character.position = new Vector3(character.position.x, spawnPoint.position.y, character.position.z);
            spawnPoint.rotation = character.rotation;
            Debug.Log($"[Winter] Livello centrato sotto '{character.name}', alzato a Y = {spawnPoint.position.y:0.##}");
        }
    }

    static Transform FindCharacter()
    {
        var go = GameObject.Find(CharacterObjectName);
        if (go != null) return go.transform;
        var ccs = Object.FindObjectsByType<CharacterController>(FindObjectsSortMode.None);
        return ccs.Length > 0 ? ccs[0].transform : null;
    }

    static float ComputeLevelHeight()
    {
        var ground = GameObject.Find(GroundObjectName);
        var rend = ground != null ? ground.GetComponentInChildren<Renderer>() : null;
        if (rend == null)
        {
            Debug.Log($"[Winter] '{GroundObjectName}' non trovato: livello a Y = {LevelHeight}");
            return LevelHeight;
        }
        return rend.bounds.max.y + 0.05f - GroundY * LevelScale;   // neve 5 cm sopra il pavimento
    }

    // ================================================================= LOW-POLY MESHES
    // Cono a N lati, icosaedro e prisma triangolare (tetti), con le facce piatte.
    // Vengono salvati come asset nella cartella dei materiali.
    static Dictionary<string, Mesh> meshes;

    static Mesh Cone(int sides)
    {
        string key = "Cone" + sides;
        if (meshes.TryGetValue(key, out var cached)) return cached;
        var tris = new List<Vector3>();
        var apex = new Vector3(0f, 1f, 0f);
        for (int i = 0; i < sides; i++)
        {
            float a0 = Mathf.PI * 2f * i / sides, a1 = Mathf.PI * 2f * (i + 1) / sides;
            var b0 = new Vector3(Mathf.Cos(a0) * 0.5f, 0f, Mathf.Sin(a0) * 0.5f);
            var b1 = new Vector3(Mathf.Cos(a1) * 0.5f, 0f, Mathf.Sin(a1) * 0.5f);
            tris.Add(apex); tris.Add(b0); tris.Add(b1);
            tris.Add(Vector3.zero); tris.Add(b1); tris.Add(b0);
        }
        return cached = SaveMesh(key, FlatMesh(tris, new Vector3(0f, 0.3f, 0f)));
    }

    static Mesh Ico()
    {
        const string key = "Icosahedron";
        if (meshes.TryGetValue(key, out var cached)) return cached;
        float p = (1f + Mathf.Sqrt(5f)) / 2f;
        Vector3[] v =
        {
            new Vector3(-1, p, 0), new Vector3(1, p, 0), new Vector3(-1, -p, 0), new Vector3(1, -p, 0),
            new Vector3(0, -1, p), new Vector3(0, 1, p), new Vector3(0, -1, -p), new Vector3(0, 1, -p),
            new Vector3(p, 0, -1), new Vector3(p, 0, 1), new Vector3(-p, 0, -1), new Vector3(-p, 0, 1),
        };
        for (int i = 0; i < v.Length; i++) v[i] = v[i].normalized * 0.5f;
        int[] f =
        {
            0,11,5, 0,5,1, 0,1,7, 0,7,10, 0,10,11, 1,5,9, 5,11,4, 11,10,2, 10,7,6, 7,1,8,
            3,9,4, 3,4,2, 3,2,6, 3,6,8, 3,8,9, 4,9,5, 2,4,11, 6,2,10, 8,6,7, 9,8,1,
        };
        var tris = new List<Vector3>();
        foreach (int i in f) tris.Add(v[i]);
        return cached = SaveMesh(key, FlatMesh(tris, Vector3.zero));
    }

    // Prisma triangolare: sezione a triangolo nel piano YZ (base larga 1, alto 1), lungo 1 in X
    static Mesh Prism()
    {
        const string key = "RoofPrism";
        if (meshes.TryGetValue(key, out var cached)) return cached;
        Vector3 l0 = new Vector3(-0.5f, 0f, -0.5f), l1 = new Vector3(-0.5f, 0f, 0.5f), l2 = new Vector3(-0.5f, 1f, 0f);
        Vector3 r0 = new Vector3(0.5f, 0f, -0.5f), r1 = new Vector3(0.5f, 0f, 0.5f), r2 = new Vector3(0.5f, 1f, 0f);
        var tris = new List<Vector3>
        {
            l0, l1, l2,  r0, r2, r1,                 // timpani
            l0, l2, r2,  l0, r2, r0,                 // falda -Z
            l1, r1, r2,  l1, r2, l2,                 // falda +Z
            l0, r0, r1,  l0, r1, l1,                 // fondo
        };
        return cached = SaveMesh(key, FlatMesh(tris, new Vector3(0f, 0.33f, 0f)));
    }

    // Ogni triangolo ha i suoi vertici (facce piatte); l'ordine viene sistemato perche' guardi verso l'esterno.
    static Mesh FlatMesh(List<Vector3> tris, Vector3 center)
    {
        var verts = new Vector3[tris.Count];
        var idx = new int[tris.Count];
        for (int i = 0; i < tris.Count; i += 3)
        {
            Vector3 a = tris[i], b = tris[i + 1], c = tris[i + 2];
            Vector3 n = Vector3.Cross(b - a, c - a);
            if (Vector3.Dot(n, (a + b + c) / 3f - center) < 0f) { var tmp = b; b = c; c = tmp; }
            verts[i] = a; verts[i + 1] = b; verts[i + 2] = c;
            idx[i] = i; idx[i + 1] = i + 1; idx[i + 2] = i + 2;
        }
        var m = new Mesh { vertices = verts, triangles = idx };
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    static Mesh SaveMesh(string key, Mesh mesh)
    {
        string folder = MaterialsFolder + "/Meshes";
        EnsureFolder(folder);
        string path = $"{folder}/{key}.asset";
        var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing != null) { meshes[key] = existing; return existing; }
        mesh.name = key;
        AssetDatabase.CreateAsset(mesh, path);
        meshes[key] = mesh;
        return mesh;
    }

    static GameObject MeshObj(Mesh mesh, Transform parent, string name, Vector3 localPos, Vector3 localScale, Color color,
                              bool collider = false, Vector3 euler = default)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.Euler(euler);
        go.transform.localScale = localScale;
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = Mat(color, 0.1f);
        if (collider) go.AddComponent<MeshCollider>().sharedMesh = mesh;
        return go;
    }

    // Texture generata via codice e salvata come PNG (aurora, stelle, fiocchi di neve)
    static Texture2D MakeTexture(string name, int w, int h, System.Func<float, float, Color> pixel, TextureWrapMode wrap)
    {
        var px = new Color[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                px[y * w + x] = pixel((x + 0.5f) / w, (y + 0.5f) / h);
        return SaveTexture(name, w, h, px, wrap);
    }

    static Texture2D SaveTexture(string name, int w, int h, Color[] px, TextureWrapMode wrap)
    {
        EnsureFolder(MaterialsFolder);
        string path = $"{MaterialsFolder}/{name}.png";
        var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (existing != null) return existing;
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        t.SetPixels(px);
        File.WriteAllBytes(path, t.EncodeToPNG());
        Object.DestroyImmediate(t);
        AssetDatabase.ImportAsset(path);
        if (AssetImporter.GetAtPath(path) is TextureImporter imp)
        {
            imp.alphaIsTransparency = true;
            imp.wrapMode = wrap;
            imp.mipmapEnabled = false;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    // ================================================================= HELPERS
    static void LoadModels()
    {
        models = new Dictionary<string, GameObject>();
        var rank = new Dictionary<string, int>();
        string[] pref = { ".fbx", ".prefab", ".obj", ".glb", ".gltf" };
        foreach (var guid in AssetDatabase.FindAssets("t:GameObject", new[] { ModelsFolder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            int r = System.Array.IndexOf(pref, Path.GetExtension(path).ToLowerInvariant());
            if (r < 0) continue;
            string name = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
            if (rank.TryGetValue(name, out int old) && old <= r) continue;
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (go == null) continue;
            models[name] = go;
            rank[name] = r;
        }
        Debug.Log($"[Winter] Trovati {models.Count} modelli in {ModelsFolder}");
    }

    static GameObject FindModel(string[] names)
    {
        foreach (var n in names)
            if (models.TryGetValue(n.ToLowerInvariant(), out var go)) return go;
        return null;
    }

    // Il telo della bandiera Kenney ha le facce solo davanti: da dietro sparisce e resta solo l'asta.
    // Una copia del materiale con "Render Face: Both" lo fa vedere da tutti e due i lati.
    static void DoubleSidedFlag(GameObject flag)
    {
        if (flag == null || !flag.TryGetComponent<Renderer>(out var r) || r.sharedMaterial == null) return;
        string path = MaterialsFolder + "/WV_FlagDoubleSided.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            EnsureFolder(MaterialsFolder);
            mat = new Material(r.sharedMaterial) { name = "WV_FlagDoubleSided" };
            AssetDatabase.CreateAsset(mat, path);
        }
        if (mat.HasProperty("_Cull")) mat.SetFloat("_Cull", (float)CullMode.Off);
        mat.doubleSidedGI = true;
        EditorUtility.SetDirty(mat);
        r.sharedMaterial = mat;
    }

    // recolor: 0 = colori originali, 1 = invernale (prato -> neve), 2 = erba secca (verde -> paglia)
    static GameObject Kenney(string[] names, Transform parent, Vector3 pos, float yaw = 0f, float scale = 1f,
                             bool collider = true, int recolor = 0)
    {
        var go = KenneyOptional(names, parent, pos, yaw, scale, collider, recolor);
        if (go != null) return go;
        Debug.LogWarning($"[Winter] Modello mancante: {names[0]} (segnaposto creato)");
        string n = names[0];
        Vector3 size =
            n.StartsWith("platform") ? new Vector3(2f, 0.55f, 2f) :
            n.Contains("coin") && !n.Contains("block") ? new Vector3(0.4f, 0.4f, 0.1f) :
            n.Contains("flag") ? new Vector3(0.1f, 1.24f, 0.1f) :
            Vector3.one;
        return Prim(PrimitiveType.Cube, parent, "MISSING_" + n, pos + Vector3.up * size.y / 2f, size * scale,
                    new Color32(255, 80, 200, 255), collider, new Vector3(0f, yaw, 0f));
    }

    static GameObject KenneyOptional(string[] names, Transform parent, Vector3 pos, float yaw = 0f, float scale = 1f,
                                     bool collider = false, int recolor = 0)
    {
        var asset = FindModel(names);
        if (asset == null) return null;
        var go = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        go.transform.localScale = Vector3.one * scale;
        if (collider)
            foreach (var mf in go.GetComponentsInChildren<MeshFilter>())
                if (mf.GetComponent<Collider>() == null)
                    mf.gameObject.AddComponent<MeshCollider>().sharedMesh = mf.sharedMesh;
        if (recolor > 0 && RecolorKenney)
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++) mats[i] = WinterMaterial(mats[i], recolor == 2);
                r.sharedMaterials = mats;
            }
        return go;
    }

    // ---------------------------------------------------------------- recolor (palette invernale)
    static Material WinterMaterial(Material src, bool straw)
    {
        if (src == null) return null;
        string key = (straw ? "Straw_" : "Winter_") + src.name;
        if (winterMaterials.TryGetValue(key, out var cached)) return cached;
        EnsureFolder(MaterialsFolder);
        string path = $"{MaterialsFolder}/{(straw ? "Straw" : "Winter")}_{Safe(src.name)}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(src);
            var tex = src.mainTexture;
            var wt = tex != null ? WinterTexture(tex, straw) : null;
            if (wt != null) m.mainTexture = wt;
            else m.color = Recolor(src.color, straw);
            AssetDatabase.CreateAsset(m, path);
        }
        winterMaterials[key] = m;
        return m;
    }

    static Texture2D WinterTexture(Texture src, bool straw)
    {
        string srcPath = AssetDatabase.GetAssetPath(src);
        string key = srcPath + (straw ? "|straw" : "|winter");
        if (winterTextures.TryGetValue(key, out var cached)) return cached;
        string outPath = $"{MaterialsFolder}/{Path.GetFileNameWithoutExtension(srcPath)}_{(straw ? "straw" : "winter")}.png";
        var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(outPath);
        if (existing != null) { winterTextures[key] = existing; return existing; }
        if (string.IsNullOrEmpty(srcPath) || !File.Exists(srcPath)) { winterTextures[key] = null; return null; }

        var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!t.LoadImage(File.ReadAllBytes(srcPath))) { winterTextures[key] = null; return null; }
        var px = t.GetPixels32();
        for (int i = 0; i < px.Length; i++)
        {
            byte a = px[i].a;
            Color32 c = Recolor(px[i], straw);
            c.a = a;
            px[i] = c;
        }
        t.SetPixels32(px);
        File.WriteAllBytes(outPath, t.EncodeToPNG());
        Object.DestroyImmediate(t);
        AssetDatabase.ImportAsset(outPath);
        var srcImp = AssetImporter.GetAtPath(srcPath) as TextureImporter;
        var outImp = AssetImporter.GetAtPath(outPath) as TextureImporter;
        if (srcImp != null && outImp != null)
        {
            outImp.filterMode = srcImp.filterMode;
            outImp.mipmapEnabled = srcImp.mipmapEnabled;
            outImp.sRGBTexture = srcImp.sRGBTexture;
            outImp.textureCompression = srcImp.textureCompression;
            outImp.SaveAndReimport();
        }
        var result = AssetDatabase.LoadAssetAtPath<Texture2D>(outPath);
        winterTextures[key] = result;
        return result;
    }

    static Color Recolor(Color c, bool straw)
    {
        Color.RGBToHSV(c, out float h, out float s, out float v);
        h *= 360f;
        if (s < 0.3f) { float l = Mathf.Min(1f, v * 1.3f + 0.1f); return new Color(0.5f * l, 0.54f * l, 0.7f * l, c.a); }   // grigio -> pietra blu
        if (h >= 90f && h <= 175f) return straw ? Tint(Straw, 0.8f, v, c.a) : Tint(Snow, 0.8f, v, c.a);                                  // verde -> neve (o paglia)
        if (h >= 240f && h <= 300f) return Tint(Stones[1], 0.6f, v, c.a);                                                         // viola -> pietra
        if (h < 60f) return Tint(Wood, 0.75f, v, c.a);                                                                             // marrone/giallo -> legno
        if (h > 300f) return Tint(Red, 0.8f, v, c.a);                                                                              // rosa/rosso -> rosso
        if (h > 175f && h < 240f) return Tint(Ice, 0.85f, v, c.a);                                                                 // blu -> ghiaccio
        return c;
    }

    static Color Tint(Color32 b, float refV, float v, float alpha)
    {
        float k = v / refV;
        Color bc = b;
        return new Color(Mathf.Min(1f, bc.r * k), Mathf.Min(1f, bc.g * k), Mathf.Min(1f, bc.b * k), alpha);
    }

    // ---------------------------------------------------------------- primitives & materials
    static Transform Group(string name, Transform parent = null)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent != null ? parent : root, false);
        return t;
    }

    static Transform Prop(Transform parent, string name, Vector3 pos, float yaw)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.localPosition = pos;
        t.localRotation = Quaternion.Euler(0f, yaw, 0f);
        return t;
    }

    static GameObject Prim(PrimitiveType type, Transform parent, string name, Vector3 localPos, Vector3 localScale,
                           Color color, bool keepCollider = false, Vector3 euler = default)
        => PrimM(type, parent, name, localPos, localScale, Mat(color), keepCollider, euler);

    static GameObject PrimM(PrimitiveType type, Transform parent, string name, Vector3 localPos, Vector3 localScale,
                            Material material, bool keepCollider = false, Vector3 euler = default)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.Euler(euler);
        go.transform.localScale = localScale;
        go.GetComponent<Renderer>().sharedMaterial = material;
        if (!keepCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
        else if (type == PrimitiveType.Cylinder)
        {
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.AddComponent<MeshCollider>().sharedMesh = go.GetComponent<MeshFilter>().sharedMesh;
        }
        return go;
    }

    static Material NewLit(Color c, float smoothness)
    {
        bool srp = GraphicsSettings.currentRenderPipeline != null;
        var shader = srp ? Shader.Find("Universal Render Pipeline/Lit") : Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Standard");
        var m = new Material(shader);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);
        return m;
    }

    static Material Cached(string key, System.Func<Material> make)
    {
        if (materials.TryGetValue(key, out var m)) return m;
        EnsureFolder(MaterialsFolder);
        string path = $"{MaterialsFolder}/{key}.mat";
        m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = make(); AssetDatabase.CreateAsset(m, path); }
        materials[key] = m;
        return m;
    }

    static Material Mat(Color c, float smoothness = 0.15f) =>
        Cached($"WV_{ColorUtility.ToHtmlStringRGB(c)}_{Mathf.RoundToInt(smoothness * 100)}", () => NewLit(c, smoothness));

    static Material MatEmissive(Color c, Color emission, float smoothness) =>
        Cached($"WV_EM_{ColorUtility.ToHtmlStringRGB(c)}_{ColorUtility.ToHtmlStringRGB(emission)}", () =>
        {
            var m = NewLit(c, smoothness);
            m.EnableKeyword("_EMISSION");
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", emission);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            return m;
        });

    // Materiale semitrasparente non illuminato (fumo dei camini)
    static Material MatTransparent(string name, Color c) =>
        Cached("WV_T_" + name, () => new Material(Shader.Find("Sprites/Default")) { color = c });

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    static string Safe(string s)
    {
        foreach (char ch in Path.GetInvalidFileNameChars()) s = s.Replace(ch, '_');
        return s.Replace(' ', '_');
    }

    static float Rand(float a, float b) => a + (float)rng.NextDouble() * (b - a);
}