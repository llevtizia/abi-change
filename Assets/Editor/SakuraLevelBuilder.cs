// SakuraLevelBuilder.cs  —  livello "Sakura Shrine"
// Mettilo in:  Assets/Editor/SakuraLevelBuilder.cs   (accanto agli altri due builder)
// Menu:        Tools > Build Sakura Level (Sakura Shrine)
//
// Un santuario giapponese al tramonto: terrazze di pietra muschiosa su un laghetto,
// ciliegi in fiore low-poly, torii vermigli (anche uno nell'acqua), un ponte rosso ad arco,
// un padiglione con la ruota ad acqua, una pagoda, il santuario in cima con le lanterne accese
// e una montagna innevata sullo sfondo. Gli stessi pezzi Kenney degli altri livelli
// (piattaforme, mattoni, monete, bandiera, erba), ricolorati con la palette sakura.
// Se cadi finisci nel laghetto (acqua bassa): ogni terrazza ha una scalinata per risalire.
// Se un modello Kenney manca compare un segnaposto rosa "MISSING_<nome>".

using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class SakuraLevelBuilder
{
    // ---------------------------------------------------------------- settings
    const string ModelsFolder = "Assets/Art/Platform/Models";
    const string MaterialsFolder = "Assets/Art/Platform/Materials/Sakura";
    const string RootName = "Sakura Shrine Level";
    static readonly string[] OtherLevelNames = { "Solarpunk Level", "Valley of Falls Level" };
    const float LevelScale = 2f;                        // pezzi Kenney piccoli, Character alto 2 m
    const string GroundObjectName = "Grass Block";      // il laghetto viene messo 5 cm sopra questo pavimento
    const bool AlignToCamera = true;                    // percorso nella direzione della camera, spawn sotto il personaggio
    const float LevelYaw = -90f;                        // usato solo se AlignToCamera = false
    const string CharacterObjectName = "Platform Character";
    const float LevelHeight = 0.65f;                    // usato solo se il Grass Block non c'e'
    const bool RecolorKenney = true;                    // ricolora i pezzi Kenney con la palette sakura
    const bool ApplyLighting = true;                    // luce rosata del tramonto, foschia lavanda
    const bool LanternLights = true;                    // una piccola luce calda in ogni lanterna

    // ---------------------------------------------------------------- palette
    // dalla tua reference: Sakura Kiss, Blossom Blush, Faded Petal, Cherry Mist, Morning Dew
    static readonly Color32 SakuraKiss = new Color32(158, 74, 105, 255);    // #9E4A69
    static readonly Color32 BlossomBlush = new Color32(198, 124, 150, 255); // #C67C96
    static readonly Color32 FadedPetal = new Color32(214, 161, 181, 255);   // #D6A1B5
    static readonly Color32 CherryMist = new Color32(232, 200, 217, 255);   // #E8C8D9
    static readonly Color32 MorningDew = new Color32(203, 216, 236, 255);   // #CBD8EC
    static readonly Color32[] Blossoms = { new Color32(236, 160, 190, 255), FadedPetal, BlossomBlush, CherryMist, new Color32(244, 184, 204, 255) };
    static readonly Color32 Vermilion = new Color32(210, 70, 47, 255);
    static readonly Color32 VermilionDark = new Color32(160, 48, 36, 255);
    static readonly Color32 Moss = new Color32(127, 163, 90, 255);
    static readonly Color32 MossDark = new Color32(98, 136, 74, 255);
    static readonly Color32 Pine = new Color32(77, 120, 80, 255);
    static readonly Color32[] Stones = { new Color32(170, 162, 182, 255), new Color32(152, 145, 166, 255), new Color32(186, 178, 196, 255) };
    static readonly Color32 StoneLight = new Color32(206, 200, 212, 255);
    static readonly Color32 Bark = new Color32(108, 72, 64, 255);
    static readonly Color32 Wood = new Color32(150, 100, 70, 255);
    static readonly Color32 WoodDark = new Color32(104, 70, 52, 255);
    static readonly Color32 Plaster = new Color32(242, 230, 214, 255);
    static readonly Color32 RoofSlate = new Color32(78, 68, 98, 255);
    static readonly Color32 RoofBlue = new Color32(112, 132, 168, 255);
    static readonly Color32 Gold = new Color32(232, 186, 92, 255);
    static readonly Color32 Black = new Color32(48, 40, 46, 255);
    static readonly Color32 Pond = new Color32(124, 170, 206, 255);
    static readonly Color32 Mountain = new Color32(150, 146, 188, 255);
    static readonly Color32 Snow = new Color32(246, 244, 250, 255);
    static readonly Color32 Lantern = new Color32(255, 214, 150, 255);

    const float GroundY = -0.55f;   // superficie del laghetto (coordinate interne al livello)

    // Terrazze di pietra: centro (x, z), dimensioni (x, z), altezza della cima
    struct Terrace
    {
        public float x, z, sx, sz, top;
        public Terrace(float x, float z, float sx, float sz, float top) { this.x = x; this.z = z; this.sx = sx; this.sz = sz; this.top = top; }
    }
    static readonly Terrace[] Terraces =
    {
        new Terrace(0f, 0f, 5f, 5f, 0.5f),          // 0 partenza
        new Terrace(6.5f, 2.5f, 4f, 4f, 1.3f),      // 1 padiglione e ruota ad acqua
        new Terrace(13.2f, -1f, 4.6f, 4.6f, 2.1f),  // 2 pagoda
        new Terrace(20.2f, 0.5f, 5.2f, 6f, 3.5f),   // 3 santuario (traguardo)
        new Terrace(4f, 8.2f, 4.4f, 4f, 2.3f),      // 4 boschetto del ciliegio sacro
        new Terrace(13f, 5.8f, 3.6f, 3.6f, 1f),     // 5 isoletta delle carpe
    };

    // ---------------------------------------------------------------- state
    static Dictionary<string, GameObject> models;
    static Dictionary<string, Material> materials;
    static Dictionary<Material, Material> sakuraMaterials;
    static Dictionary<Texture, Texture2D> sakuraTextures;
    static System.Random rng;
    static Transform root;
    static Transform spawnPoint;
    static Material pondMat, lanternMat;

    [MenuItem("Tools/Build Sakura Level (Sakura Shrine)")]
    public static void Build()
    {
        if (!AssetDatabase.IsValidFolder(ModelsFolder))
        {
            EditorUtility.DisplayDialog("Sakura Shrine", "Cartella non trovata:\n" + ModelsFolder +
                "\n\nControlla il percorso in cima allo script (ModelsFolder).", "OK");
            return;
        }
        var existing = GameObject.Find(RootName);
        if (existing != null)
        {
            if (!EditorUtility.DisplayDialog("Sakura Shrine",
                    "Nella scena c'e' gia' \"" + RootName + "\". Vuoi sostituirlo?", "Sostituisci", "Annulla"))
                return;
            Undo.DestroyObjectImmediate(existing);
        }
        foreach (var otherName in OtherLevelNames)
        {
            var other = GameObject.Find(otherName);
            if (other != null && EditorUtility.DisplayDialog("Sakura Shrine",
                    "Nella scena c'e' anche \"" + otherName + "\": i livelli finirebbero uno sopra l'altro.\n" +
                    "Lo disattivo? Puoi riattivarlo quando vuoi dalla spunta nell'Inspector.", "Disattiva", "Lascia attivo"))
            {
                Undo.RecordObject(other, "Hide " + otherName);
                other.SetActive(false);
            }
        }

        LoadModels();
        materials = new Dictionary<string, Material>();
        sakuraMaterials = new Dictionary<Material, Material>();
        sakuraTextures = new Dictionary<Texture, Texture2D>();
        meshes = new Dictionary<string, Mesh>();
        rng = new System.Random(31);
        pondMat = Mat(Pond, 0.92f);
        lanternMat = MatEmissive(Lantern, new Color(1f, 0.72f, 0.38f), 0.3f);

        var rootGo = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(rootGo, "Build Sakura Shrine");
        root = rootGo.transform;

        BuildLevel();
        root.localScale = Vector3.one * LevelScale;
        PlaceLevel(ComputeLevelHeight());
        if (ApplyLighting) SetupLighting();

        EditorSceneManager.MarkSceneDirty(rootGo.scene);
        Selection.activeGameObject = rootGo;
        AssetDatabase.SaveAssets();
        Debug.Log("[Sakura] Livello Sakura Shrine creato.");
    }

    // ================================================================= LEVEL
    static void BuildLevel()
    {
        Transform water = Group("Pond"), backdrop = Group("Backdrop"), terr = Group("Terraces"),
                  paths = Group("Stairs & Bridges"), plats = Group("Platforms"), coins = Group("Coins"),
                  nature = Group("Nature"), shrine = Group("Shrine & Buildings"), gameplay = Group("Gameplay");

        // --- laghetto (acqua bassa: ci si cammina) + riflessi
        // grande quanto basta a coprire tutto il prato del template (Grass Block, ~208 m)
        PrimM(PrimitiveType.Cube, water, "Pond", new Vector3(12f, GroundY - 0.05f, 3f), new Vector3(140f, 0.1f, 140f), pondMat, true);
        Prim(PrimitiveType.Cube, water, "Pond Bed", new Vector3(12f, GroundY - 0.4f, 3f), new Vector3(140f, 0.1f, 140f), new Color32(70, 96, 128, 255));
        var probe = new GameObject("ReflectionProbe").AddComponent<ReflectionProbe>();
        probe.transform.SetParent(water, false);
        probe.transform.localPosition = new Vector3(12f, 2f, 3f);
        probe.size = new Vector3(52f, 24f, 52f) * LevelScale;
        probe.mode = ReflectionProbeMode.Realtime;
        probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;

        // --- montagne innevate sullo sfondo
        // in fondo al percorso, dietro il santuario: la camera le vede davanti mentre si sale
        MountainPeak(backdrop, new Vector3(34f, GroundY, -3f), 6f, 9f);
        MountainPeak(backdrop, new Vector3(37.5f, GroundY, 5f), 8f, 12f);
        MountainPeak(backdrop, new Vector3(33f, GroundY, 12.5f), 5.5f, 7.5f);

        // --- terrazze
        foreach (var t in Terraces) BuildTerrace(terr, t);

        // --- percorso: ponte ad arco, piattaforme, scalinate con torii
        ArchedBridge(paths, new Vector3(2.5f, 0.5f, 1.5f), new Vector3(4.5f, 1.3f, 1.5f), 0.25f);          // T0 -> T1
        Kenney(new[] { "platform" }, plats, new Vector3(9.34f, 1.1f, 0.477f), recolor: true);                // T1 -> T2
        var plat2 = Kenney(new[] { "platform" }, plats, new Vector3(9.7f, 1.61f, -0.47f), recolor: true);    // gradino piu' alto verso la pagoda
        if (plat2 != null) plat2.name = "platform (1)";
        StoneStairs(paths, new Vector3(15.5f, 2.1f, -0.6f), new Vector3(17.6f, 3.5f, -0.6f), 1.6f, 3);      // T2 -> T3 con 3 torii
        StoneStairs(paths, new Vector3(5.2f, 1.3f, 4.5f), new Vector3(5.2f, 2.3f, 6.2f), 1.4f, 0);          // T1 -> T4 (boschetto)
        WoodBridge(paths, new Vector3(8.4f, 1.3f, 4.2f), new Vector3(11.4f, 1f, 5.2f), 1.1f);              // T1 -> T5 (carpe)

        // --- scalinate per risalire dal laghetto
        StoneStairs(paths, new Vector3(0f, GroundY, -4.4f), new Vector3(0f, 0.5f, -2.5f), 1.5f, 0);         // -> partenza
        StoneStairs(paths, new Vector3(13.2f, GroundY, -7.3f), new Vector3(13.2f, 2.1f, -3.3f), 1.5f, 0);   // -> pagoda
        StoneStairs(paths, new Vector3(20.2f, GroundY, 9.1f), new Vector3(20.2f, 3.5f, 3.5f), 1.6f, 2);     // -> santuario (dal retro)
        Kenney(new[] { "brick" }, plats, new Vector3(10.2f, GroundY, 6.6f));                                // -> isoletta delle carpe
        Kenney(new[] { "brick" }, plats, new Vector3(10.2f, GroundY, 7.6f));

        // --- spawn + traguardo
        var spawn = new GameObject("PlayerSpawn").transform;
        spawn.SetParent(gameplay, false);
        spawn.localPosition = new Vector3(-1f, 0.6f, 0.6f);
        spawnPoint = spawn;
        var flag = Kenney(new[] { "flag" }, gameplay, new Vector3(21.082f, 3.5f, -1.942f), -90f, 1.2f, collider: false);
        SolarpunkLevelBuilder.FlagGoal(flag);   // toccando la bandiera si accende lo switch "Good" -> livello vinto
        SolarpunkLevelBuilder.DoubleSidedFlag(flag);   // il telo si vede anche da dietro

        // --- monete (10)
        Vector3[] coinPos =
        {
            new Vector3(1.2f, .596f, -.6f),    // 01 terrazza di partenza
            new Vector3(3.5f, 1.34f, 1.5f),    // 02 in cima al ponte ad arco
            new Vector3(6f, 1.46f, 1.6f),      // 03 padiglione
            new Vector3(9.7f, 1.65f, .4f),     // 04 piattaforma verso la pagoda
            new Vector3(12.19f, 2.27f, .006f), // 05 terrazza della pagoda
            new Vector3(19f, 3.766f, -1.5f),   // 06 santuario, in cima ai torii
            new Vector3(3.24f, 2.43f, 7.38f),  // 07 boschetto del ciliegio sacro
            new Vector3(13f, 1.12f, 5.6f),     // 08 isoletta delle carpe
            new Vector3(9.6f, -.28f, 8.6f),    // 09 sotto il torii nell'acqua
            new Vector3(22.3f, 3.61f, 2.8f),   // 10 dietro il santuario
        };
        var coinType = System.Type.GetType("Coin, Assembly-CSharp");
        if (coinType == null)
            Debug.LogWarning("[Sakura] Script 'Coin' non trovato: le monete non saranno raccoglibili. Metti Coin.cs e CoinCounter.cs in Assets/Scripts.");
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

        // --- edifici e torii
        Torii(shrine, new Vector3(2.2f, 0.5f, 1.5f), 90f, 1f, Vermilion);       // uscita dalla partenza
        Torii(shrine, new Vector3(18.4f, 3.5f, -0.6f), 90f, 1.35f, Vermilion);  // grande torii del santuario
        Torii(shrine, new Vector3(9.6f, GroundY, 8.6f), 20f, 1.5f, Vermilion);  // torii nell'acqua
        Shrine(shrine, new Vector3(21.4f, 3.5f, 0.6f));
        Pagoda(shrine, new Vector3(13.9f, 2.1f, -1.7f));
        Pavilion(shrine, new Vector3(7.3f, 1.3f, 3.2f));
        WaterWheel(shrine, new Vector3(7.4f, 0.3f, 0.12f));

        // --- lanterne di pietra
        Vector3[] lanterns =
        {
            new Vector3(1.9f, .5f, 2.6f), new Vector3(1.9f, .5f, .4f), new Vector3(6.4f, 1.3f, .8f), new Vector3(11.4f, 2.1f, .8f),
            new Vector3(19.2f, 3.5f, -2.1f), new Vector3(19.2f, 3.5f, 1.0f), new Vector3(20.6f, 3.5f, 2.6f), new Vector3(20.6f, 3.5f, -1.6f),
            new Vector3(5.5f, 2.3f, 9.6f), new Vector3(13.8f, 1f, 6.9f),
        };
        foreach (var p in lanterns) StoneLantern(shrine, p);
        Bench(shrine, new Vector3(-1.2f, .5f, -1.6f), 0f);
        Bench(shrine, new Vector3(2.6f, 2.3f, 9.2f), 90f);

        // --- ciliegi e pini
        SakuraTree(nature, new Vector3(4.6f, 2.3f, 8.8f), 1.7f, true);   // ciliegio sacro
        Vector3[] sakura =
        {
            new Vector3(-1.4f, .5f, 1.4f), new Vector3(.8f, .5f, -1.9f), new Vector3(5.0f, 1.3f, 2.9f), new Vector3(8f, 1.3f, 1.2f),
            new Vector3(12.0f, 2.1f, -2.6f), new Vector3(15.0f, 2.1f, .6f), new Vector3(22.2f, 3.5f, -2.2f), new Vector3(18.4f, 3.5f, 3.0f),
            new Vector3(2.6f, 2.3f, 7.0f), new Vector3(12.2f, 1f, 7.1f),
        };
        foreach (var p in sakura) SakuraTree(nature, p, Rand(0.85f, 1.15f), false);
        Vector3[] pines = { new Vector3(-1.8f, .5f, -.6f), new Vector3(14.6f, 2.1f, -3.0f), new Vector3(17.9f, 3.5f, 2.0f) };
        foreach (var p in pines) PineTree(nature, p, Rand(0.8f, 1.05f));
        // sponde verdi con ciliegi lungo il laghetto
        for (int k = 0, guard = 0; k < 16 && guard < 600; guard++)
        {
            float x = Rand(-8f, 26f), z = Rand(-10f, 15f);
            if (!FreeWater(x, z, 2.2f)) continue;
            Islet(nature, new Vector3(x, GroundY, z), Rand(0.9f, 1.6f));
            k++;
        }
        for (int k = 0; k < 30; k++)   // ciuffi d'erba Kenney sulle terrazze
        {
            var t = Terraces[rng.Next(Terraces.Length)];
            KenneyOptional(new[] { rng.NextDouble() < 0.5 ? "grass" : "grass-small" }, nature,
                new Vector3(t.x + Rand(-t.sx / 2f + 0.4f, t.sx / 2f - 0.4f), t.top, t.z + Rand(-t.sz / 2f + 0.4f, t.sz / 2f - 0.4f)), Rand(0f, 360f), 1f, false, true);
        }
        Koi(water, new Vector2(12.6f, 3.4f), 5);
        Koi(water, new Vector2(8.6f, 7.6f), 4);
        LilyPads(water, 22);
        PetalScatter(nature, 220);
    }

    // ================================================================= TERRACES, STAIRS, BRIDGES
    static void BuildTerrace(Transform parent, Terrace t)
    {
        var g = Prop(parent, "Terrace", new Vector3(t.x, 0f, t.z), 0f);
        float bottom = GroundY - 0.4f, wallTop = t.top - 0.16f;
        float h = wallTop - bottom;
        // muro di pietra a corsi sfalsati
        int courses = Mathf.Max(2, Mathf.RoundToInt(h / 0.45f));
        float ch = h / courses;
        for (int i = 0; i < courses; i++)
        {
            float inset = Rand(-0.04f, 0.04f);
            Prim(PrimitiveType.Cube, g, "Stone Course", new Vector3(Rand(-0.04f, 0.04f), bottom + ch * (i + 0.5f), Rand(-0.04f, 0.04f)),
                 new Vector3(t.sx + inset, ch * 1.01f, t.sz + inset), Stones[(i + rng.Next(3)) % Stones.Length], true);
        }
        // fascia rosa (come nel diorama low-poly) e prato
        Prim(PrimitiveType.Cube, g, "Blossom Band", new Vector3(0f, wallTop + 0.03f, 0f), new Vector3(t.sx + 0.04f, 0.06f, t.sz + 0.04f), FadedPetal, true);
        Prim(PrimitiveType.Cube, g, "Moss Top", new Vector3(0f, t.top - 0.05f, 0f), new Vector3(t.sx, 0.1f, t.sz), Moss, true);
        // muschio che sporge sui bordi
        for (int k = 0; k < 6; k++)
        {
            bool alongX = rng.NextDouble() < 0.5;
            float sgn = rng.NextDouble() < 0.5 ? -1f : 1f;
            var p = alongX ? new Vector3(Rand(-t.sx / 2f, t.sx / 2f), t.top - 0.12f, sgn * t.sz / 2f)
                           : new Vector3(sgn * t.sx / 2f, t.top - 0.12f, Rand(-t.sz / 2f, t.sz / 2f));
            MeshObj(Ico(), g, "Moss Clump", p, new Vector3(Rand(0.5f, 0.9f), Rand(0.25f, 0.4f), Rand(0.5f, 0.9f)), rng.NextDouble() < 0.5 ? Moss : MossDark);
        }
    }

    // Scalinata di pietra da "a" (in basso) a "b" (in alto). I gradini sono decorativi:
    // il personaggio cammina su una rampa invisibile (pendenza sempre sotto i 45 gradi).
    static void StoneStairs(Transform parent, Vector3 a, Vector3 b, float width, int toriiCount)
    {
        Vector3 flat = new Vector3(b.x - a.x, 0f, b.z - a.z);
        float run = flat.magnitude, rise = b.y - a.y;
        var t = Prop(parent, "Stone Stairs", a, Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg);
        int n = Mathf.Max(3, Mathf.CeilToInt(run / 0.32f));
        for (int i = 0; i < n; i++)
        {
            float y = rise * (i + 1) / n;
            Prim(PrimitiveType.Cube, t, "Step", new Vector3(0f, (y - 0.4f) / 2f, run * (i + 0.5f) / n),
                 new Vector3(width, y + 0.4f, run / n * 1.02f), i % 2 == 0 ? Stones[1] : Stones[0]);
        }
        foreach (float side in new[] { -1f, 1f })   // muretti laterali
            Prim(PrimitiveType.Cube, t, "Stair Wall", new Vector3(side * (width / 2f + 0.08f), rise / 2f - 0.15f, run / 2f),
                 new Vector3(0.16f, 0.3f, Mathf.Sqrt(run * run + rise * rise)), Stones[2], false, new Vector3(-Mathf.Atan2(rise, run) * Mathf.Rad2Deg, 0f, 0f));
        var ramp = Prim(PrimitiveType.Cube, t, "Ramp Collider", new Vector3(0f, rise / 2f + 0.02f, run / 2f),
                        new Vector3(width, 0.1f, Mathf.Sqrt(run * run + rise * rise) + 0.3f), Stones[0], true,
                        new Vector3(-Mathf.Atan2(rise, run) * Mathf.Rad2Deg, 0f, 0f));
        Object.DestroyImmediate(ramp.GetComponent<MeshRenderer>());
        Object.DestroyImmediate(ramp.GetComponent<MeshFilter>());
        for (int k = 0; k < toriiCount; k++)
        {
            float f = (k + 1f) / (toriiCount + 1f);
            Torii(t, new Vector3(0f, rise * f, run * f), 0f, 0.85f, Vermilion);
        }
    }

    // Ponte rosso ad arco: le assi seguono la curva e hanno ciascuna il proprio collider.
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
            float pitch = -Mathf.Atan2(y1 - y0, span / n) * Mathf.Rad2Deg;
            Prim(PrimitiveType.Cube, t, "Deck", new Vector3(0f, Y(sm) - 0.04f, span * sm), new Vector3(1.2f, 0.08f, len * 1.04f), WoodDark, true, new Vector3(pitch, 0f, 0f));
            foreach (float side in new[] { -1f, 1f })
                Prim(PrimitiveType.Cube, t, "Rail", new Vector3(side * 0.6f, Y(sm) + 0.42f, span * sm), new Vector3(0.07f, 0.07f, len * 1.04f), Vermilion, false, new Vector3(pitch, 0f, 0f));
        }
        for (int i = 0; i <= n; i += 2)
            foreach (float side in new[] { -1f, 1f })
            {
                float s = (float)i / n;
                Prim(PrimitiveType.Cube, t, "Post", new Vector3(side * 0.6f, Y(s) + 0.2f, span * s), new Vector3(0.08f, 0.45f, 0.08f), Vermilion);
                if (i == 0 || i == n) Prim(PrimitiveType.Sphere, t, "Post Cap", new Vector3(side * 0.6f, Y(s) + 0.48f, span * s), Vector3.one * 0.13f, Gold);
            }
        // archi di sostegno sotto il ponte
        for (int i = 1; i < n; i += 2)
        {
            float s = (float)i / n;
            Prim(PrimitiveType.Cube, t, "Beam", new Vector3(0f, Y(s) - 0.16f, span * s), new Vector3(1.0f, 0.12f, 0.12f), VermilionDark);
        }
        BridgeWalls.FromDecks(t, "Deck");   // muretti invisibili: non si cade dai lati
    }

    // Ponte di legno piatto con le ringhiere
    static void WoodBridge(Transform parent, Vector3 a, Vector3 b, float width)
    {
        Vector3 dir = b - a;
        float len = dir.magnitude;
        var t = new GameObject("Wood Bridge").transform;
        t.SetParent(parent, false);
        t.localPosition = a;
        t.localRotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
        int planks = Mathf.CeilToInt(len / 0.3f);
        float step = len / planks;
        for (int i = 0; i < planks; i++)
            Prim(PrimitiveType.Cube, t, "Plank", new Vector3(0f, -0.03f, (i + 0.5f) * step), new Vector3(width, 0.06f, step * 0.9f), i % 2 == 0 ? Wood : WoodDark, true);
        foreach (float side in new[] { -1f, 1f })
        {
            Prim(PrimitiveType.Cube, t, "Rail", new Vector3(side * width / 2f, 0.42f, len / 2f), new Vector3(0.06f, 0.06f, len), Vermilion);
            for (int i = 0; i <= planks; i += 3)
                Prim(PrimitiveType.Cube, t, "Post", new Vector3(side * width / 2f, 0.2f, i * step), new Vector3(0.07f, 0.44f, 0.07f), Vermilion);
        }
        BridgeWalls.Straight(t, len, width);   // muretti invisibili: non si cade dai lati
    }

    // ================================================================= BUILDINGS
    static void Torii(Transform parent, Vector3 pos, float yaw, float s, Color32 color)
    {
        var t = Prop(parent, "Torii", pos, yaw);
        t.localScale = Vector3.one * s;
        foreach (float x in new[] { -0.9f, 0.9f })
        {
            Prim(PrimitiveType.Cylinder, t, "Pillar", new Vector3(x, 1.1f, 0f), new Vector3(0.18f, 1.1f, 0.18f), color, true);
            Prim(PrimitiveType.Cylinder, t, "Pillar Base", new Vector3(x, 0.08f, 0f), new Vector3(0.26f, 0.08f, 0.26f), Black);
        }
        Prim(PrimitiveType.Cube, t, "Nuki", new Vector3(0f, 1.62f, 0f), new Vector3(2.3f, 0.12f, 0.12f), color);
        Prim(PrimitiveType.Cube, t, "Kasagi", new Vector3(0f, 2.22f, 0f), new Vector3(2.7f, 0.16f, 0.24f), color);
        Prim(PrimitiveType.Cube, t, "Kasagi Top", new Vector3(0f, 2.34f, 0f), new Vector3(2.9f, 0.08f, 0.3f), Black);
        Prim(PrimitiveType.Cube, t, "Plaque", new Vector3(0f, 1.92f, 0f), new Vector3(0.26f, 0.46f, 0.08f), Black);
        Prim(PrimitiveType.Cube, t, "Plaque Gold", new Vector3(0f, 1.92f, 0f), new Vector3(0.16f, 0.32f, 0.09f), Gold);
    }

    static void Shrine(Transform parent, Vector3 pos)
    {
        var t = Prop(parent, "Shrine", pos, -90f);   // l'ingresso guarda verso chi arriva
        Prim(PrimitiveType.Cube, t, "Stone Base", new Vector3(0f, 0.15f, 0f), new Vector3(3.0f, 0.3f, 2.6f), StoneLight, true);
        Prim(PrimitiveType.Cube, t, "Floor", new Vector3(0f, 0.36f, 0f), new Vector3(2.7f, 0.12f, 2.3f), WoodDark, true);
        Prim(PrimitiveType.Cube, t, "Walls", new Vector3(0f, 1.0f, -0.2f), new Vector3(2.2f, 1.2f, 1.6f), Plaster, true);
        for (int k = -2; k <= 2; k++)   // grata di legno sulla facciata
            Prim(PrimitiveType.Cube, t, "Lattice", new Vector3(k * 0.36f, 0.95f, 0.61f), new Vector3(0.05f, 1.0f, 0.04f), WoodDark);
        Prim(PrimitiveType.Cube, t, "Lattice H", new Vector3(0f, 1.2f, 0.62f), new Vector3(1.6f, 0.05f, 0.04f), WoodDark);
        foreach (float x in new[] { -1.2f, 1.2f })
            foreach (float z in new[] { -1.0f, 0.95f })
                Prim(PrimitiveType.Cylinder, t, "Pillar", new Vector3(x, 1.05f, z), new Vector3(0.16f, 0.7f, 0.16f), Vermilion);
        Prim(PrimitiveType.Cube, t, "Beam", new Vector3(0f, 1.72f, 0.95f), new Vector3(2.6f, 0.14f, 0.14f), Vermilion);
        MeshObj(Cone(4), t, "Roof", new Vector3(0f, 1.74f, 0f), new Vector3(4.6f, 1.3f, 4.1f), RoofSlate, false, new Vector3(0f, 45f, 0f));
        Prim(PrimitiveType.Cube, t, "Roof Ridge", new Vector3(0f, 2.86f, 0f), new Vector3(0.9f, 0.14f, 0.14f), Black);
        foreach (float x in new[] { -0.45f, 0.45f })
            Prim(PrimitiveType.Cube, t, "Chigi", new Vector3(x, 3.02f, 0f), new Vector3(0.06f, 0.36f, 0.06f), Gold, false, new Vector3(0f, 0f, x > 0 ? -25f : 25f));
        foreach (float x in new[] { -0.7f, 0.7f })   // lanterne appese
            PrimM(PrimitiveType.Cylinder, t, "Hanging Lantern", new Vector3(x, 1.45f, 1.0f), new Vector3(0.22f, 0.16f, 0.22f), lanternMat);
        Prim(PrimitiveType.Cube, t, "Offering Box", new Vector3(0f, 0.62f, 0.9f), new Vector3(0.7f, 0.4f, 0.35f), WoodDark, true);
        for (int i = 0; i < 3; i++)
            Prim(PrimitiveType.Cube, t, "Front Step", new Vector3(0f, 0.05f + i * 0.1f, 1.5f - i * 0.12f), new Vector3(1.2f, 0.1f, 0.3f), StoneLight, true);
    }

    static void Pagoda(Transform parent, Vector3 pos)
    {
        var t = Prop(parent, "Pagoda", pos, 0f);
        Prim(PrimitiveType.Cube, t, "Stone Base", new Vector3(0f, 0.12f, 0f), new Vector3(1.9f, 0.24f, 1.9f), StoneLight, true);
        float y = 0.24f;
        for (int i = 0; i < 5; i++)
        {
            float w = 1.3f - i * 0.16f, h = 0.5f;
            Prim(PrimitiveType.Cube, t, "Tier", new Vector3(0f, y + h / 2f, 0f), new Vector3(w, h, w), i % 2 == 0 ? Vermilion : Plaster, i == 0);
            Prim(PrimitiveType.Cube, t, "Balcony", new Vector3(0f, y + 0.04f, 0f), new Vector3(w + 0.14f, 0.06f, w + 0.14f), WoodDark);
            MeshObj(Cone(4), t, "Roof", new Vector3(0f, y + h - 0.04f, 0f), new Vector3((w + 0.9f) * 1.41f, 0.42f, (w + 0.9f) * 1.41f), RoofSlate, false, new Vector3(0f, 45f, 0f));
            y += h + 0.18f;
        }
        Prim(PrimitiveType.Cylinder, t, "Spire", new Vector3(0f, y + 0.45f, 0f), new Vector3(0.07f, 0.55f, 0.07f), Gold);
        for (int r = 0; r < 4; r++)
            Prim(PrimitiveType.Cylinder, t, "Spire Ring", new Vector3(0f, y + 0.15f + r * 0.18f, 0f), new Vector3(0.18f, 0.02f, 0.18f), Gold);
    }

    static void Pavilion(Transform parent, Vector3 pos)
    {
        var t = Prop(parent, "Pavilion", pos, 0f);
        Prim(PrimitiveType.Cube, t, "Deck", new Vector3(0f, 0.2f, 0f), new Vector3(1.8f, 0.16f, 1.8f), Wood, true);
        foreach (float x in new[] { -0.75f, 0.75f })
            foreach (float z in new[] { -0.75f, 0.75f })
                Prim(PrimitiveType.Cylinder, t, "Post", new Vector3(x, 0.95f, z), new Vector3(0.12f, 0.7f, 0.12f), WoodDark);
        MeshObj(Cone(4), t, "Roof", new Vector3(0f, 1.62f, 0f), new Vector3(3.2f, 0.85f, 3.2f), RoofBlue, false, new Vector3(0f, 45f, 0f));
        Prim(PrimitiveType.Sphere, t, "Finial", new Vector3(0f, 2.5f, 0f), Vector3.one * 0.18f, Gold);
        for (int i = 0; i < 3; i++)   // scalini (decorativi)
            Prim(PrimitiveType.Cube, t, "Step", new Vector3(0f, 0.05f + i * 0.05f, -1.05f + i * 0.1f), new Vector3(0.8f, 0.1f, 0.2f), Stones[0]);
        Prim(PrimitiveType.Cube, t, "Tea Table", new Vector3(0f, 0.38f, 0f), new Vector3(0.6f, 0.2f, 0.4f), WoodDark);
        PrimM(PrimitiveType.Cylinder, t, "Lantern", new Vector3(0f, 1.3f, 0f), new Vector3(0.24f, 0.17f, 0.24f), lanternMat);
    }

    static void WaterWheel(Transform parent, Vector3 pos)
    {
        var t = Prop(parent, "Water Wheel", pos, 0f);
        Prim(PrimitiveType.Cube, t, "Axle Support", new Vector3(0f, 0f, 0.25f), new Vector3(0.2f, 0.2f, 0.5f), WoodDark);
        // asse Y locale = asse di rotazione: con lo script "Rotate" la ruota gira
        var wheel = new GameObject("Wheel").transform;
        wheel.SetParent(t, false);
        wheel.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Prim(PrimitiveType.Cylinder, wheel, "Rim", Vector3.zero, new Vector3(1.8f, 0.06f, 1.8f), Wood);
        Prim(PrimitiveType.Cylinder, wheel, "Hub", Vector3.zero, new Vector3(0.3f, 0.16f, 0.3f), WoodDark);
        for (int k = 0; k < 8; k++)
        {
            float a = k * 45f;
            var dir = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
            Prim(PrimitiveType.Cube, wheel, "Spoke", dir * 0.45f, new Vector3(0.05f, 0.08f, 0.9f), WoodDark, false, new Vector3(0f, a, 0f));
            Prim(PrimitiveType.Cube, wheel, "Paddle", dir * 0.92f, new Vector3(0.36f, 0.3f, 0.06f), WoodDark, false, new Vector3(0f, a, 0f));
        }
        var rotateType = System.Type.GetType("Rotate, Assembly-CSharp");
        if (rotateType != null) wheel.gameObject.AddComponent(rotateType);
    }

    static void StoneLantern(Transform parent, Vector3 pos)
    {
        var t = Prop(parent, "Stone Lantern", pos, Rand(0f, 90f));
        Prim(PrimitiveType.Cylinder, t, "Base", new Vector3(0f, 0.06f, 0f), new Vector3(0.42f, 0.06f, 0.42f), Stones[1], true);
        Prim(PrimitiveType.Cylinder, t, "Pillar", new Vector3(0f, 0.38f, 0f), new Vector3(0.16f, 0.27f, 0.16f), Stones[0]);
        Prim(PrimitiveType.Cube, t, "Platform", new Vector3(0f, 0.68f, 0f), new Vector3(0.4f, 0.07f, 0.4f), Stones[1]);
        PrimM(PrimitiveType.Cube, t, "Light Box", new Vector3(0f, 0.84f, 0f), new Vector3(0.26f, 0.26f, 0.26f), lanternMat);
        MeshObj(Cone(4), t, "Cap", new Vector3(0f, 0.96f, 0f), new Vector3(0.7f, 0.28f, 0.7f), Stones[2], false, new Vector3(0f, 45f, 0f));
        Prim(PrimitiveType.Sphere, t, "Knob", new Vector3(0f, 1.26f, 0f), Vector3.one * 0.1f, Stones[2]);
        if (LanternLights)
        {
            var l = new GameObject("Glow").AddComponent<Light>();
            l.transform.SetParent(t, false);
            l.transform.localPosition = new Vector3(0f, 0.84f, 0f);
            l.type = LightType.Point;
            l.color = new Color(1f, 0.78f, 0.5f);
            l.range = 4f;
            l.intensity = 1.4f;
        }
    }

    static void Bench(Transform parent, Vector3 pos, float yaw)
    {
        var t = Prop(parent, "Bench", pos, yaw);
        Prim(PrimitiveType.Cube, t, "Seat", new Vector3(0f, 0.32f, 0f), new Vector3(1.1f, 0.07f, 0.36f), Vermilion, true);
        foreach (float x in new[] { -0.42f, 0.42f })
            Prim(PrimitiveType.Cube, t, "Leg", new Vector3(x, 0.15f, 0f), new Vector3(0.08f, 0.3f, 0.3f), WoodDark);
    }

    static void MountainPeak(Transform parent, Vector3 pos, float radius, float height)
    {
        var t = Prop(parent, "Mountain", pos, Rand(0f, 60f));
        MeshObj(Cone(7), t, "Slope", Vector3.zero, new Vector3(radius * 2f, height, radius * 2f), Mountain);
        MeshObj(Cone(7), t, "Snow Cap", new Vector3(0f, height * 0.62f, 0f), new Vector3(radius * 2f * 0.4f, height * 0.39f, radius * 2f * 0.4f), Snow);
        MeshObj(Cone(7), t, "Forest Skirt", new Vector3(0f, -0.05f, 0f), new Vector3(radius * 2.2f, height * 0.22f, radius * 2.2f), Pine);
    }

    // ================================================================= NATURE
    static void SakuraTree(Transform parent, Vector3 pos, float s, bool sacred)
    {
        var t = Prop(parent, sacred ? "Sacred Sakura" : "Sakura", pos, Rand(0f, 360f));
        t.localScale = Vector3.one * s;
        var trunk = Prop(t, "Trunk", Vector3.zero, 0f);
        trunk.localRotation = Quaternion.Euler(Rand(-8f, 8f), 0f, Rand(-10f, 10f));
        Prim(PrimitiveType.Cylinder, trunk, "Trunk", new Vector3(0f, 0.55f, 0f), new Vector3(0.22f, 0.55f, 0.22f), Bark, true);
        Prim(PrimitiveType.Cylinder, trunk, "Branch", new Vector3(0.22f, 1.05f, 0f), new Vector3(0.1f, 0.3f, 0.1f), Bark, false, new Vector3(0f, 0f, -40f));
        Prim(PrimitiveType.Cylinder, trunk, "Branch", new Vector3(-0.2f, 1.0f, 0.1f), new Vector3(0.09f, 0.28f, 0.09f), Bark, false, new Vector3(20f, 0f, 38f));
        float[,] crowns = { { 0f, 1.45f, 0f, 1.25f }, { 0.55f, 1.3f, 0.2f, 0.85f }, { -0.5f, 1.25f, -0.15f, 0.9f }, { 0.1f, 1.85f, -0.1f, 0.8f }, { -0.1f, 1.3f, 0.55f, 0.7f } };
        for (int k = 0; k < 5; k++)
            MeshObj(Ico(), trunk, "Blossoms", new Vector3(crowns[k, 0], crowns[k, 1], crowns[k, 2]),
                    new Vector3(crowns[k, 3], crowns[k, 3] * 0.82f, crowns[k, 3]), Blossoms[rng.Next(Blossoms.Length)], false,
                    new Vector3(Rand(0f, 40f), Rand(0f, 360f), Rand(0f, 40f)));
        if (sacred)   // corda sacra (shimenawa) con le strisce di carta
        {
            Prim(PrimitiveType.Cylinder, trunk, "Shimenawa", new Vector3(0f, 0.62f, 0f), new Vector3(0.54f, 0.05f, 0.54f), new Color32(214, 186, 128, 255));
            for (int k = 0; k < 4; k++)
            {
                float a = k * 90f * Mathf.Deg2Rad;
                Prim(PrimitiveType.Cube, trunk, "Shide", new Vector3(Mathf.Cos(a) * 0.28f, 0.48f, Mathf.Sin(a) * 0.28f), new Vector3(0.06f, 0.2f, 0.02f), Snow, false, new Vector3(0f, -k * 90f, 0f));
            }
        }
    }

    static void PineTree(Transform parent, Vector3 pos, float s)
    {
        var t = Prop(parent, "Pine", pos, Rand(0f, 360f));
        t.localScale = Vector3.one * s;
        Prim(PrimitiveType.Cylinder, t, "Trunk", new Vector3(0f, 0.5f, 0f), new Vector3(0.18f, 0.5f, 0.18f), Bark, true);
        float[,] layers = { { 0.3f, 0.85f, 0f, 1.0f }, { -0.25f, 1.15f, 0.1f, 0.85f }, { 0.05f, 1.45f, -0.1f, 0.7f } };
        for (int k = 0; k < 3; k++)
            MeshObj(Ico(), t, "Needles", new Vector3(layers[k, 0], layers[k, 1], layers[k, 2]), new Vector3(layers[k, 3], layers[k, 3] * 0.42f, layers[k, 3]),
                    k == 1 ? MossDark : Pine, false, new Vector3(0f, Rand(0f, 360f), 0f));
    }

    // Piccola sponda erbosa nel laghetto, con un ciliegio o un sasso
    static void Islet(Transform parent, Vector3 pos, float s)
    {
        var t = Prop(parent, "Islet", pos, Rand(0f, 360f));
        MeshObj(Ico(), t, "Bank", new Vector3(0f, 0f, 0f), new Vector3(2.2f * s, 0.5f, 1.8f * s), Moss);
        double r = rng.NextDouble();
        if (r < 0.5) SakuraTree(t, new Vector3(0f, 0.2f, 0f), Rand(0.6f, 0.85f) / s, false);
        else if (r < 0.75) MeshObj(Ico(), t, "Rock", new Vector3(0.2f, 0.2f, 0f), new Vector3(0.7f, 0.5f, 0.6f), Stones[rng.Next(3)]);
        else PineTree(t, new Vector3(0f, 0.2f, 0f), Rand(0.5f, 0.7f) / s);
    }

    static void Koi(Transform parent, Vector2 center, int count)
    {
        Color32[] cols = { new Color32(240, 120, 60, 255), new Color32(250, 244, 236, 255), new Color32(236, 90, 70, 255) };
        for (int k = 0; k < count; k++)
        {
            var p = center + new Vector2(Rand(-1.2f, 1.2f), Rand(-1.2f, 1.2f));
            Prim(PrimitiveType.Sphere, parent, "Koi", new Vector3(p.x, GroundY + 0.02f, p.y), new Vector3(0.12f, 0.05f, 0.34f), cols[rng.Next(cols.Length)], false, new Vector3(0f, Rand(0f, 360f), 0f));
        }
    }

    static void LilyPads(Transform parent, int count)
    {
        for (int k = 0, guard = 0; k < count && guard < 400; guard++)
        {
            float x = Rand(-7f, 25f), z = Rand(-9f, 14f);
            if (!FreeWater(x, z, 0.6f)) continue;
            float r = Rand(0.25f, 0.45f);
            Prim(PrimitiveType.Cylinder, parent, "Lily Pad", new Vector3(x, GroundY + 0.01f, z), new Vector3(r, 0.01f, r), MossDark);
            if (rng.NextDouble() < 0.3)
                Prim(PrimitiveType.Sphere, parent, "Lily Flower", new Vector3(x, GroundY + 0.06f, z), Vector3.one * 0.12f, CherryMist);
            k++;
        }
    }

    // Petali caduti su terrazze e acqua
    static void PetalScatter(Transform parent, int count)
    {
        var g = Group("Petals", parent);
        for (int k = 0; k < count; k++)
        {
            float x, y, z;
            if (rng.NextDouble() < 0.6)
            {
                var t = Terraces[rng.Next(Terraces.Length)];
                x = t.x + Rand(-t.sx / 2f + 0.1f, t.sx / 2f - 0.1f); z = t.z + Rand(-t.sz / 2f + 0.1f, t.sz / 2f - 0.1f); y = t.top + 0.005f;
            }
            else { x = Rand(-6f, 24f); z = Rand(-8f, 13f); y = GroundY + 0.005f; }
            Prim(PrimitiveType.Cube, g, "Petal", new Vector3(x, y, z), new Vector3(0.09f, 0.01f, 0.06f), Blossoms[rng.Next(Blossoms.Length)], false, new Vector3(0f, Rand(0f, 180f), 0f));
        }
    }

    static bool FreeWater(float x, float z, float d)
    {
        foreach (var t in Terraces)
            if (Mathf.Abs(x - t.x) < t.sx / 2f + d && Mathf.Abs(z - t.z) < t.sz / 2f + d) return false;
        // corridoi di scale, ponti e torii nell'acqua
        Vector2[] keep = { new Vector2(0f, -4f), new Vector2(13.2f, -5.8f), new Vector2(20.2f, 6.5f), new Vector2(10.2f, 7.1f), new Vector2(9.6f, 8.6f), new Vector2(3.5f, 1.5f), new Vector2(10f, 4.7f), new Vector2(7.4f, 0f) };
        foreach (var k in keep) if ((new Vector2(x, z) - k).magnitude < 1.8f + d) return false;
        return z < 15f;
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
        Undo.RecordObject(sun, "Sakura Lighting");
        Undo.RecordObject(sun.transform, "Sakura Lighting");
        sun.color = new Color(1f, 0.84f, 0.82f);
        sun.intensity = 1.2f;
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(28f, -40f, 0f);

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.84f, 0.74f, 0.92f);
        RenderSettings.ambientEquatorColor = new Color(0.94f, 0.76f, 0.82f);
        RenderSettings.ambientGroundColor = new Color(0.42f, 0.4f, 0.5f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = new Color(0.93f, 0.83f, 0.89f);
        RenderSettings.fogDensity = 0.008f;

        // cielo rosa del tramonto (rosa in alto, lavanda all'orizzonte come la foschia)
        var sky = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Sky/Sakura Sky.mat");
        if (sky != null) { RenderSettings.skybox = sky; DynamicGI.UpdateEnvironment(); }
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
            Debug.Log($"[Sakura] Livello centrato sotto '{character.name}', alzato a Y = {spawnPoint.position.y:0.##}");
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
            Debug.Log($"[Sakura] '{GroundObjectName}' non trovato: livello a Y = {LevelHeight}");
            return LevelHeight;
        }
        return rend.bounds.max.y + 0.05f - GroundY * LevelScale;   // laghetto 5 cm sopra il pavimento
    }

    // ================================================================= LOW-POLY MESHES
    // Cono a N lati (tetti, montagne) e icosaedro (chiome dei ciliegi), con le facce piatte
    // come nei diorami low-poly. Vengono salvati come asset nella cartella dei materiali.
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
        Debug.Log($"[Sakura] Trovati {models.Count} modelli in {ModelsFolder}");
    }

    static GameObject FindModel(string[] names)
    {
        foreach (var n in names)
            if (models.TryGetValue(n.ToLowerInvariant(), out var go)) return go;
        return null;
    }

    static GameObject Kenney(string[] names, Transform parent, Vector3 pos, float yaw = 0f, float scale = 1f,
                             bool collider = true, bool recolor = false)
    {
        var go = KenneyOptional(names, parent, pos, yaw, scale, collider, recolor);
        if (go != null) return go;
        Debug.LogWarning($"[Sakura] Modello mancante: {names[0]} (segnaposto creato)");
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
                for (int i = 0; i < mats.Length; i++) mats[i] = SakuraMaterial(mats[i]);
                r.sharedMaterials = mats;
            }
        return go;
    }

    // ---------------------------------------------------------------- recolor (palette sakura)
    static Material SakuraMaterial(Material src)
    {
        if (src == null) return null;
        if (sakuraMaterials.TryGetValue(src, out var cached)) return cached;
        EnsureFolder(MaterialsFolder);
        string path = $"{MaterialsFolder}/Sakura_{Safe(src.name)}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(src);
            var tex = src.mainTexture;
            var st = tex != null ? SakuraTexture(tex) : null;
            if (st != null) m.mainTexture = st;
            else m.color = Recolor(src.color);
            AssetDatabase.CreateAsset(m, path);
        }
        sakuraMaterials[src] = m;
        return m;
    }

    static Texture2D SakuraTexture(Texture src)
    {
        if (sakuraTextures.TryGetValue(src, out var cached)) return cached;
        string srcPath = AssetDatabase.GetAssetPath(src);
        string outPath = $"{MaterialsFolder}/{Path.GetFileNameWithoutExtension(srcPath)}_sakura.png";
        var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(outPath);
        if (existing != null) { sakuraTextures[src] = existing; return existing; }
        if (string.IsNullOrEmpty(srcPath) || !File.Exists(srcPath)) { sakuraTextures[src] = null; return null; }

        var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!t.LoadImage(File.ReadAllBytes(srcPath))) { sakuraTextures[src] = null; return null; }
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
        sakuraTextures[src] = result;
        return result;
    }

    static Color Recolor(Color c)
    {
        Color.RGBToHSV(c, out float h, out float s, out float v);
        h *= 360f;
        Color Tint(Color32 b, float refV) { float k = v / refV; Color bc = b; return new Color(Mathf.Min(1, bc.r * k), Mathf.Min(1, bc.g * k), Mathf.Min(1, bc.b * k), c.a); }
        if (s < 0.3f) { float l = Mathf.Min(1f, v * 1.45f + 0.12f); return new Color(0.82f * l, 0.79f * l, 0.86f * l, c.a); } // grigio -> pietra lavanda
        if (h >= 240f && h <= 300f) return Tint(Stones[1], 0.89f);                          // viola -> muro di pietra
        if (h > 300f && h <= 340f) return Tint(FadedPetal, 0.95f);                          // rosa -> petalo
        if (h >= 90f && h <= 175f) return Tint(Moss, 0.80f);                                // verde -> muschio
        if (h >= 30f && h < 60f) return Tint(Wood, 1f);                                     // giallo -> legno
        if (h < 30f || h > 340f) return Tint(Vermilion, 1f);                                // arancio/rosso -> vermiglio
        if (h > 175f && h < 240f) return Tint(MorningDew, 0.85f);                           // blu -> azzurro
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
        Cached($"SK_{ColorUtility.ToHtmlStringRGB(c)}_{Mathf.RoundToInt(smoothness * 100)}", () => NewLit(c, smoothness));

    static Material MatEmissive(Color c, Color emission, float smoothness) =>
        Cached($"SK_EM_{ColorUtility.ToHtmlStringRGB(c)}_{ColorUtility.ToHtmlStringRGB(emission)}", () =>
        {
            var m = NewLit(c, smoothness);
            m.EnableKeyword("_EMISSION");
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", emission);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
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
}