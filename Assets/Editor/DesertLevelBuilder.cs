// DesertLevelBuilder.cs  —  livello "Valley of Falls"
// Mettilo in:  Assets/Editor/DesertLevelBuilder.cs   (accanto a SolarpunkLevelBuilder.cs)
// Menu:        Tools > Build Desert Level (Valley of Falls)
//
// Un canyon di arenaria rossa: il percorso salta tra pinnacoli di roccia (mesas) usando gli
// stessi pezzi Kenney del livello precedente (piattaforme, mattoni, monete, bandiera, erba),
// ricolorati con la palette del deserto. Sul fondo del canyon scorre un canale turchese
// alimentato da due cascate. Ponti di corda, mercato con tende colorate, cupole-serra con
// cactus in fiore, case solari bianche, una torre del vento e un arco-tempio prima della bandiera.
// Niente treno. Le forme che non esistono nel kit sono fatte con primitive (cubi, cilindri, sfere).
// Se un modello Kenney manca compare un segnaposto rosa "MISSING_<nome>".

using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class DesertLevelBuilder
{
    // ---------------------------------------------------------------- settings
    const string ModelsFolder = "Assets/Art/Platform/Models";
    const string MaterialsFolder = "Assets/Art/Platform/Materials/Desert";
    const string RootName = "Valley of Falls Level";
    const string OtherLevelName = "Solarpunk Level";   // se c'e', lo script propone di disattivarlo
    const float LevelScale = 2f;                        // pezzi Kenney piccoli, Character alto 2 m
    const string GroundObjectName = "Grass Block";      // il fondo del canyon viene messo 5 cm sopra questo pavimento
    const bool AlignToCamera = true;                    // percorso nella direzione della camera, spawn sotto il personaggio
    const float LevelYaw = -90f;                        // usato solo se AlignToCamera = false
    const string CharacterObjectName = "Platform Character";
    const float LevelHeight = 0.65f;                    // usato solo se il Grass Block non c'e'
    const bool RecolorKenney = true;                    // ricolora i pezzi Kenney con la palette del deserto
    const bool ApplyLighting = true;                    // sole caldo, luce color pesca, foschia

    // ---------------------------------------------------------------- palette
    static readonly Color32[] Strata =
    {
        new Color32(196, 110, 74, 255), new Color32(214, 140, 96, 255), new Color32(176, 92, 62, 255),
        new Color32(226, 160, 112, 255), new Color32(188, 120, 84, 255),
    };
    static readonly Color32 Sand = new Color32(232, 196, 140, 255);
    static readonly Color32 SandLight = new Color32(240, 212, 164, 255);
    static readonly Color32 SandDark = new Color32(214, 170, 112, 255);
    static readonly Color32 MesaTop = new Color32(236, 200, 146, 255);
    static readonly Color32 Turquoise = new Color32(64, 214, 200, 255);
    static readonly Color32 CanalStone = new Color32(204, 168, 124, 255);
    static readonly Color32 CactusGreen = new Color32(92, 150, 84, 255);
    static readonly Color32 CactusLight = new Color32(120, 172, 96, 255);
    static readonly Color32 Sage = new Color32(150, 168, 92, 255);
    static readonly Color32 PalmGreen = new Color32(104, 160, 64, 255);
    static readonly Color32 PalmTrunk = new Color32(150, 108, 70, 255);
    static readonly Color32 Wood = new Color32(170, 118, 72, 255);
    static readonly Color32 Rope = new Color32(214, 186, 140, 255);
    static readonly Color32 White = new Color32(246, 242, 234, 255);
    static readonly Color32 Cream = new Color32(238, 224, 196, 255);
    static readonly Color32 Adobe = new Color32(226, 190, 140, 255);
    static readonly Color32 SolarBlue = new Color32(40, 78, 160, 255);
    static readonly Color32 Glass = new Color32(44, 62, 72, 255);
    static readonly Color32 Terracotta = new Color32(184, 96, 62, 255);
    static readonly Color32[] Cloth =
    {
        new Color32(200, 70, 112, 255), new Color32(236, 122, 62, 255),
        new Color32(132, 82, 166, 255), new Color32(244, 186, 72, 255),
    };
    static readonly Color32[] Blooms =
    {
        new Color32(246, 120, 150, 255), new Color32(244, 162, 48, 255),
        new Color32(255, 214, 90, 255), new Color32(250, 242, 230, 255),
    };

    // Fondo del canyon (coordinate interne al livello). E' molto piu' in basso della cima dei pinnacoli:
    // il percorso corre sospeso, e se si cade si finisce sul fondo, sulla sabbia.
    const float GroundY = -3.5f;

    // Pinnacoli di roccia: centro (x, y, z) e raggio. La cima e' a y + 0.5, come le isole di Verdant Ruins.
    struct Mesa
    {
        public Vector3 c; public float r;
        public Mesa(float x, float y, float z, float radius) { c = new Vector3(x, y, z); r = radius; }
        public float Top => c.y + 0.5f;
    }
    static readonly Mesa[] Mesas =
    {
        new Mesa(0f, 0f, 0f, 2.4f),        // 0 partenza
        new Mesa(5.2f, 0f, 0.6f, 2.2f),    // 1 mercato
        new Mesa(10f, 1f, 3.8f, 2.5f),     // 2 cupola + rovina di mattoni
        new Mesa(9.8f, 1f, -2.4f, 2.0f),   // 3 casa solare
        new Mesa(14.8f, 1f, 6.3f, 2.2f),   // 4 grande cupola-serra
        new Mesa(4f, 2f, 9.5f, 2.4f),      // 5 torre del vento (la piu' alta, vista sulle cascate)
        new Mesa(18.5f, 3f, 0.5f, 2.6f),   // 6 arco-tempio e bandiera
    };

    // Risalite: "canyon piu' bassi" a gradini (0.8 di dislivello l'uno dall'altro), collegati da
    // passerelle di legno in salita sotto i 30 gradi. Chi cade sul fondo le usa per tornare sul percorso.
    // In ordine dal fondo verso l'alto. Cima di ogni gradino = y + 0.5.
    static readonly Mesa[] WestSteps =      // fino al pinnacolo di partenza
    {
        new Mesa(-5f, -3.2f, -7f, 0.9f), new Mesa(-7.5f, -2.4f, -5.5f, 0.9f),
        new Mesa(-6.6f, -1.6f, -2.7f, 0.9f), new Mesa(-3.6f, -0.8f, -2.7f, 0.9f),
    };
    static readonly Mesa[] EastSteps =      // fino al pinnacolo della casa solare
    {
        new Mesa(22.4f, -3.2f, -3.6f, 0.9f), new Mesa(21.2f, -2.4f, -6.3f, 0.9f), new Mesa(18.4f, -1.6f, -7.4f, 0.9f),
        new Mesa(15.6f, -0.8f, -6.4f, 0.9f), new Mesa(12.8f, 0f, -5.2f, 0.9f),
    };
    static readonly Vector2 WestStart = new Vector2(-2.4f, -8.4f), EastStart = new Vector2(24.4f, -1.0f);

    // Canale turchese sul fondo del canyon: dalla cascata di sinistra a quella di destra
    static readonly Vector2[] Canal =
    {
        new Vector2(12f, 14.2f), new Vector2(13.2f, 11f), new Vector2(12.4f, 8.8f), new Vector2(7.6f, 6.8f),
        new Vector2(7.4f, 2.6f), new Vector2(7.5f, -0.6f), new Vector2(6f, -4f), new Vector2(7.5f, -8.4f),
    };
    const float CliffLeftZ = 16.8f, CliffRightZ = -11f;   // pareti del canyon ai due lati del percorso
    // Cascate: dalle pareti del canyon (posizione x) e dai pinnacoli (indice + direzione verso l'esterno).
    static readonly float[] FallsLeft = { 12f, 5f, 19.6f };     // parete di fondo
    static readonly float[] FallsRight = { 7.5f, 1.4f };         // parete vicina
    static readonly int[] MesaFallIndex = { 5, 6 };              // torre del vento, tempio
    static readonly Vector2[] MesaFallDir = { new Vector2(-0.85f, 0.5f), new Vector2(0.6f, 0.8f) };

    // ---------------------------------------------------------------- state
    static Dictionary<string, GameObject> models;
    static Dictionary<string, Material> materials;
    static Dictionary<Material, Material> desertMaterials;
    static Dictionary<Texture, Texture2D> desertTextures;
    static System.Random rng;
    static Transform root;
    static Transform spawnPoint;
    static Material waterMat, fallMat, foamMat, glassMat, glowMat;

    [MenuItem("Tools/Build Desert Level (Valley of Falls)")]
    public static void Build()
    {
        if (!AssetDatabase.IsValidFolder(ModelsFolder))
        {
            EditorUtility.DisplayDialog("Valley of Falls", "Cartella non trovata:\n" + ModelsFolder +
                "\n\nControlla il percorso in cima allo script (ModelsFolder).", "OK");
            return;
        }
        var existing = GameObject.Find(RootName);
        if (existing != null)
        {
            if (!EditorUtility.DisplayDialog("Valley of Falls",
                    "Nella scena c'e' gia' \"" + RootName + "\". Vuoi sostituirlo?", "Sostituisci", "Annulla"))
                return;
            Undo.DestroyObjectImmediate(existing);
        }
        var other = GameObject.Find(OtherLevelName);
        if (other != null && EditorUtility.DisplayDialog("Valley of Falls",
                "Nella scena c'e' anche \"" + OtherLevelName + "\": i due livelli finirebbero uno sopra l'altro.\n" +
                "Lo disattivo? Puoi riattivarlo quando vuoi dalla spunta nell'Inspector.", "Disattiva", "Lascia attivo"))
        {
            Undo.RecordObject(other, "Hide " + OtherLevelName);
            other.SetActive(false);
        }

        LoadModels();
        materials = new Dictionary<string, Material>();
        desertMaterials = new Dictionary<Material, Material>();
        desertTextures = new Dictionary<Texture, Texture2D>();
        rng = new System.Random(23);
        waterMat = MatEmissive(Turquoise, new Color(0.12f, 0.5f, 0.46f), 0.85f);
        fallMat = MatEmissive(new Color32(150, 232, 226, 255), new Color(0.22f, 0.55f, 0.52f), 0.7f);
        foamMat = Mat(White, 0.3f);
        glassMat = MatGlass(new Color(0.78f, 0.96f, 0.95f, 0.3f));
        glowMat = MatEmissive(Turquoise, new Color(0.25f, 0.85f, 0.8f), 0.5f);

        var rootGo = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(rootGo, "Build Valley of Falls");
        root = rootGo.transform;

        BuildLevel();
        root.localScale = Vector3.one * LevelScale;
        PlaceLevel(ComputeLevelHeight());
        if (ApplyLighting) SetupLighting();

        EditorSceneManager.MarkSceneDirty(rootGo.scene);
        Selection.activeGameObject = rootGo;
        AssetDatabase.SaveAssets();
        Debug.Log("[Desert] Livello Valley of Falls creato.");
    }

    // ================================================================= LEVEL
    static void BuildLevel()
    {
        Transform ground = Group("Ground"), water = Group("Water"), cliffs = Group("Canyon Walls"),
                  mesas = Group("Mesas"), plats = Group("Platforms"), bridges = Group("Rope Bridges"),
                  coins = Group("Coins"), nature = Group("Nature"), village = Group("Village"),
                  energy = Group("Energy"), gameplay = Group("Gameplay");

        // --- fondo del canyon: sabbia e dune
        Prim(PrimitiveType.Cube, ground, "Sand", new Vector3(9f, GroundY - 0.05f, 3f), new Vector3(40f, 0.1f, 34f), Sand, true);
        for (int k = 0, guard = 0; k < 26 && guard < 500; guard++)
        {
            float x = Rand(-8f, 26f), z = Rand(-9f, 14f);
            if (!Free(x, z, 2.6f)) continue;
            Prim(PrimitiveType.Sphere, ground, "Dune", new Vector3(x, GroundY, z),
                 new Vector3(Rand(2.5f, 5f), Rand(0.4f, 0.9f), Rand(2f, 4f)), rng.NextDouble() < 0.5 ? SandLight : SandDark,
                 false, new Vector3(0f, Rand(0f, 180f), 0f));
            k++;
        }

        // --- canale turchese
        for (int i = 0; i < Canal.Length - 1; i++)
        {
            Vector2 a = Canal[i], b = Canal[i + 1];
            Vector2 mid = (a + b) / 2f;
            float len = (b - a).magnitude;
            float yaw = Mathf.Atan2(b.x - a.x, b.y - a.y) * Mathf.Rad2Deg;
            Prim(PrimitiveType.Cube, water, "Canal Edge", new Vector3(mid.x, GroundY + 0.02f, mid.y), new Vector3(1.7f, 0.06f, len), CanalStone, false, new Vector3(0f, yaw, 0f));
            PrimM(PrimitiveType.Cube, water, "Canal Water", new Vector3(mid.x, GroundY + 0.04f, mid.y), new Vector3(1.2f, 0.06f, len), waterMat, false, new Vector3(0f, yaw, 0f));
        }
        foreach (var p in Canal)   // giunture arrotondate
        {
            Prim(PrimitiveType.Cylinder, water, "Canal Bend", new Vector3(p.x, GroundY + 0.02f, p.y), new Vector3(1.7f, 0.03f, 1.7f), CanalStone);
            PrimM(PrimitiveType.Cylinder, water, "Canal Bend Water", new Vector3(p.x, GroundY + 0.04f, p.y), new Vector3(1.2f, 0.035f, 1.2f), waterMat);
        }

        // --- pareti del canyon con le cascate
        var left = BuildCliff(cliffs, "Canyon Wall Left", CliffLeftZ, FallsLeft);
        var right = BuildCliff(cliffs, "Canyon Wall Right", CliffRightZ, FallsRight);
        foreach (float x in FallsLeft) Waterfall(water, new Vector3(x, GroundY + 11f, CliffLeftZ - 1.5f), new Vector2(0f, -1f), 1.6f);
        foreach (float x in FallsRight) Waterfall(water, new Vector3(x, GroundY + 11f, CliffRightZ + 1.5f), new Vector2(0f, 1f), 1.6f);
        // case solari bianche sulla parete di destra, come nella reference
        foreach (var seg in right)
            if ((seg.x > 14f && seg.x < 16f) || (seg.x > 20f && seg.x < 21f)) { SolarHouse(energy, new Vector3(seg.x, GroundY + seg.h, CliffRightZ), 0.9f); }
        foreach (var seg in left)
            if (seg.x > -2f && seg.x < 4f) { SolarHouse(energy, new Vector3(seg.x, GroundY + seg.h, CliffLeftZ), 0.8f); }

        // --- pinnacoli (e le due cascate che cadono dalla loro cima)
        foreach (var m in Mesas) BuildMesa(mesas, m);
        for (int i = 0; i < MesaFallIndex.Length; i++) MesaWaterfall(water, Mesas[MesaFallIndex[i]], MesaFallDir[i].normalized);

        // --- risalite dal fondo del canyon
        var climbs = Group("Climb Back Routes");
        BuildClimbRoute(Group("West Climb", climbs), WestStart, WestSteps, Mesas[0]);
        BuildClimbRoute(Group("East Climb", climbs), EastStart, EastSteps, Mesas[3]);

        // --- piattaforme Kenney (percorso principale)
        Kenney(new[] { "platform" }, plats, new Vector3(7.6f, 0.5f, 2.2f), recolor: true);              // sopra il canale
        Kenney(new[] { "platform" }, plats, new Vector3(7.6f, 0.55f, -1.2f), recolor: true);            // verso la casa solare
        Kenney(new[] { "platform-medium", "platform" }, plats, new Vector3(14.5f, 2f, 1.8f), recolor: true);
        Kenney(new[] { "platform-falling", "platform" }, plats, new Vector3(16.3f, 2.6f, -0.6f), recolor: true);
        // piccola rovina di mattoni sul pinnacolo della cupola
        for (int k = 0; k < 3; k++)
            Kenney(new[] { "brick" }, plats, new Vector3(9f + k, 1.5f, 5.5f));
        Kenney(new[] { "block-coin", "brick" }, plats, new Vector3(10f, 2.5f, 5.5f));

        // --- ponti di corda (percorsi alternativi)
        BridgeBetween(bridges, Mesas[0], Mesas[5]);   // partenza -> torre del vento (sale)
        BridgeBetween(bridges, Mesas[2], Mesas[4]);   // cupola -> grande serra

        // --- spawn + traguardo
        var spawn = new GameObject("PlayerSpawn").transform;
        spawn.SetParent(gameplay, false);
        spawn.localPosition = new Vector3(-1f, 0.6f, 0.6f);
        spawnPoint = spawn;
        TempleArch(village, new Vector3(17.2f, 3.5f, -0.2f));   // si passa sotto l'arco per arrivare alla bandiera
        var flag = Kenney(new[] { "flag" }, gameplay, new Vector3(19.6f, 3.5f, 1f), -30f, 1.2f, collider: false);
        SolarpunkLevelBuilder.FlagGoal(flag);   // toccando la bandiera si accende lo switch "Good" -> livello vinto
        SolarpunkLevelBuilder.DoubleSidedFlag(flag);   // il telo si vede anche da dietro

        // --- monete (10)
        Vector3[] coinPos =
        {
            new Vector3(1.2f, .5f, .2f),        // 01 pinnacolo di partenza
            new Vector3(4.009f, .5f, .178f),    // 02 mercato
            new Vector3(7.6f, 1.05f, 2.2f),     // 03 piattaforma sopra il canale
            new Vector3(10f, 1.5f, 2.6f),       // 04 pinnacolo della cupola
            new Vector3(14.666f, 2.55f, 1.704f), // 05 piattaforma verso il tempio
            new Vector3(16.3f, 3.665f, -0.6f),  // 06 ultima piattaforma prima del tempio
            new Vector3(2f, 1.55f, 4.75f),      // 07 a meta' del ponte di corda verso la torre
            new Vector3(3.6f, 2.5f, 10.8f),     // 08 cima della torre del vento
            new Vector3(14.8f, 1.5f, 7.8f),     // 09 accanto alla grande serra
            new Vector3(9.8f, 1.5f, -1.6f),     // 10 casa solare
        };
        var coinType = System.Type.GetType("Coin, Assembly-CSharp");
        if (coinType == null)
            Debug.LogWarning("[Desert] Script 'Coin' non trovato: le monete non saranno raccoglibili. Metti Coin.cs e CoinCounter.cs in Assets/Scripts.");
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

        // --- villaggio
        MarketStall(village, new Vector3(5.6f, 0.5f, -0.6f), 10f, Cloth[0]);
        MarketStall(village, new Vector3(6.1f, 0.5f, 1.6f), -15f, Cloth[1]);
        MarketStall(village, new Vector3(4.2f, 0.5f, 2.3f), 30f, Cloth[2]);
        for (int k = 0; k < 4; k++)
        {
            var p = new Vector3(4.2f + Rand(-0.9f, 0.9f), 0.5f, -0.8f + Rand(-0.5f, 0.5f));
            if (KenneyOptional(new[] { "crate", "crate-item", "crate-strong" }, village, p, Rand(0f, 90f), 0.6f, true, true) == null)
                Prim(PrimitiveType.Cube, village, "Crate", p + Vector3.up * 0.25f, Vector3.one * 0.5f, Wood, true, new Vector3(0f, Rand(0f, 90f), 0f));
        }
        Dome(village, new Vector3(10.9f, 1.5f, 3.9f), 1.0f);
        Dome(village, new Vector3(14.8f, 1.5f, 6.0f), 1.3f);
        SolarHouse(village, new Vector3(9.6f, 1.5f, -2.9f), 0.9f);
        Windcatcher(village, new Vector3(4.7f, 2.5f, 9.0f));

        // --- natura
        Vector3[] cactusPos =
        {
            new Vector3(-1.4f, .5f, 1.4f), new Vector3(1.6f, .5f, -1.2f), new Vector3(10.6f, 1.5f, 1.7f),
            new Vector3(15.9f, 1.5f, 4.9f), new Vector3(16.2f, 1.5f, 7.4f), 
            new Vector3(2.9f, 2.5f, 8.9f), new Vector3(20.6f, 3.5f, -0.4f),
        };
        foreach (var p in cactusPos) Cactus(nature, p, Rand(0.8f, 1.2f));
        Vector3[] palmPos =
        {
            new Vector3(0.6f, .5f, -1.9f), new Vector3(19.8f, 3.5f, -1.1f), new Vector3(17.6f, 3.5f, 2.4f),
            new Vector3(9.2f, GroundY, 8.6f), new Vector3(5.4f, GroundY, -6.6f), new Vector3(13.6f, GroundY, 12.6f),
            new Vector3(8.6f, GroundY, -6.2f), new Vector3(11.0f, GroundY, 12.8f),
        };
        foreach (var p in palmPos) Palm(nature, p, Rand(0.9f, 1.2f));
        for (int k = 0, guard = 0; k < 10 && guard < 500; guard++)   // pinnacoli sottili decorativi sul fondo
        {
            float x = Rand(-6f, 25f), z = Rand(-8f, 13.5f);
            if (!Free(x, z, 1.6f)) continue;
            Hoodoo(nature, new Vector3(x, GroundY, z), Rand(1.8f, 4.2f));
            k++;
        }
        for (int k = 0, guard = 0; k < 14 && guard < 500; guard++)   // cactus sul fondo del canyon
        {
            float x = Rand(-6f, 25f), z = Rand(-8f, 13.5f);
            if (!Free(x, z, 0.6f)) continue;
            Cactus(nature, new Vector3(x, GroundY, z), Rand(0.7f, 1.3f));
            k++;
        }
        for (int k = 0; k < 34; k++)   // ciuffi d'erba Kenney (ricolorati: verde salvia secco)
        {
            var m = Mesas[rng.Next(Mesas.Length)];
            float a = Rand(0f, Mathf.PI * 2f), r = Rand(0.4f, m.r - 0.4f);
            KenneyOptional(new[] { rng.NextDouble() < 0.5 ? "grass" : "grass-small" }, nature,
                new Vector3(m.c.x + Mathf.Cos(a) * r, m.Top, m.c.z + Mathf.Sin(a) * r), Rand(0f, 360f), 1f, false, true);
        }
        foreach (var m in Mesas) Flowers(nature, new Vector3(m.c.x, m.Top, m.c.z), 9, m.r - 0.4f);
        Vector3[] panels = { new Vector3(5.2f, 2.5f, 10.9f), new Vector3(11.0f, 1.5f, -1.6f) };
        foreach (var p in panels) SolarPanel(energy, p, 0f);
    }

    // ================================================================= ROCKS & CANYON
    static void BuildMesa(Transform parent, Mesa m)
    {
        var t = Prop(parent, "Mesa", new Vector3(m.c.x, 0f, m.c.z), Rand(0f, 360f));
        float top = m.Top, h = top - GroundY;
        int n = Mathf.Max(3, Mathf.RoundToInt(h / 0.55f));
        float lh = (h - 0.08f) / n;
        int seed = rng.Next(Strata.Length);
        for (int i = 0; i < n; i++)
        {
            float k = (float)i / Mathf.Max(1, n - 1);
            float r = m.r * (0.84f + 0.16f * k) + Rand(-0.04f, 0.04f);   // piu' stretto alla base: si vedono i vuoti tra i pinnacoli
            Prim(PrimitiveType.Cylinder, t, "Stratum", new Vector3(Rand(-0.06f, 0.06f), GroundY + lh * (i + 0.5f), Rand(-0.06f, 0.06f)),
                 new Vector3(2f * r, lh / 2f, 2f * r), Strata[(i + seed) % Strata.Length], true);
        }
        Prim(PrimitiveType.Cylinder, t, "Top", new Vector3(0f, top - 0.04f, 0f), new Vector3(2f * m.r, 0.04f, 2f * m.r), MesaTop, true);
        for (int b = 0; b < 3; b++)
        {
            float a = Rand(0f, Mathf.PI * 2f), d = m.r * 0.9f + 0.15f;
            Prim(PrimitiveType.Sphere, t, "Boulder", new Vector3(Mathf.Cos(a) * d, GroundY + 0.15f, Mathf.Sin(a) * d),
                 new Vector3(Rand(0.5f, 0.9f), Rand(0.35f, 0.6f), Rand(0.5f, 0.8f)), Strata[rng.Next(Strata.Length)]);
        }
    }

    struct CliffSegment { public float x, h; public CliffSegment(float x, float h) { this.x = x; this.h = h; } }

    static List<CliffSegment> BuildCliff(Transform parent, string name, float z, float[] fallXs)
    {
        var g = Group(name, parent);
        var segs = new List<CliffSegment>();
        for (float x = -9f; x <= 27f; x += 2.6f)
        {
            bool fall = false;
            foreach (float fx in fallXs) if (Mathf.Abs(x - fx) < 1.5f) fall = true;
            float h = fall ? 11f : Rand(9.2f, 11.6f);
            float depth = fall ? 3f : Rand(3f, 4.2f);
            const int bands = 5;
            float bh = h / bands;
            int seed = rng.Next(Strata.Length);
            for (int b = 0; b < bands; b++)
                Prim(PrimitiveType.Cube, g, "Cliff Band", new Vector3(x + Rand(-0.12f, 0.12f), GroundY + bh * (b + 0.5f), z + (fall ? 0f : Rand(-0.15f, 0.15f))),
                     new Vector3(2.75f + Rand(0f, 0.3f), bh * 1.01f, depth - b * 0.15f), Strata[(b + seed) % Strata.Length]);
            for (int k = 0; k < 3; k++)
                Prim(PrimitiveType.Sphere, g, "Bush", new Vector3(x + Rand(-1f, 1f), GroundY + h + 0.1f, z + Rand(-1f, 1f)),
                     Vector3.one * Rand(0.4f, 0.8f), rng.NextDouble() < 0.5 ? PalmGreen : Sage);
            segs.Add(new CliffSegment(x, h));
        }
        return segs;
    }

    // Cascata che parte dal bordo "lip" e cade fino al fondo del canyon, verso "dir" (direzione orizzontale).
    static void Waterfall(Transform parent, Vector3 lip, Vector2 dir, float poolDist)
    {
        float h = lip.y - GroundY;
        // nel sistema locale +Z punta verso l'esterno, dove cade l'acqua
        var g = Prop(parent, "Waterfall", new Vector3(lip.x, GroundY, lip.z), Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg);
        PrimM(PrimitiveType.Cube, g, "Fall", new Vector3(0f, h / 2f, 0.08f), new Vector3(1.1f, h, 0.1f), fallMat);
        PrimM(PrimitiveType.Cube, g, "Fall Highlight", new Vector3(0.15f, h / 2f, 0.15f), new Vector3(0.45f, h, 0.06f), foamMat);
        Prim(PrimitiveType.Cylinder, g, "Pool Rim", new Vector3(0f, 0.03f, poolDist), new Vector3(3.9f, 0.04f, 3.9f), CanalStone);
        PrimM(PrimitiveType.Cylinder, g, "Pool", new Vector3(0f, 0.05f, poolDist), new Vector3(3.4f, 0.05f, 3.4f), waterMat);
        for (int k = 0; k < 6; k++)
            PrimM(PrimitiveType.Sphere, g, "Foam", new Vector3(Rand(-0.7f, 0.7f), 0.12f, Rand(0.3f, 0.9f)),
                  new Vector3(Rand(0.4f, 0.7f), 0.25f, Rand(0.4f, 0.7f)), foamMat);
    }

    // Cascata dalla cima di un pinnacolo: una sorgente e un ruscello portano l'acqua fino al bordo.
    static void MesaWaterfall(Transform parent, Mesa m, Vector2 dir)
    {
        float yaw = Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;
        var s = Prop(parent, "Mesa Stream", new Vector3(m.c.x + dir.x * (m.r - 0.55f), m.Top, m.c.z + dir.y * (m.r - 0.55f)), yaw);
        PrimM(PrimitiveType.Cube, s, "Stream", new Vector3(0f, 0.015f, 0f), new Vector3(0.5f, 0.03f, 1.1f), waterMat);
        PrimM(PrimitiveType.Cylinder, s, "Spring", new Vector3(0f, 0.02f, -0.55f), new Vector3(0.7f, 0.02f, 0.7f), waterMat);
        Waterfall(parent, new Vector3(m.c.x + dir.x * (m.r + 0.02f), m.Top, m.c.z + dir.y * (m.r + 0.02f)), dir, 1.6f);
    }

    // Centri delle pozze sul fondo (servono per non metterci sopra dune, guglie e cactus)
    static IEnumerable<Vector2> PoolCenters()
    {
        foreach (float x in FallsLeft) yield return new Vector2(x, CliffLeftZ - 3.1f);
        foreach (float x in FallsRight) yield return new Vector2(x, CliffRightZ + 3.1f);
        for (int i = 0; i < MesaFallIndex.Length; i++)
        {
            var m = Mesas[MesaFallIndex[i]];
            yield return new Vector2(m.c.x, m.c.z) + MesaFallDir[i].normalized * (m.r + 1.62f);
        }
    }

    static void Hoodoo(Transform parent, Vector3 pos, float h)
    {
        var t = Prop(parent, "Hoodoo", pos, Rand(0f, 360f));
        int n = Mathf.Max(3, (int)(h / 0.5f));
        float w = Rand(0.7f, 1.1f);
        int seed = rng.Next(Strata.Length);
        for (int i = 0; i < n; i++)
        {
            float k = (float)i / n;
            float wi = w * (1f - 0.45f * k) + Rand(-0.05f, 0.05f);
            Prim(PrimitiveType.Cube, t, "Rock", new Vector3(Rand(-0.06f, 0.06f), h / n * (i + 0.5f), Rand(-0.06f, 0.06f)),
                 new Vector3(wi, h / n * 1.02f, wi * Rand(0.8f, 1.1f)), Strata[(i + seed) % Strata.Length], false,
                 new Vector3(0f, Rand(-15f, 15f), Rand(-3f, 3f)));
        }
        Prim(PrimitiveType.Cube, t, "Cap", new Vector3(0f, h + 0.15f, 0f), new Vector3(w * 1.2f, 0.35f, w * 1.1f),
             Strata[seed], false, new Vector3(0f, Rand(0f, 90f), Rand(-6f, 6f)));
    }

    // ================================================================= CLIMB BACK ROUTES
    static void BuildClimbRoute(Transform parent, Vector2 start, Mesa[] steps, Mesa target)
    {
        foreach (var m in steps) BuildMesa(parent, m);
        // passerella dal fondo al primo gradino
        var first = steps[0];
        var groundPt = new Vector3(start.x, GroundY, start.y);
        var d = new Vector3(first.c.x - start.x, 0f, first.c.z - start.y).normalized;
        RopeBridge(parent, groundPt, new Vector3(first.c.x, first.Top, first.c.z) - d * (first.r - 0.3f), 1.1f);
        for (int i = 0; i < steps.Length - 1; i++) BridgeBetween(parent, steps[i], steps[i + 1]);
        BridgeBetween(parent, steps[steps.Length - 1], target);
        ClimbSign(parent, groundPt - d * 0.9f + Vector3.Cross(Vector3.up, d) * 0.9f);
    }

    // Insegna turchese luminosa alla base della risalita, visibile dal fondo del canyon
    static void ClimbSign(Transform parent, Vector3 pos)
    {
        var t = Prop(parent, "Climb Sign", pos, 0f);
        Prim(PrimitiveType.Cylinder, t, "Pole", new Vector3(0f, 0.9f, 0f), new Vector3(0.1f, 0.9f, 0.1f), Shift(Wood, -20), true);
        PrimM(PrimitiveType.Cube, t, "Banner", new Vector3(0.32f, 1.55f, 0f), new Vector3(0.6f, 0.4f, 0.04f), glowMat);
        PrimM(PrimitiveType.Sphere, t, "Lamp", new Vector3(0f, 1.9f, 0f), Vector3.one * 0.22f, glowMat);
        Prim(PrimitiveType.Cylinder, t, "Base", new Vector3(0f, 0.08f, 0f), new Vector3(0.5f, 0.08f, 0.5f), Strata[2], true);
    }

    // ================================================================= BRIDGES
    static void BridgeBetween(Transform parent, Mesa m1, Mesa m2)
    {
        var d = new Vector3(m2.c.x - m1.c.x, 0f, m2.c.z - m1.c.z).normalized;
        var a = new Vector3(m1.c.x, m1.Top, m1.c.z) + d * (m1.r - 0.3f);
        var b = new Vector3(m2.c.x, m2.Top, m2.c.z) - d * (m2.r - 0.3f);
        RopeBridge(parent, a, b, 1.1f);
    }

    static void RopeBridge(Transform parent, Vector3 a, Vector3 b, float width)
    {
        Vector3 dir = b - a;
        float len = dir.magnitude;
        var t = new GameObject("Rope Bridge").transform;
        t.SetParent(parent, false);
        t.localPosition = a;
        t.localRotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
        int planks = Mathf.CeilToInt(len / 0.3f);
        float step = len / planks;
        for (int i = 0; i < planks; i++)
            Prim(PrimitiveType.Cube, t, "Plank", new Vector3(0f, -0.03f, (i + 0.5f) * step), new Vector3(width, 0.06f, step * 0.86f),
                 i % 3 == 0 ? Shift(Wood, -14) : Wood, true, new Vector3(0f, 0f, Rand(-2f, 2f)));
        foreach (float side in new[] { -1f, 1f })
        {
            Prim(PrimitiveType.Cube, t, "Rope", new Vector3(side * width / 2f, 0.5f, len / 2f), new Vector3(0.04f, 0.04f, len), Rope);
            for (int i = 0; i < planks; i += 2)
                Prim(PrimitiveType.Cube, t, "Hanger", new Vector3(side * width / 2f, 0.25f, (i + 0.5f) * step), new Vector3(0.025f, 0.5f, 0.025f), Rope);
            foreach (float z in new[] { 0f, len })
                Prim(PrimitiveType.Cylinder, t, "Post", new Vector3(side * (width / 2f + 0.05f), 0.3f, z), new Vector3(0.1f, 0.4f, 0.1f), Shift(Wood, -20));
        }
        BridgeWalls.Straight(t, len, width);   // muretti invisibili: non si cade dai lati
    }

    // ================================================================= PROPS
    static void Cactus(Transform parent, Vector3 pos, float s)
    {
        var t = Prop(parent, "Cactus", pos, Rand(0f, 360f));
        t.localScale = Vector3.one * s;
        Color32 g = rng.NextDouble() < 0.5 ? CactusGreen : CactusLight;
        Prim(PrimitiveType.Cylinder, t, "Trunk", new Vector3(0f, 0.45f, 0f), new Vector3(0.3f, 0.45f, 0.3f), g, true);
        Prim(PrimitiveType.Sphere, t, "Top", new Vector3(0f, 0.9f, 0f), Vector3.one * 0.3f, g);
        if (rng.NextDouble() < 0.8)
        {
            Prim(PrimitiveType.Cylinder, t, "Arm", new Vector3(0.2f, 0.45f, 0f), new Vector3(0.16f, 0.12f, 0.16f), g, false, new Vector3(0f, 0f, 90f));
            Prim(PrimitiveType.Cylinder, t, "Arm Up", new Vector3(0.3f, 0.6f, 0f), new Vector3(0.16f, 0.16f, 0.16f), g);
            Prim(PrimitiveType.Sphere, t, "Arm Top", new Vector3(0.3f, 0.76f, 0f), Vector3.one * 0.16f, g);
        }
        if (rng.NextDouble() < 0.6)
        {
            Prim(PrimitiveType.Cylinder, t, "Arm", new Vector3(-0.2f, 0.32f, 0f), new Vector3(0.14f, 0.11f, 0.14f), g, false, new Vector3(0f, 0f, 90f));
            Prim(PrimitiveType.Cylinder, t, "Arm Up", new Vector3(-0.29f, 0.44f, 0f), new Vector3(0.14f, 0.13f, 0.14f), g);
            Prim(PrimitiveType.Sphere, t, "Arm Top", new Vector3(-0.29f, 0.57f, 0f), Vector3.one * 0.14f, g);
        }
        if (rng.NextDouble() < 0.7)
            Prim(PrimitiveType.Sphere, t, "Bloom", new Vector3(0f, 1.04f, 0f), Vector3.one * 0.14f, Blooms[rng.Next(Blooms.Length)]);
    }

    static void Palm(Transform parent, Vector3 pos, float s)
    {
        var t = Prop(parent, "Palm", pos, Rand(0f, 360f));
        t.localScale = Vector3.one * s;
        var trunk = Prop(t, "Trunk", Vector3.zero, 0f);
        trunk.localRotation = Quaternion.Euler(Rand(-12f, 12f), 0f, Rand(-8f, 8f));
        for (int i = 0; i < 4; i++)
            Prim(PrimitiveType.Cylinder, trunk, "Segment", new Vector3(0f, 0.25f + i * 0.5f, 0f),
                 new Vector3(0.18f - i * 0.015f, 0.25f, 0.18f - i * 0.015f), i % 2 == 0 ? PalmTrunk : Shift(PalmTrunk, 14), i == 0);
        var crown = Prop(trunk, "Crown", new Vector3(0f, 2.05f, 0f), 0f);
        for (int k = 0; k < 7; k++)
        {
            var leaf = Prop(crown, "Leaf", Vector3.zero, k * 360f / 7f + Rand(-8f, 8f));
            Prim(PrimitiveType.Cube, leaf, "Blade", new Vector3(0f, -0.1f, 0.55f), new Vector3(0.32f, 0.04f, 1.1f),
                 k % 2 == 0 ? PalmGreen : Shift(PalmGreen, 18), false, new Vector3(18f, 0f, 0f));
        }
        Prim(PrimitiveType.Sphere, crown, "Coconut", new Vector3(0.1f, -0.1f, 0.05f), Vector3.one * 0.14f, new Color32(120, 84, 52, 255));
        Prim(PrimitiveType.Sphere, crown, "Coconut", new Vector3(-0.08f, -0.12f, -0.06f), Vector3.one * 0.14f, new Color32(120, 84, 52, 255));
    }

    static void Dome(Transform parent, Vector3 pos, float r)
    {
        var t = Prop(parent, "Greenhouse Dome", pos, 0f);
        Prim(PrimitiveType.Cylinder, t, "Base Ring", new Vector3(0f, 0.06f, 0f), new Vector3(2f * r + 0.1f, 0.06f, 2f * r + 0.1f), White, true);
        PrimM(PrimitiveType.Cylinder, t, "Glow Band", new Vector3(0f, 0.13f, 0f), new Vector3(2f * r + 0.14f, 0.015f, 2f * r + 0.14f), glowMat);
        Prim(PrimitiveType.Sphere, t, "Top Cap", new Vector3(0f, 0.1f + r, 0f), Vector3.one * 0.22f, White);
        for (int k = 0; k < 3; k++)
            Cactus(t, new Vector3(Rand(-0.5f, 0.5f) * r, 0.12f, Rand(-0.5f, 0.5f) * r), Rand(0.45f, 0.65f));
        for (int k = 0; k < 8; k++)
        {
            float a = Rand(0f, Mathf.PI * 2f), d = Rand(0.2f, 0.75f) * r;
            Prim(PrimitiveType.Sphere, t, "Bloom", new Vector3(Mathf.Cos(a) * d, 0.2f, Mathf.Sin(a) * d), Vector3.one * Rand(0.14f, 0.24f), Blooms[rng.Next(Blooms.Length)]);
        }
        // il vetro per ultimo, cosi' le piante restano visibili attraverso la trasparenza
        PrimM(PrimitiveType.Sphere, t, "Glass", new Vector3(0f, 0.1f, 0f), Vector3.one * 2f * r, glassMat);
    }

    static void SolarHouse(Transform parent, Vector3 pos, float r)
    {
        var t = Prop(parent, "Solar House", pos, Rand(0f, 360f));
        Prim(PrimitiveType.Cylinder, t, "Walls", new Vector3(0f, 0.45f, 0f), new Vector3(2f * r, 0.45f, 2f * r), White, true);
        Prim(PrimitiveType.Cylinder, t, "Window Band", new Vector3(0f, 0.38f, 0f), new Vector3(2f * r + 0.02f, 0.07f, 2f * r + 0.02f), Glass);
        PrimM(PrimitiveType.Cylinder, t, "Glow Band", new Vector3(0f, 0.6f, 0f), new Vector3(2f * r + 0.04f, 0.02f, 2f * r + 0.04f), glowMat);
        Prim(PrimitiveType.Cylinder, t, "Roof", new Vector3(0f, 0.92f, 0f), new Vector3(2f * r + 0.12f, 0.04f, 2f * r + 0.12f), Cream, true);
        Prim(PrimitiveType.Cube, t, "Roof Solar", new Vector3(-0.25f * r, 1.06f, 0f), new Vector3(0.7f * r, 0.04f, 1.1f * r), SolarBlue, false, new Vector3(0f, 0f, 20f));
        Prim(PrimitiveType.Cube, t, "Roof Solar", new Vector3(0.35f * r, 1.06f, 0f), new Vector3(0.5f * r, 0.04f, 1.1f * r), SolarBlue, false, new Vector3(0f, 0f, -20f));
        for (int k = 0; k < 3; k++)
            Prim(PrimitiveType.Sphere, t, "Roof Plant", new Vector3(Rand(-0.6f, 0.6f) * r, 1.0f, Rand(-0.6f, 0.6f) * r), Vector3.one * Rand(0.18f, 0.3f), PalmGreen);
    }

    static void SolarPanel(Transform parent, Vector3 pos, float yaw)
    {
        var s = Prop(parent, "Solar Panel", pos, yaw);
        Prim(PrimitiveType.Cube, s, "Post", new Vector3(-0.4f, 0.17f, 0f), new Vector3(0.05f, 0.34f, 0.05f), new Color32(110, 110, 112, 255));
        Prim(PrimitiveType.Cube, s, "Post", new Vector3(0.4f, 0.17f, 0f), new Vector3(0.05f, 0.34f, 0.05f), new Color32(110, 110, 112, 255));
        Prim(PrimitiveType.Cube, s, "Panel", new Vector3(0f, 0.38f, 0f), new Vector3(1.3f, 0.06f, 0.8f), SolarBlue, true, new Vector3(-25f, 0f, 0f));
    }

    static void Windcatcher(Transform parent, Vector3 pos)
    {
        var t = Prop(parent, "Windcatcher", pos, 20f);
        Prim(PrimitiveType.Cube, t, "Tower", new Vector3(0f, 1.2f, 0f), new Vector3(0.9f, 2.4f, 0.9f), Adobe, true);
        Prim(PrimitiveType.Cube, t, "Cap", new Vector3(0f, 2.5f, 0f), new Vector3(1.1f, 0.2f, 1.1f), Cream);
        foreach (var dir in new[] { Vector3.forward, Vector3.back, Vector3.left, Vector3.right })
            for (int k = -1; k <= 1; k++)
            {
                var side = Vector3.Cross(Vector3.up, dir) * (k * 0.22f);
                Prim(PrimitiveType.Cube, t, "Vent", new Vector3(0f, 2.0f, 0f) + dir * 0.46f + side,
                     dir.x != 0f ? new Vector3(0.02f, 0.7f, 0.12f) : new Vector3(0.12f, 0.7f, 0.02f), Shift(Terracotta, -40));
            }
        Prim(PrimitiveType.Cube, t, "House", new Vector3(0.95f, 0.4f, 0f), new Vector3(1.4f, 0.8f, 1.1f), Adobe, true);
        Prim(PrimitiveType.Cube, t, "Door", new Vector3(1.66f, 0.28f, 0f), new Vector3(0.02f, 0.55f, 0.35f), Turquoise);
        Prim(PrimitiveType.Cube, t, "Roof", new Vector3(0.95f, 0.83f, 0f), new Vector3(1.5f, 0.06f, 1.2f), Cream);
    }

    static void TempleArch(Transform parent, Vector3 pos)
    {
        var t = Prop(parent, "Temple Arch", pos, 0f);
        Color32 stone = new Color32(238, 220, 186, 255);
        foreach (float z in new[] { -1.15f, 1.15f })
        {
            Prim(PrimitiveType.Cube, t, "Pillar", new Vector3(0f, 1.0f, z), new Vector3(0.55f, 2.0f, 0.55f), stone, true);
            Prim(PrimitiveType.Cube, t, "Pillar Accent", new Vector3(0f, 1.6f, z), new Vector3(0.58f, 0.12f, 0.58f), Turquoise);
            Prim(PrimitiveType.Cube, t, "Pillar Base", new Vector3(0f, 0.1f, z), new Vector3(0.7f, 0.2f, 0.7f), Adobe);
            Prim(PrimitiveType.Cube, t, "Top Block", new Vector3(0f, 2.62f, z * 0.8f), new Vector3(0.45f, 0.3f, 0.45f), stone);
        }
        Prim(PrimitiveType.Cube, t, "Lintel", new Vector3(0f, 2.22f, 0f), new Vector3(0.7f, 0.45f, 2.9f), stone, true);
        Prim(PrimitiveType.Cube, t, "Gem", new Vector3(-0.36f, 2.22f, 0f), new Vector3(0.05f, 0.22f, 0.22f), Turquoise, false, new Vector3(45f, 0f, 0f));
        for (int k = 0; k < 3; k++)
            Prim(PrimitiveType.Sphere, t, "Vine", new Vector3(Rand(-0.3f, 0.3f), 2.4f, Rand(-1.3f, 1.3f)), Vector3.one * Rand(0.2f, 0.35f), PalmGreen);
    }

    static void MarketStall(Transform parent, Vector3 pos, float yaw, Color32 cloth)
    {
        var t = Prop(parent, "Market Stall", pos, yaw);
        foreach (float x in new[] { -0.7f, 0.7f })
            foreach (float z in new[] { -0.5f, 0.5f })
                Prim(PrimitiveType.Cylinder, t, "Pole", new Vector3(x, 0.6f, z), new Vector3(0.06f, 0.6f, 0.06f), Shift(Wood, -20));
        Prim(PrimitiveType.Cube, t, "Cloth", new Vector3(0f, 1.22f, 0f), new Vector3(1.75f, 0.04f, 1.3f), cloth, false, new Vector3(0f, 0f, Rand(-8f, 8f)));
        Prim(PrimitiveType.Cube, t, "Table", new Vector3(0f, 0.25f, 0f), new Vector3(1.2f, 0.5f, 0.6f), Wood, true);
        for (int k = 0; k < 3; k++)
            Prim(PrimitiveType.Cylinder, t, "Pot", new Vector3(-0.4f + k * 0.4f, 0.6f, 0f), new Vector3(0.18f, 0.1f, 0.18f), Terracotta);
        for (int k = 0; k < 4; k++)
            Prim(PrimitiveType.Sphere, t, "Fruit", new Vector3(Rand(-0.5f, 0.5f), 0.56f, Rand(-0.2f, 0.2f)), Vector3.one * 0.1f, Blooms[rng.Next(Blooms.Length)]);
    }

    static void Flowers(Transform parent, Vector3 center, int count, float radius)
    {
        for (int k = 0; k < count; k++)
        {
            float a = Rand(0f, Mathf.PI * 2f), r = Rand(0.3f, Mathf.Max(0.4f, radius));
            Prim(PrimitiveType.Sphere, parent, "Flower", center + new Vector3(Mathf.Cos(a) * r, 0.05f, Mathf.Sin(a) * r),
                 Vector3.one * Rand(0.1f, 0.18f), Blooms[rng.Next(Blooms.Length)]);
        }
    }

    // ================================================================= LIGHTING
    static void SetupLighting()
    {
        Light sun = null;
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (l.type == LightType.Directional) { sun = l; break; }
        if (sun == null)
        {
            sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            Undo.RegisterCreatedObjectUndo(sun.gameObject, "Create Sun");
        }
        Undo.RecordObject(sun, "Desert Lighting");
        Undo.RecordObject(sun.transform, "Desert Lighting");
        sun.color = new Color(1f, 0.86f, 0.68f);
        sun.intensity = 1.45f;
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(38f, -40f, 0f);

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.96f, 0.82f, 0.66f);
        RenderSettings.ambientEquatorColor = new Color(0.93f, 0.7f, 0.52f);
        RenderSettings.ambientGroundColor = new Color(0.5f, 0.34f, 0.26f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = new Color(0.98f, 0.84f, 0.7f);
        RenderSettings.fogDensity = 0.007f;

        // cielo caldo del deserto (azzurro in alto, pesca all'orizzonte come la nebbia)
        var sky = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Sky/Desert Sky.mat");
        if (sky != null) { RenderSettings.skybox = sky; DynamicGI.UpdateEnvironment(); }
    }

    // ================================================================= PLACEMENT
    // Gira il livello verso la camera e lo sposta sotto il personaggio (come Verdant Ruins).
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
            if (f.sqrMagnitude > 1e-4f)
            {
                f.Normalize();
                yaw = Mathf.Atan2(-f.z, f.x) * Mathf.Rad2Deg;
            }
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
            Debug.Log($"[Desert] Livello centrato sotto '{character.name}', alzato a Y = {spawnPoint.position.y:0.##}");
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
            Debug.Log($"[Desert] '{GroundObjectName}' non trovato: livello a Y = {LevelHeight}");
            return LevelHeight;
        }
        float groundTop = rend.bounds.max.y;
        return groundTop + 0.05f - GroundY * LevelScale;   // sabbia 5 cm sopra il pavimento
    }

    // ================================================================= HELPERS
    static bool Free(float x, float z, float d)
    {
        foreach (var m in Mesas)
            if (new Vector2(x - m.c.x, z - m.c.z).magnitude < m.r * 1.15f + d) return false;
        foreach (var m in WestSteps) if (new Vector2(x - m.c.x, z - m.c.z).magnitude < m.r + 0.8f + d) return false;
        foreach (var m in EastSteps) if (new Vector2(x - m.c.x, z - m.c.z).magnitude < m.r + 0.8f + d) return false;
        if ((new Vector2(x, z) - WestStart).magnitude < 2.2f + d || (new Vector2(x, z) - EastStart).magnitude < 2.2f + d) return false;
        foreach (var p in PoolCenters()) if ((new Vector2(x, z) - p).magnitude < 2.1f + d) return false;
        if (DistToCanal(x, z) < 1.3f + d * 0.3f) return false;
        return z < CliffLeftZ - 3f && z > CliffRightZ + 3f;
    }

    static float DistToCanal(float x, float z)
    {
        var p = new Vector2(x, z);
        float best = float.MaxValue;
        for (int i = 0; i < Canal.Length - 1; i++)
        {
            Vector2 a = Canal[i], b = Canal[i + 1], ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            best = Mathf.Min(best, (p - (a + ab * t)).magnitude);
        }
        return best;
    }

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
        Debug.Log($"[Desert] Trovati {models.Count} modelli in {ModelsFolder}");
    }

    static GameObject FindModel(string[] names)
    {
        foreach (var n in names)
            if (models.TryGetValue(n.ToLowerInvariant(), out var go)) return go;
        return null;
    }

    // Pezzo Kenney obbligatorio: se manca, crea un segnaposto rosa.
    static GameObject Kenney(string[] names, Transform parent, Vector3 pos, float yaw = 0f, float scale = 1f,
                             bool collider = true, bool recolor = false)
    {
        var go = KenneyOptional(names, parent, pos, yaw, scale, collider, recolor);
        if (go != null) return go;
        Debug.LogWarning($"[Desert] Modello mancante: {names[0]} (segnaposto creato)");
        string n = names[0];
        Vector3 size =
            n.Contains("medium") ? new Vector3(3f, 0.55f, 3f) :
            n.Contains("falling") ? new Vector3(2.2f, 0.5f, 2.2f) :
            n.StartsWith("platform") ? new Vector3(2f, 0.55f, 2f) :
            n.Contains("coin") && !n.Contains("block") ? new Vector3(0.4f, 0.4f, 0.1f) :
            n.Contains("flag") ? new Vector3(0.1f, 1.24f, 0.1f) :
            Vector3.one;
        return Prim(PrimitiveType.Cube, parent, "MISSING_" + n, pos + Vector3.up * size.y / 2f, size * scale,
                    new Color32(255, 80, 200, 255), collider, new Vector3(0f, yaw, 0f));
    }

    // Pezzo Kenney facoltativo: se manca ritorna null.
    static GameObject KenneyOptional(string[] names, Transform parent, Vector3 pos, float yaw = 0f, float scale = 1f,
                                     bool collider = false, bool recolor = false)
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
        if (recolor && RecolorKenney)
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++) mats[i] = DesertMaterial(mats[i]);
                r.sharedMaterials = mats;
            }
        return go;
    }

    // ---------------------------------------------------------------- recolor (palette deserto)
    static Material DesertMaterial(Material src)
    {
        if (src == null) return null;
        if (desertMaterials.TryGetValue(src, out var cached)) return cached;
        EnsureFolder(MaterialsFolder);
        string path = $"{MaterialsFolder}/Desert_{Safe(src.name)}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(src);
            var tex = src.mainTexture;
            var dt = tex != null ? DesertTexture(tex) : null;
            if (dt != null) m.mainTexture = dt;
            else m.color = Recolor(src.color);
            AssetDatabase.CreateAsset(m, path);
        }
        desertMaterials[src] = m;
        return m;
    }

    static Texture2D DesertTexture(Texture src)
    {
        if (desertTextures.TryGetValue(src, out var cached)) return cached;
        string srcPath = AssetDatabase.GetAssetPath(src);
        string outPath = $"{MaterialsFolder}/{Path.GetFileNameWithoutExtension(srcPath)}_desert.png";
        var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(outPath);
        if (existing != null) { desertTextures[src] = existing; return existing; }
        if (string.IsNullOrEmpty(srcPath) || !File.Exists(srcPath)) { desertTextures[src] = null; return null; }

        var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!t.LoadImage(File.ReadAllBytes(srcPath))) { desertTextures[src] = null; return null; }
        var px = t.GetPixels32();
        for (int i = 0; i < px.Length; i++)
        {
            byte a = px[i].a;
            Color32 c = Recolor(px[i]);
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
        desertTextures[src] = result;
        return result;
    }

    // Si lavora sulla tinta e si conserva la luminosita' (le sfumature del kit restano).
    static Color Recolor(Color c)
    {
        Color.RGBToHSV(c, out float h, out float s, out float v);
        h *= 360f;
        Color Tint(Color32 b, float refV) { float k = v / refV; Color bc = b; return new Color(Mathf.Min(1, bc.r * k), Mathf.Min(1, bc.g * k), Mathf.Min(1, bc.b * k), c.a); }
        if (s < 0.3f) { float l = Mathf.Min(1f, v * 1.5f + 0.12f); return new Color(0.93f * l, 0.80f * l, 0.62f * l, c.a); } // grigio -> arenaria chiara
        if (h >= 240f && h <= 300f) return Tint(Strata[0], 0.89f);                         // viola -> terracotta
        if (h > 300f && h <= 340f) return Tint(Blooms[0], 0.95f);                          // rosa -> fiore di cactus
        if (h >= 90f && h <= 175f) return Tint(Sage, 0.80f);                               // verde -> salvia secca
        if (h >= 30f && h < 60f) return Tint(new Color32(204, 146, 82, 255), 1f);          // giallo -> legno/ocra
        if (h < 30f || h > 340f) return Tint(Terracotta, 1f);                              // arancio/rosso -> terracotta scura
        if (h > 175f && h < 240f) return Tint(Turquoise, 0.85f);                           // blu -> turchese
        return c;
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
            // il cilindro di Unity ha un CapsuleCollider: su un disco piatto non funziona, meglio un MeshCollider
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

    // Materiali salvati come asset, cosi' la scena li ritrova quando la riapri.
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
        Cached($"DS_{ColorUtility.ToHtmlStringRGB(c)}_{Mathf.RoundToInt(smoothness * 100)}", () => NewLit(c, smoothness));

    static Material MatEmissive(Color c, Color emission, float smoothness) =>
        Cached($"DS_EM_{ColorUtility.ToHtmlStringRGB(c)}_{ColorUtility.ToHtmlStringRGB(emission)}", () =>
        {
            var m = NewLit(c, smoothness);
            m.EnableKeyword("_EMISSION");
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", emission);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            return m;
        });

    // Vetro trasparente (cupole-serra), sia per URP sia per la pipeline Built-in.
    static Material MatGlass(Color c) =>
        Cached($"DS_GL_{ColorUtility.ToHtmlStringRGBA(c)}", () =>
        {
            var m = NewLit(c, 0.9f);
            m.SetOverrideTag("RenderType", "Transparent");
            if (m.HasProperty("_Surface")) { m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); }
            if (m.HasProperty("_Mode")) { m.SetFloat("_Mode", 3f); m.EnableKeyword("_ALPHAPREMULTIPLY_ON"); }
            if (m.HasProperty("_SrcBlend")) m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            if (m.HasProperty("_DstBlend")) m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            if (m.HasProperty("_ZWrite")) m.SetFloat("_ZWrite", 0f);
            m.renderQueue = (int)RenderQueue.Transparent;
            return m;
        });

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
    static Color32 Shift(Color32 c, int d) =>
        new Color32((byte)Mathf.Clamp(c.r + d, 0, 255), (byte)Mathf.Clamp(c.g + d, 0, 255), (byte)Mathf.Clamp(c.b + d, 0, 255), 255);
}