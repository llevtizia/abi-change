// SolarpunkLevelBuilder.cs  —  versione "Overgrown"
// Mettilo in:  Assets/Editor/SolarpunkLevelBuilder.cs   (sostituisce la versione precedente)
// Menu:        Tools > Build Solarpunk Level
//
// Costruisce nella scena aperta il livello "Overgrown Solarpunk": isole Kenney
// ricolorate (pietra muschiosa, ruggine, verde-giallo), pozze d'acqua con riflessi,
// lastre chiare crepate, un viadotto ad archi con un treno coperto d'edera,
// rovine con tetti-giardino, serre, pannelli solari e turbine.
// I pezzi che non esistono nel kit sono fatti con primitive (cubi, cilindri, sfere).
// Se un modello Kenney manca compare un segnaposto rosa "MISSING_<nome>".

using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class SolarpunkLevelBuilder
{
    // ---------------------------------------------------------------- settings
    const string ModelsFolder = "Assets/Art/Platform/Models";
    const string MaterialsFolder = "Assets/Art/Platform/Materials/Solarpunk";
    const string RootName = "Solarpunk Level";
    const float LevelScale = 2f;          // pezzi Kenney piccoli, Character alto 2 m
    // Altezza del livello. Se nella scena c'e' un oggetto con questo nome, lo script
    // misura la sua superficie e mette l'acqua 5 cm sopra. Altrimenti usa LevelHeight.
    const string GroundObjectName = "Grass Block";

    // Orientamento del livello.
    // AlignToCamera = true: il percorso (partenza -> bandiera) viene girato nella stessa
    // direzione in cui guarda la camera, e il livello viene spostato in modo che il
    // PlayerSpawn sia sotto il personaggio. Il personaggio NON viene ruotato
    // (lo sprite 2D resta rivolto alla camera): viene solo alzato sopra l'isola di partenza.
    // AlignToCamera = false: usa LevelYaw (-90 = percorso lungo +Z).
    const bool AlignToCamera = true;
    const float LevelYaw = -90f;
    const string CharacterObjectName = "Platform Character";
    const float LevelHeight = 0.65f;
    const bool RecolorKenney = true;      // ricolora isole/piattaforme con la palette "overgrown"
    const bool ApplyLighting = true;      // sole caldo, luce ambiente, nebbia leggera

    // ---------------------------------------------------------------- palette
    static readonly Color32[] Foliage =
    {
        new Color32(150, 200, 52, 255), new Color32(124, 182, 40, 255), new Color32(172, 214, 70, 255),
        new Color32(104, 160, 44, 255), new Color32(186, 222, 92, 255),
    };
    static readonly Color32 Stone = new Color32(204, 200, 186, 255);
    static readonly Color32 StoneDark = new Color32(168, 164, 150, 255);
    static readonly Color32 Rust = new Color32(142, 80, 48, 255);
    static readonly Color32 RustLight = new Color32(186, 112, 58, 255);
    static readonly Color32 Cream = new Color32(236, 228, 200, 255);
    static readonly Color32 TrainGreen = new Color32(132, 182, 62, 255);
    static readonly Color32 Glass = new Color32(44, 62, 72, 255);
    static readonly Color32 Water = new Color32(46, 136, 205, 255);
    static readonly Color32 IslandGrass = new Color32(150, 202, 54, 255);
    static readonly Color32 IslandStone = new Color32(178, 174, 154, 255);
    static readonly Color32 Slab = new Color32(232, 230, 220, 255);
    static readonly Color32 Orange = new Color32(244, 162, 48, 255);
    static readonly Color32 SolarBlue = new Color32(40, 78, 160, 255);

    const float WaterY = -0.55f;
    // Viadotto sul lato +Z (a specchio rispetto alla versione precedente).
    // Face = -1: i dettagli (finestrini, porte, edera, ruggine, liane) guardano verso le isole (-Z).
    const float ViaductZ = 15f, Deck = 4.4f, Face = -1f;

    // ---------------------------------------------------------------- state
    static Dictionary<string, GameObject> models;
    static Dictionary<string, Material> materials;
    static Dictionary<Material, Material> vibesMaterials;
    static Dictionary<Texture, Texture2D> vibesTextures;
    static System.Random rng;
    static Transform root;
    static Transform spawnPoint;

    static readonly Vector3[] Islands =
    {
        new Vector3(0, 0, 0), new Vector3(5, 0, 0), new Vector3(2.5f, -0.3f, 4.8f), new Vector3(10, 1, 4),
        new Vector3(10, 1, 9), new Vector3(14.8f, 1, 6.3f), new Vector3(4, 2, 10), new Vector3(18, 3, 0.5f),
    };

    [MenuItem("Tools/Build Solarpunk Level")]
    public static void Build()
    {
        if (!AssetDatabase.IsValidFolder(ModelsFolder))
        {
            EditorUtility.DisplayDialog("Solarpunk Level", "Cartella non trovata:\n" + ModelsFolder +
                "\n\nControlla il percorso in cima allo script (ModelsFolder).", "OK");
            return;
        }
        var existing = GameObject.Find(RootName);
        if (existing != null)
        {
            if (!EditorUtility.DisplayDialog("Solarpunk Level",
                    "Nella scena c'e' gia' \"" + RootName + "\". Vuoi sostituirlo?", "Sostituisci", "Annulla"))
                return;
            Undo.DestroyObjectImmediate(existing);
        }

        LoadModels();
        materials = new Dictionary<string, Material>();
        vibesMaterials = new Dictionary<Material, Material>();
        vibesTextures = new Dictionary<Texture, Texture2D>();
        rng = new System.Random(11);

        var rootGo = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(rootGo, "Build Solarpunk Level");
        root = rootGo.transform;

        BuildLevel();
        root.localScale = Vector3.one * LevelScale;
        PlaceLevel(ComputeLevelHeight());
        if (ApplyLighting) SetupLighting();

        EditorSceneManager.MarkSceneDirty(rootGo.scene);
        Selection.activeGameObject = rootGo;
        AssetDatabase.SaveAssets();
        Debug.Log("[Solarpunk] Livello creato.");
    }

    // ================================================================= LEVEL
    static void BuildLevel()
    {
        Transform water = Group("Water"), ground = Group("Ground"), islands = Group("Islands"),
                  plats = Group("Platforms"), coins = Group("Coins"), nature = Group("Nature"),
                  ruins = Group("Ruins"), energy = Group("Energy"), viaduct = Group("Viaduct"),
                  gameplay = Group("Gameplay");

        // --- pozze d'acqua (con collider: acqua bassa, ci si cammina)
        var sea = Prim(PrimitiveType.Cube, water, "Water", new Vector3(0f, WaterY - 0.05f, 0f),
                       new Vector3(100f, 0.1f, 100f), Water, true);
        sea.GetComponent<Renderer>().sharedMaterial = Mat(Water, 0.6f);
        Prim(PrimitiveType.Cube, water, "WaterBed", new Vector3(9f, WaterY - 0.35f, 3.5f), new Vector3(40f, 0.1f, 30f), new Color32(28, 92, 150, 255));
        var probe = new GameObject("ReflectionProbe").AddComponent<ReflectionProbe>();
        probe.transform.SetParent(water, false);
        probe.transform.localPosition = new Vector3(9f, 1.5f, 3.5f);
        probe.size = new Vector3(44f, 16f, 44f) * LevelScale;   // quadrato: copre il livello anche ruotato
        probe.mode = ReflectionProbeMode.Realtime;
        probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
        probe.RenderProbe();   // calcolalo subito, anche fuori dal Play

        // --- isole Kenney
        foreach (var p in Islands)
            if (KenneyOptional(new[] { "platform-grass-large-round" }, islands, p, 0f, 1f, true, true) == null)
                Island(islands, p);

        // --- lastre chiare crepate + muschio + lenticchie d'acqua
        // lastre spostate a mano nella scena (indice della lastra -> nuova posizione)
        var slabMoved = new Dictionary<int, Vector3>
        {
            { 20, new Vector3(16.1f, -0.54f, 9.13f) },
            { 29, new Vector3(-3.49f, -0.51f, 9.67f) },
        };
        int slabs = 0, guard = 0;
        while (slabs < 55 && guard++ < 2000)
        {
            float x = Rand(-9f, 27f), z = Rand(-9f, 17f);
            if (!FarFromIslands(x, z, 3.1f) || (x > 9f && x < 13f && z > -3f && z < 17f)) continue;   // canale libero
            float w = Rand(1.2f, 2.8f), d = Rand(1.0f, 2.4f);
            Color32[] slabCols = { Slab, new Color32(222, 220, 208, 255), new Color32(238, 236, 228, 255) };
            var s = Prim(PrimitiveType.Cube, ground, "Slab", new Vector3(x, WaterY + 0.04f, z), new Vector3(w, 0.14f, d),
                         slabCols[rng.Next(3)], true, new Vector3(0, Rand(-15f, 15f), 0));
            if (slabMoved.TryGetValue(slabs, out var moved)) s.transform.localPosition = moved;
            int moss = rng.Next(1, 5);
            for (int k = 0; k < moss; k++)
                Prim(PrimitiveType.Sphere, s.transform.parent, "Moss",
                     new Vector3(x + Rand(-w, w) / 2f, WaterY + 0.12f, z + Rand(-d, d) / 2f),
                     new Vector3(1, 0.25f, 1) * Rand(0.3f, 0.8f), Leaf());
            slabs++;
        }
        var duck = Group("Duckweed", water);
        for (int k = 0; k < 260; k++)
        {
            float x = Rand(-9f, 27f), z = Rand(-9f, 17f);
            if (!FarFromIslands(x, z, 2.4f)) continue;
            float r = Rand(0.12f, 0.44f);
            Prim(PrimitiveType.Sphere, duck, "Duckweed", new Vector3(x, WaterY + 0.01f, z), new Vector3(r, r * 0.15f, r), Leaf());
        }

        // --- viadotto + treno
        BuildViaduct(viaduct, -4, 24);
        BuildTrain(viaduct, 1.5f, 3);

        // --- piattaforme e salti
        Kenney(new[] { "platform" }, plats, new Vector3(6.31f, 0.5f, 3.06f), recolor: true).transform.localScale = new Vector3(1.3f, 1f, 1.1f);
        Kenney(new[] { "platform" }, plats, new Vector3(6.43f, 1.19f, 4.63f), recolor: true);
        Kenney(new[] { "platform-falling", "platform" }, plats, new Vector3(6.47f, 1.6f, 7.94f), recolor: true).transform.localScale = new Vector3(1.5f, 1f, 1.5f);
        Kenney(new[] { "platform-medium", "platform" }, plats, new Vector3(14.08f, 1.23f, 2.48f), 0f, 1.5f, recolor: true);
        Kenney(new[] { "platform" }, plats, new Vector3(14.55f, 1.57f, 0.745f), 0f, 1.5f, recolor: true);
        Kenney(new[] { "platform-falling", "platform" }, plats, new Vector3(14.08f, 2.73f, -0.6f), 0f, 1.5f, recolor: true);
        Kenney(new[] { "platform" }, plats, new Vector3(4.09f, 2.29f, 13.07f), recolor: true);    // dalla collina delle turbine...
        Kenney(new[] { "platform" }, plats, new Vector3(2.51f, 2.83f, 12.8f), recolor: true);
        Kenney(new[] { "platform" }, plats, new Vector3(1.25f, 3.55f, 12.86f), recolor: true);
        Kenney(new[] { "platform" }, plats, new Vector3(-0.411f, 4.069f, 12.6f), recolor: true).transform.localScale = new Vector3(1.8f, 1f, 1.2f);
        Kenney(new[] { "platform" }, plats, new Vector3(-2.042f, 4.432f, 12.6f), 0f, 1.1f, recolor: true);   // ...fino al viadotto
        Kenney(new[] { "platform" }, plats, new Vector3(13.75f, 1.41f, 9.79f), recolor: true).transform.localScale = new Vector3(1.8f, 1f, 1.8f);
        Kenney(new[] { "platform" }, plats, new Vector3(14.78f, 2.471f, 11.76f), recolor: true).transform.localScale = new Vector3(1.8f, 1f, 1.8f);
        Kenney(new[] { "platform" }, plats, new Vector3(15.78f, 3.9f, 12.6f), recolor: true).transform.localScale = new Vector3(1.8f, 1f, 1.2f);
        // scalinata di mattoni
        Kenney(new[] { "brick" }, plats, new Vector3(11.2f, 3.4f, 0.2f));
        Kenney(new[] { "brick" }, plats, new Vector3(12.76f, 2.442f, 0.734f));
        Kenney(new[] { "brick" }, plats, new Vector3(13.341f, 1.91f, 1.24f));
        // scaletta di mattoni per salire sul tetto del treno
        Kenney(new[] { "brick" }, plats, new Vector3(-0.4f, Deck + 0.55f, ViaductZ));
        Kenney(new[] { "brick" }, plats, new Vector3(0.115f, 5.677f, ViaductZ));
        Kenney(new[] { "brick" }, plats, new Vector3(0.363f, 6.031f, 14.371f));
        Kenney(new[] { "brick" }, plats, new Vector3(1.145f, 6.432f, 13.977f));

        // --- spawn + traguardo
        var spawn = new GameObject("PlayerSpawn").transform;
        spawn.SetParent(gameplay, false);
        spawn.localPosition = new Vector3(-1f, 0.6f, 0.6f);
        spawnPoint = spawn;
        var flag = Kenney(new[] { "flag" }, gameplay, new Vector3(19.2f, 3.5f, 1f), -30f, 2f, collider: false);
        FlagGoal(flag);
        DoubleSidedFlag(flag);   // il telo si vede anche da dietro

        // --- monete (percorso + bonus sul tetto del treno)
        Vector3[] coinPos =
        {
            new Vector3(1.2f, .5f, .2f),
            new Vector3(4f, .5f, .8f),
            new Vector3(5.962f, 1.068f, 2.874f),
            new Vector3(14.5f, 2.55f, 1.8f),
            new Vector3(16.62f, 3.73f, -0.85f),
            new Vector3(6.01f, 2.38f, 7.2f),
            new Vector3(8.11f, 1.85f, 4.64f),
            new Vector3(2.209f, 3.264f, 12.554f),
            new Vector3(0f, 4.45f, 12.6f),
            new Vector3(14.18f, 7f, 14.72f),
        };
        var coinType = System.Type.GetType("Coin, Assembly-CSharp");
        if (coinType == null)
            Debug.LogWarning("[Solarpunk] Script 'Coin' non trovato: le monete non saranno raccoglibili. Metti Coin.cs e CoinCounter.cs in Assets/Scripts.");
        for (int i = 0; i < coinPos.Length; i++)
        {
            var p = coinPos[i];
            var coin = Kenney(new[] { "coin", "coin-gold" }, coins, p, 30f, 1f, collider: false);
            if (coin != null) coin.name = $"Coin {i + 1:00}";   // "Coin 01" = prima riga della lista, e cosi' via
            if (coinType != null && coin != null) coin.AddComponent(coinType);   // gira, ondeggia e si raccoglie
        }
        // contatore a schermo "Coins 3/16" (script CoinCounter)
        var counterType = System.Type.GetType("CoinCounter, Assembly-CSharp");
        if (counterType != null)
        {
            var counter = new GameObject("CoinCounter");
            counter.transform.SetParent(gameplay, false);
            counter.AddComponent(counterType);
        }
        else if (coinType != null)
            Debug.LogWarning("[Solarpunk] Script 'CoinCounter' non trovato: le monete si raccolgono, ma senza contatore a schermo.");

        // --- vegetazione
        Vector3[] treePos =
        {
            new Vector3(-1.5f, .5f, -1.5f), new Vector3(.5f, .5f, -1.9f), new Vector3(5.2f, .5f, -1.8f),
            new Vector3(6.8f, .5f, -.4f), new Vector3(-1.8f, .5f, 1.8f), new Vector3(9f, 1.5f, 9.8f),
            new Vector3(11.768f, 1.5f, 8.212f), new Vector3(12f, 1.5f, 2.8f), new Vector3(19.3f, 3.5f, -1f),
            new Vector3(16.8f, 3.5f, 1.9f), new Vector3(2.729f, 2.5f, 8.416f), new Vector3(15.8f, 1.55f, 8.2f),
        };
        foreach (var p in treePos) Tree(nature, p, Rand(0.9f, 1.25f));
        Vector2[] bigTrees = { new Vector2(-7, -2), new Vector2(-6, 6), new Vector2(25, -1), new Vector2(24, 9), new Vector2(-4, -6), new Vector2(20, -6) };
        foreach (var p in bigTrees) Tree(nature, new Vector3(p.x, WaterY + 0.1f, p.y), Rand(1.8f, 2.3f));

        for (int k = 0; k < 40; k++)
        {
            var c = Islands[rng.Next(Islands.Length)];
            float a = Rand(0f, Mathf.PI * 2f), r = Rand(0.5f, 2.1f);
            var pos = c + new Vector3(Mathf.Cos(a) * r, 0.5f, Mathf.Sin(a) * r);
            KenneyOptional(new[] { rng.NextDouble() < 0.5 ? "grass" : "grass-small" }, nature, pos, Rand(0f, 360f), 1f, false, true);
        }
        foreach (var i in Islands)
        {
            Flowers(nature, i + Vector3.up * 0.5f, 10, 2f);
            Ivy(nature, i + new Vector3(0, 0.15f, 2.3f), new Vector3(1.6f, 0.15f, 0.2f), 5, 0.12f, 0.25f);   // muschio che scende dal bordo
        }
        // fiori spostati a mano nella scena (indice del fiore -> nuova posizione)
        var flowerMoved = new Dictionary<int, Vector3> { { 67, new Vector3(4.893f, 2.497f, 11.704f) } };
        int flowerIndex = 0;
        foreach (Transform t in nature)
            if (t.name == "Flower" && flowerMoved.TryGetValue(flowerIndex++, out var fp)) t.localPosition = fp;

        // --- rovine, serre, energia
        RuinHouse(ruins, new Vector3(9f, 1.5f, 3.4f), -20f);
        RuinHouse(ruins, new Vector3(11.2f, 1.5f, 5.2f), 15f);
        RuinHouse(ruins, new Vector3(10f, 1.5f, 8.4f), 0f);
        Greenhouse(ruins, new Vector3(14.5f, 1.55f, 6f), 10f);
        Greenhouse(ruins, new Vector3(4.5f, 0.5f, -0.5f), -15f);
        Vector3[] panels = { new Vector3(13.6f, 1.55f, 7.6f), new Vector3(15.4f, 1.55f, 7.6f), new Vector3(14.5f, 1.55f, 4.6f),
                             new Vector3(1.6f, 0.2f, 4.6f), new Vector3(3.4f, 0.2f, 4.4f), new Vector3(2.5f, 0.2f, 6f) };
        foreach (var p in panels) SolarPanel(energy, p);
        Turbine(energy, new Vector3(3.3f, 2.5f, 9.3f));
        Turbine(energy, new Vector3(5.4f, 2.5f, 10.6f));

        // --- oggetti piazzati a mano nella scena
        BuildHandPlaced(Group("Props"));

        // --- nuvole bianche sopra l'acqua, intorno alle isole
        BuildClouds(Group("Clouds"));
    }

    // ================================================================= NUVOLE
    // Nuvole "a batuffolo" fatte di sfere bianche, basse sopra l'acqua e lontane dalle isole,
    // cosi' la camera (che guarda dall'alto) le vede ai lati senza coprire il personaggio.
    // Galleggiano piano avanti e indietro (CloudDrift). Non hanno collider e non fanno ombra.
    const int CloudCount = 16;
    const float CloudMinY = 1.3f, CloudMaxY = 2.4f;   // coordinate del livello (scala 2): poco sopra le isole, cosi' non coprono il personaggio
    const float CloudIslandDistance = 3.6f;           // distanza minima dal centro delle isole

    static void BuildClouds(Transform parent)
    {
        var crng = new System.Random(23);               // generatore a parte: non cambia il resto del livello
        float R(float a, float b) => a + (float)crng.NextDouble() * (b - a);
        var mat = CloudMat();
        var placed = new List<Vector3>();
        for (int tries = 0; placed.Count < CloudCount && tries < 2000; tries++)
        {
            var p = new Vector3(R(-7f, 25f), R(CloudMinY, CloudMaxY), R(-7f, 11f));                    // z < 11: lontane dal viadotto
            if (!FarFromIslands(p.x, p.z, CloudIslandDistance)) continue;
            if (placed.Exists(q => new Vector2(q.x - p.x, q.z - p.z).magnitude < 4.5f)) continue;
            placed.Add(p);
        }
        for (int i = 0; i < placed.Count; i++)
        {
            var cloud = Prop(parent, "Cloud" + (i + 1), placed[i], R(0f, 360f));
            int puffs = 4 + crng.Next(4);
            float length = R(1.6f, 2.8f);
            for (int k = 0; k < puffs; k++)
            {
                float u = puffs == 1 ? 0f : k / (puffs - 1f) - 0.5f;          // da un capo all'altro
                float size = R(0.9f, 1.4f) * (1f - Mathf.Abs(u) * 0.8f);        // piu' grandi al centro
                var pos = new Vector3(u * length, size * 0.25f + R(-0.05f, 0.1f), R(-0.35f, 0.35f));
                var puff = Prim(PrimitiveType.Sphere, cloud, "Puff", pos, new Vector3(size, size * 0.8f, size), Color.white);
                var r = puff.GetComponent<Renderer>();
                r.sharedMaterial = mat;
                r.shadowCastingMode = ShadowCastingMode.Off;
                r.receiveShadows = false;
            }
            // base piatta, come le nuvole dei cartoni
            var flat = Prim(PrimitiveType.Sphere, cloud, "Base", new Vector3(0f, 0.05f, 0f), new Vector3(length + 1f, 0.45f, 1.2f), Color.white);
            var fr = flat.GetComponent<Renderer>();
            fr.sharedMaterial = mat; fr.shadowCastingMode = ShadowCastingMode.Off; fr.receiveShadows = false;
            var drift = cloud.gameObject.AddComponent<CloudDrift>();
            drift.distance = R(0.8f, 1.6f);
            drift.period = R(30f, 55f);
        }
    }

    // bianco, opaco, con un po' di luce propria: resta bianco anche dal lato in ombra
    static Material CloudMat()
    {
        string path = $"{MaterialsFolder}/SP_Cloud.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m != null) return m;
        EnsureFolder(MaterialsFolder);
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        m = new Material(shader);
        // il channel mixer del Volume aggiunge il 10% di rosso al verde e al blu:
        // un filo di verde in meno qui fa uscire le nuvole bianche invece che verdine
        var cloudWhite = new Color(1f, 0.9f, 1f);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", cloudWhite);
        if (m.HasProperty("_Color")) m.SetColor("_Color", cloudWhite);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0f);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0f);
        if (m.HasProperty("_SpecularHighlights")) { m.SetFloat("_SpecularHighlights", 0f); m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF"); }
        if (m.HasProperty("_EnvironmentReflections")) { m.SetFloat("_EnvironmentReflections", 0f); m.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF"); }
        m.SetColor("_EmissionColor", cloudWhite * 0.5f);   // piu' alta diventa azzurra
        AssetDatabase.CreateAsset(m, path);
        m.EnableKeyword("_EMISSION");                  // va riattivata dopo CreateAsset, se no URP la toglie
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        EditorUtility.SetDirty(m);
        return m;
    }

    // ================================================================= TRAGUARDO
    // Quando il personaggio tocca la bandiera accende lo switch "Good".
    // La condizione di fine del LevelLogic (switch "Good" = On) diventa vera e il livello è vinto.
    // Il trigger sta su un figlio ("FlagGoal") perché ColliderTrigger, con Disable On Trigger,
    // spegne l'oggetto su cui si trova: così si spegne il trigger e la bandiera resta visibile.
    const string FlagSwitchID = "Good";

    // Il telo della bandiera Kenney ha le facce solo davanti: da dietro sparisce e resta solo l'asta.
    // Una copia del suo materiale con "Render Face: Both" lo fa vedere da tutti e due i lati.
    // Usato da tutti i builder (ognuno ha la sua copia, perche' i colori della bandiera cambiano).
    internal static void DoubleSidedFlag(GameObject flag)
    {
        if (flag == null || !flag.TryGetComponent<Renderer>(out var r) || r.sharedMaterial == null) return;
        var src = r.sharedMaterial;
        if (src.HasProperty("_Cull") && src.GetFloat("_Cull") == (float)CullMode.Off) return;   // gia' a doppia faccia
        const string folder = "Assets/Art/Platform/Materials/Flags";
        if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets/Art/Platform/Materials", "Flags");
        string path = $"{folder}/{src.name} DoubleSided.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null) { mat = new Material(src); AssetDatabase.CreateAsset(mat, path); }
        else mat.CopyPropertiesFromMaterial(src);
        if (mat.HasProperty("_Cull")) mat.SetFloat("_Cull", (float)CullMode.Off);
        mat.doubleSidedGI = true;
        EditorUtility.SetDirty(mat);
        r.sharedMaterial = mat;
    }

    // usato anche da DesertLevelBuilder
    internal static void FlagGoal(GameObject flag)
    {
        if (flag == null) return;
        var goal = new GameObject("FlagGoal");
        goal.transform.SetParent(flag.transform, false);

        // box un po' più largo della bandiera: circa 3 x 4 x 3 m nel mondo
        var box = goal.AddComponent<BoxCollider>();
        box.isTrigger = true;
        var mf = flag.GetComponentInChildren<MeshFilter>();
        Bounds b = mf != null && mf.sharedMesh != null ? mf.sharedMesh.bounds : new Bounds(new Vector3(0f, 0.6f, 0f), new Vector3(0.3f, 1.2f, 0.3f));
        box.center = b.center;
        box.size = new Vector3(0.75f, Mathf.Max(b.size.y, 1f), 0.75f);

        var action = goal.AddComponent<ActionTrigger>();
        action.SetAction(new Action
        {
            type = ActionType.Switch,
            switchID = FlagSwitchID,
            switchEventType = SwitchEventType.BooleanSet,
            booleanState = SwitchBooleanState.On,
        });
        EnsureLevelSwitch(FlagSwitchID);

        var trigger = goal.AddComponent<ColliderTrigger>();
        var so = new SerializedObject(trigger);
        so.FindProperty("_collisionBehaviour").enumValueIndex = (int)CollisionBehaviour.PlayerOnly;
        so.FindProperty("_disableOnTrigger").boolValue = true;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Aggiunge lo switch alla lista del LevelLogic della scena, se non c'è già.
    static void EnsureLevelSwitch(string id)
    {
        var logic = Object.FindAnyObjectByType<LevelLogic>(FindObjectsInactive.Include);
        if (logic == null)
        {
            Debug.LogWarning($"[Solarpunk] LevelLogic non trovato: aggiungi a mano lo switch \"{id}\".");
            return;
        }
        var switches = new List<Switch>(logic.LevelSwitches ?? new Switch[0]);
        if (switches.Exists(s => s != null && s.ID == id)) return;

        Undo.RecordObject(logic, "Add Level Switch");
        switches.Add(new Switch(id, SwitchType.Boolean));
        logic.SetData(logic.LevelDescription, logic.EndCondition, switches.ToArray());
        PrefabUtility.RecordPrefabInstancePropertyModifications(logic);
        EditorUtility.SetDirty(logic);
    }

    // ================================================================= OGGETTI MESSI A MANO
    // Oggetti che erano stati piazzati a mano nella scena, salvati qui.
    // Coordinate del livello come il resto dello script: il livello ha scala 2,
    // quindi scala 0.5 = grandezza originale del modello.
    const string KenneyKit = "Assets/Art/Platform/Models/kenney_platformer-kit/Models/";

    static void BuildHandPlaced(Transform props)
    {
        // zona in cui la nebbia si dirada
        var fog = new GameObject("FogZone");
        fog.transform.SetParent(props, false);
        Place(fog.transform, new Vector3(-1.3f, -0.575f, -9.9f), 90f, 0.5f);
        var fogZone = fog.AddComponent<FogZone>();        // aggiunge da solo il BoxCollider
        fogZone.densityInside = 0.002f;
        fogZone.fadeTime = 1f;
        var fogBox = fog.GetComponent<BoxCollider>();
        fogBox.isTrigger = true;
        fogBox.center = Vector3.zero;
        fogBox.size = new Vector3(95f, 50f, 30f);

        // forziere spento (si può accendere con un'azione)
        var chest = PlaceAsset(KenneyKit + "OBJ format/chest.obj", props, "chest", new Vector3(-3.425f, 0.525f, -0.06f), 90f, 0.5f);
        if (chest != null) chest.SetActive(false);

        // piante e fiori vicino alla partenza
        PlaceAsset(KenneyKit + "FBX format/plant.fbx", props, "plant", new Vector3(-1.635f, 0.495f, -0.94f), 90f, 0.5f);
        PlaceAsset(KenneyKit + "FBX format/plant.fbx", props, "plant (1)", new Vector3(-1.395f, 0.495f, -1.075f), 90f, 0.5f);
        PlaceAsset(KenneyKit + "FBX format/plant.fbx", props, "plant (2)", new Vector3(-1.81f, 0.495f, -1.58f), 90f, 0.5f);
        PlaceAsset(KenneyKit + "FBX format/flowers-tall.fbx", props, "flowers-tall", new Vector3(-1.735f, 0.475f, -1.27f), 90f, 0.5f);
        PlaceAsset(KenneyKit + "OBJ format/flowers.obj", props, "flowers", new Vector3(-0.67f, 0.495f, -1.4438f), 90f, 0.5f);
        PlaceAsset(KenneyKit + "OBJ format/flowers-tall.obj", props, "flowers-tall (1)", new Vector3(1.915f, 0.465f, -0.6408f), 90f, 0.5f);
        PlaceAsset(KenneyKit + "FBX format/flowers.fbx", props, "flowers (1)", new Vector3(-1.63f, 0.485f, 1.25f), 90f, 0.5f);

        // forziere che dà le Jumping Shoes
        var itemsChest = PlaceAsset("Assets/Prefabs/General/PreviousItemsChest.prefab", props, "PreviousItemsChest",
                                    new Vector3(1.46f, 0.525f, -0.88f), 90f, 0.5f);
        if (itemsChest != null)
        {
            var icon = itemsChest.transform.Find("InteractionCanvas/Image") as RectTransform;
            if (icon != null) icon.anchoredPosition3D = new Vector3(-0.82f, 0.88f, 0.87f);
            var logic = itemsChest.transform.Find("ChestInteractionLogic");
            var inventoryChest = logic != null ? logic.GetComponent<InventoryChest>() : null;
            if (inventoryChest != null)
            {
                var trigger = logic.gameObject.AddComponent<ActionTrigger>();
                trigger.SetAction(new Action
                {
                    type = ActionType.AddItem,
                    itemData = AssetDatabase.LoadAssetAtPath<ItemData>("Assets/Data/Abilities/Jumping Shoes.asset"),
                    quantity = 1,
                });
                UnityEventTools.AddVoidPersistentListener(inventoryChest.OnInteract, trigger.Execute);
                PrefabUtility.RecordPrefabInstancePropertyModifications(inventoryChest);
            }
        }

        // cartelli
        Sign(props, "Sign", new Vector3(6.97f, 0.44f, 0.6f), 229.91f, new Color(1f, 0.58431375f, 0f),
             "Keep walking until you reach the flag.", "Every step counts!");
        Sign(props, "Sign (1)", new Vector3(4.935f, 2.446f, 11.23f), 229.91f, new Color(1f, 0.58601606f, 0f),
             "Keep going!");

        // oggetto vuoto (il modello della rampa era stato tolto): lasciato per fedeltà alla scena
        var slope = new GameObject("block-grass-large-slope");
        slope.transform.SetParent(props, false);
        Place(slope.transform, new Vector3(-3.0841f, -0.55f, 1.3918f), 90f, 0.5f);

        // frecce verso la meta
        PlaceAsset(KenneyKit + "FBX format/arrows.fbx", props, "arrows", new Vector3(8.9833f, 1.51f, 5.5432f), 275f, 1f);
    }

    static void Sign(Transform parent, string name, Vector3 pos, float yaw, Color iconColor, params string[] lines)
    {
        var sign = PlaceAsset("Assets/Prefabs/General/Sign.prefab", parent, name, pos, yaw, 0.5f);
        if (sign == null) return;
        var board = sign.transform.Find("sign");                 // il cartello è alzato di 0.12 rispetto al prefab
        if (board != null) board.localPosition = new Vector3(0f, 0.12f, 0f);

        var npc = sign.GetComponent<SpeakerNpc>();
        var so = new SerializedObject(npc);
        var dialogue = so.FindProperty("defaultDialogue");
        dialogue.arraySize = lines.Length;      // le righe nuove copiano lo stile della prima
        for (int i = 0; i < lines.Length; i++)
            dialogue.GetArrayElementAtIndex(i).FindPropertyRelative("line.text").stringValue = lines[i];
        so.ApplyModifiedPropertiesWithoutUndo();

        var icon = sign.transform.Find("InteractionCanvas/Image");
        var image = icon != null ? icon.GetComponent<UnityEngine.UI.Image>() : null;
        if (image != null)
        {
            image.color = iconColor;
            PrefabUtility.RecordPrefabInstancePropertyModifications(image);
        }
    }

    static GameObject PlaceAsset(string path, Transform parent, string name, Vector3 pos, float yaw, float scale)
    {
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (asset == null)
        {
            Debug.LogWarning("[Solarpunk] Asset mancante: " + path);
            return null;
        }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
        go.name = name;
        Place(go.transform, pos, yaw, scale);
        return go;
    }

    static void Place(Transform t, Vector3 pos, float yaw, float scale)
    {
        t.localPosition = pos;
        t.localRotation = Quaternion.Euler(0f, yaw, 0f);
        t.localScale = Vector3.one * scale;
    }

    // ================================================================= VIADUCT & TRAIN
    static void BuildViaduct(Transform parent, int x0, int x1)
    {
        var v = Group("ViaductStructure", parent);
        var xs = new List<int>();
        for (int x = x0; x <= x1; x += 4) xs.Add(x);
        var vineList = new List<Transform>();

        foreach (int x in xs)
        {
            Prim(PrimitiveType.Cube, v, "Pillar", new Vector3(x, (Deck - 0.6f) / 2f, ViaductZ), new Vector3(1.2f, Deck + 0.6f, 1.8f), Stone, true);
            Prim(PrimitiveType.Cube, v, "RustStreak", new Vector3(x + Rand(-.35f, .35f), Deck - 1.2f, ViaductZ + Face * 0.91f), new Vector3(0.25f, 1.4f, 0.02f), RustLight);
            Ivy(v, new Vector3(x, Rand(0.6f, 2.5f), ViaductZ + Face * 0.9f), new Vector3(0.55f, 0.9f, 0.05f), 9, 0.12f, 0.32f);
        }
        for (int i = 0; i < xs.Count - 1; i++)
        {
            float cx = (xs[i] + xs[i + 1]) / 2f, span = xs[i + 1] - xs[i] - 1.2f, r = span / 2f;
            Prim(PrimitiveType.Cube, v, "Spandrel", new Vector3(cx, Deck - 0.45f, ViaductZ), new Vector3(span, 0.9f, 1.6f), StoneDark, true);
            for (int k = 0; k < 10; k++)                                   // conci dell'arco
            {
                float t = Mathf.PI * (k + 0.5f) / 10f;
                var pos = new Vector3(cx + Mathf.Cos(t) * r, Deck - 1.15f + Mathf.Sin(t) * r * 0.65f - r * 0.65f, ViaductZ);
                Prim(PrimitiveType.Cube, v, "ArchStone", pos, new Vector3(0.42f, 0.42f, 1.6f), Stone, false, new Vector3(0, 0, t * Mathf.Rad2Deg - 90f));
            }
            int vines = rng.Next(2, 5);
            for (int k = 0; k < vines; k++)                                // liane che pendono
            {
                float L = Rand(0.6f, 2.2f);
                vineList.Add(Prim(PrimitiveType.Cube, v, "Vine", new Vector3(cx + Rand(-r, r), Deck - 0.9f - L / 2f, ViaductZ + Face * 0.85f), new Vector3(0.07f, L, 0.07f), Leaf()).transform);
            }
        }
        // ritocco fatto a mano nella scena (dic 2026): seconda liana del terzo arco spostata.
        // Applicato dopo la generazione, cosi' la sequenza casuale (rng) del resto del livello non cambia.
        if (vineList.Count > 8)
            vineList[8].localPosition = new Vector3(5.99f, 3.13f, vineList[8].localPosition.z);
        float mid = (x0 + x1) / 2f, len = x1 - x0 + 2.4f;
        Prim(PrimitiveType.Cube, v, "GirderDeck", new Vector3(mid, Deck + 0.27f, ViaductZ), new Vector3(len, 0.55f, 2.3f), Rust, true);
        Prim(PrimitiveType.Cube, v, "GirderLine", new Vector3(mid, Deck + 0.2f, ViaductZ + Face * 1.16f), new Vector3(len, 0.08f, 0.02f), new Color32(96, 54, 34, 255));
        foreach (float dz in new[] { -0.45f, 0.45f })
            Prim(PrimitiveType.Cube, v, "Rail", new Vector3(mid, Deck + 0.6f, ViaductZ + dz), new Vector3(len, 0.08f, 0.1f), new Color32(90, 84, 78, 255));
        for (int k = 0; k < 26; k++)
            Prim(PrimitiveType.Sphere, v, "Ivy", new Vector3(Rand(x0, x1), Deck + Rand(0.1f, 0.7f), ViaductZ + Face * 1.1f),
                 new Vector3(1, 0.7f, 1) * Rand(0.3f, 0.7f), Leaf());
        Color32 metal = new Color32(90, 90, 92, 255);
        for (int x = x0 + 2; x < x1; x += 8)                               // pali della catenaria
        {
            Prim(PrimitiveType.Cube, v, "CatenaryPole", new Vector3(x, Deck + 1.9f, ViaductZ - Face * 1.05f), new Vector3(0.08f, 3.2f, 0.08f), metal);
            Prim(PrimitiveType.Cube, v, "CatenaryArm", new Vector3(x, Deck + 3.4f, ViaductZ - Face * 0.55f), new Vector3(0.08f, 0.08f, 1.1f), metal);
        }
        Prim(PrimitiveType.Cube, v, "Wire", new Vector3(mid, Deck + 3.4f, ViaductZ), new Vector3(x1 - x0 + 2f, 0.03f, 0.03f), new Color32(60, 60, 60, 255));
    }

    static void BuildTrain(Transform parent, float x0, int cars)
    {
        var t = Group("OvergrownTrain", parent);
        const float L = 5f, W = 1.45f, H = 1.55f;
        float y0 = Deck + 0.65f;
        for (int c = 0; c < cars; c++)
        {
            var car = Group("Car" + (c + 1), t);
            float cx = x0 + c * (L + 0.3f) + L / 2f;
            Prim(PrimitiveType.Cube, car, "Bogies", new Vector3(cx, y0 + 0.15f, ViaductZ), new Vector3(L, 0.3f, W * 0.8f), new Color32(60, 58, 56, 255), true);
            Prim(PrimitiveType.Cube, car, "BodyGreen", new Vector3(cx, y0 + 0.3f + H * 0.3f, ViaductZ), new Vector3(L, H * 0.6f, W), TrainGreen, true);
            Prim(PrimitiveType.Cube, car, "BodyCream", new Vector3(cx, y0 + 0.3f + H * 0.8f, ViaductZ), new Vector3(L, H * 0.4f, W), Cream, true);
            Prim(PrimitiveType.Cube, car, "Roof", new Vector3(cx, y0 + 0.3f + H + 0.05f, ViaductZ), new Vector3(L * 0.98f, 0.1f, W * 0.9f), new Color32(220, 212, 184, 255), true);
            for (int k = 0; k < 5; k++)
            {
                float wx = cx - L / 2f + 0.6f + k * 0.95f;
                Prim(PrimitiveType.Cube, car, "Window", new Vector3(wx, y0 + 0.3f + H * 0.68f, ViaductZ + Face * (W / 2f + 0.01f)), new Vector3(0.6f, 0.55f, 0.02f), Glass);
            }
            Prim(PrimitiveType.Cube, car, "Door", new Vector3(cx - 0.15f, y0 + 0.85f, ViaductZ + Face * (W / 2f + 0.012f)), new Vector3(0.55f, 1f, 0.02f), new Color32(110, 160, 54, 255));
            Ivy(car, new Vector3(cx, y0 + 0.9f, ViaductZ + Face * W / 2f), new Vector3(L / 2f, 0.55f, 0.05f), 26, 0.1f, 0.28f);
            Ivy(car, new Vector3(cx, y0 + H + 0.45f, ViaductZ), new Vector3(L / 2.2f, 0.1f, 0.5f), 10, 0.12f, 0.3f);
        }
        float nose = x0 + cars * (L + 0.3f) - 0.3f;
        Prim(PrimitiveType.Cube, t, "Windshield", new Vector3(nose + 0.01f, y0 + 0.3f + H * 0.7f, ViaductZ), new Vector3(0.02f, 0.6f, 1.1f), Glass);
        foreach (float dz in new[] { -0.5f, 0.5f })
            Prim(PrimitiveType.Sphere, t, "Headlight", new Vector3(nose + 0.02f, y0 + 0.6f, ViaductZ + dz), Vector3.one * 0.14f, new Color32(255, 250, 220, 255));
    }

    // ================================================================= PROPS
    // Isola rotonda: disco di pietra muschiosa con sopra un prato verde (5 m di diametro, come il pezzo Kenney)
    static void Island(Transform parent, Vector3 pos)
    {
        var isl = Prop(parent, "Island", pos, Rand(0f, 360f));
        Prim(PrimitiveType.Cylinder, isl, "Stone", new Vector3(0, 0.22f, 0), new Vector3(5f, 0.22f, 5f), IslandStone, true);
        Prim(PrimitiveType.Cylinder, isl, "StoneBase", new Vector3(0, -0.15f, 0), new Vector3(4.4f, 0.2f, 4.4f), new Color32(150, 146, 128, 255));
        Prim(PrimitiveType.Cylinder, isl, "Grass", new Vector3(0, 0.46f, 0), new Vector3(4.7f, 0.04f, 4.7f), IslandGrass);
    }

    static void Tree(Transform parent, Vector3 pos, float s)
    {
        var tr = Prop(parent, "Tree", pos, Rand(0f, 360f));
        tr.localScale = Vector3.one * s;
        Prim(PrimitiveType.Cylinder, tr, "Trunk", new Vector3(0, 0.45f, 0), new Vector3(0.2f, 0.45f, 0.2f), new Color32(120, 86, 60, 255), true);
        var c = Leaf();
        float[,] crowns = { { 0, 1.0f, 0, .55f }, { .35f, 1.25f, -.1f, .4f }, { -.3f, 1.2f, .15f, .42f }, { .05f, 1.55f, 0, .35f } };
        for (int k = 0; k < 4; k++)
            Prim(PrimitiveType.Sphere, tr, "Leaves", new Vector3(crowns[k, 0], crowns[k, 1], crowns[k, 2]), Vector3.one * crowns[k, 3] * 2f,
                 Shift(c, rng.Next(-10, 19)));
    }

    static void RuinHouse(Transform parent, Vector3 pos, float yaw)
    {
        var h = Prop(parent, "RuinHouse", pos, yaw);
        Prim(PrimitiveType.Cube, h, "Walls", new Vector3(0, 0.5f, 0), new Vector3(1.3f, 1f, 1f), Stone, true);
        Prim(PrimitiveType.Cube, h, "Doorway", new Vector3(-0.25f, 0.28f, 0.5f), new Vector3(0.3f, 0.55f, 0.04f), new Color32(70, 64, 58, 255));
        Prim(PrimitiveType.Cube, h, "Window", new Vector3(0.32f, 0.6f, 0.5f), new Vector3(0.3f, 0.25f, 0.04f), Glass);
        Prim(PrimitiveType.Cube, h, "RoofSlab", new Vector3(0, 1.06f, 0), new Vector3(1.36f, 0.12f, 1.06f), StoneDark, true);
        for (int k = 0; k < 4; k++)                                         // tetto giardino
            Prim(PrimitiveType.Sphere, h, "RoofGarden", new Vector3(-0.45f + k * 0.3f, 1.2f, Rand(-.3f, .3f)), Vector3.one * Rand(.36f, .6f), Leaf());
        Prim(PrimitiveType.Cube, h, "RoofSolar", new Vector3(0.2f, 1.22f, -0.2f), new Vector3(0.55f, 0.04f, 0.4f), SolarBlue, false, new Vector3(-20, 0, 0));
        Ivy(h, new Vector3(-0.5f, 0.6f, 0.5f), new Vector3(0.2f, 0.45f, 0.05f), 7, 0.1f, 0.2f);
    }

    static void Greenhouse(Transform parent, Vector3 pos, float yaw)
    {
        var g = Prop(parent, "Greenhouse", pos, yaw);
        Color32 glass = new Color32(178, 226, 228, 255);
        Prim(PrimitiveType.Cube, g, "Glass", new Vector3(0, 0.35f, 0), new Vector3(1.4f, 0.7f, 1f), glass, true);
        Prim(PrimitiveType.Cube, g, "Attic", new Vector3(0, 0.8f, 0), new Vector3(0.9f, 0.22f, 1f), glass);
        GableRoof(g, 0.7f, 0.7f, 0.45f, 1.05f, new Color32(206, 240, 238, 255));
        Ivy(g, new Vector3(-0.6f, 0.3f, 0.45f), new Vector3(0.25f, 0.3f, 0.1f), 5, 0.1f, 0.2f);
    }

    static void SolarPanel(Transform parent, Vector3 pos)
    {
        var s = Prop(parent, "SolarPanel", pos, 0f);
        Color32 post = new Color32(110, 110, 112, 255);
        Prim(PrimitiveType.Cube, s, "Post", new Vector3(-0.4f, 0.17f, 0), new Vector3(0.05f, 0.34f, 0.05f), post);
        Prim(PrimitiveType.Cube, s, "Post", new Vector3(0.4f, 0.17f, 0), new Vector3(0.05f, 0.34f, 0.05f), post);
        Prim(PrimitiveType.Cube, s, "Panel", new Vector3(0, 0.38f, 0), new Vector3(1.3f, 0.06f, 0.8f), SolarBlue, true, new Vector3(-25, 0, 0));
        Ivy(s, new Vector3(-0.5f, 0.1f, 0.3f), new Vector3(0.2f, 0.08f, 0.2f), 3, 0.08f, 0.16f);
    }

    static void Turbine(Transform parent, Vector3 pos)
    {
        var t = Prop(parent, "WindTurbine", pos, 35f);
        Color32 white = new Color32(242, 240, 232, 255);
        Prim(PrimitiveType.Cylinder, t, "Tower", new Vector3(0, 1.6f, 0), new Vector3(0.14f, 1.6f, 0.14f), white, true);
        Prim(PrimitiveType.Sphere, t, "Hub", new Vector3(0, 3.2f, 0.1f), Vector3.one * 0.24f, new Color32(225, 225, 220, 255));
        Ivy(t, new Vector3(0, 0.5f, 0), new Vector3(0.12f, 0.5f, 0.12f), 5, 0.07f, 0.14f);
        // asse Y locale del rotore in avanti: lo script "Rotate" lo fa girare come una turbina vera
        var rotor = new GameObject("Rotor").transform;
        rotor.SetParent(t, false);
        rotor.localPosition = new Vector3(0, 3.2f, 0.18f);
        rotor.localRotation = Quaternion.Euler(90f, 0f, 0f);
        for (int k = 0; k < 3; k++)
        {
            float a = k * 120f;
            Prim(PrimitiveType.Cube, rotor, "Blade", Quaternion.Euler(0, a, 0) * Vector3.forward * 0.65f,
                 new Vector3(0.12f, 0.03f, 1.3f), new Color32(250, 250, 246, 255), false, new Vector3(0, a, 0));
        }
        var rotateType = System.Type.GetType("Rotate, Assembly-CSharp");
        if (rotateType != null) rotor.gameObject.AddComponent(rotateType);
    }

    static void GableRoof(Transform parent, float baseY, float halfWidth, float height, float depth, Color color)
    {
        float angle = Mathf.Atan2(height, halfWidth) * Mathf.Rad2Deg;
        float len = Mathf.Sqrt(halfWidth * halfWidth + height * height) + 0.1f;
        float y = baseY + height / 2f;
        Prim(PrimitiveType.Cube, parent, "RoofL", new Vector3(-halfWidth / 2f, y, 0), new Vector3(len, 0.08f, depth), color, false, new Vector3(0, 0, angle));
        Prim(PrimitiveType.Cube, parent, "RoofR", new Vector3(halfWidth / 2f, y, 0), new Vector3(len, 0.08f, depth), color, false, new Vector3(0, 0, -angle));
    }

    static void Ivy(Transform parent, Vector3 center, Vector3 spread, int count, float rMin, float rMax)
    {
        for (int k = 0; k < count; k++)
        {
            var p = center + new Vector3(Rand(-1f, 1f) * spread.x, Rand(-1f, 1f) * spread.y, Rand(-1f, 1f) * spread.z);
            Prim(PrimitiveType.Sphere, parent, "Ivy", p, new Vector3(1f, 0.8f, 1f) * Rand(rMin, rMax) * 2f, Leaf());
        }
    }

    static void Flowers(Transform parent, Vector3 center, int count, float radius)
    {
        Color32[] cols = { Orange, Orange, new Color32(255, 206, 70, 255), new Color32(255, 250, 236, 255) };
        for (int k = 0; k < count; k++)
        {
            float a = Rand(0f, Mathf.PI * 2f), r = Rand(0.3f, radius);
            Prim(PrimitiveType.Sphere, parent, "Flower", center + new Vector3(Mathf.Cos(a) * r, 0.05f, Mathf.Sin(a) * r),
                 Vector3.one * Rand(0.1f, 0.18f), cols[rng.Next(cols.Length)]);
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
        Undo.RecordObject(sun, "Solarpunk Lighting");
        Undo.RecordObject(sun.transform, "Solarpunk Lighting");
        sun.color = new Color(1f, 0.96f, 0.86f);
        sun.intensity = 1.3f;
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(48f, -35f, 0f);

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.62f, 0.78f, 0.95f);
        RenderSettings.ambientEquatorColor = new Color(0.72f, 0.82f, 0.58f);
        RenderSettings.ambientGroundColor = new Color(0.42f, 0.48f, 0.32f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = new Color(0.8f, 0.9f, 0.96f);
        RenderSettings.fogDensity = 0.006f;

        // cielo sfumato (blu in alto, all'orizzonte lo stesso colore della nebbia)
        var sky = AssetDatabase.LoadAssetAtPath<Material>(SkyMaterialPath);
        if (sky != null) { RenderSettings.skybox = sky; DynamicGI.UpdateEnvironment(); }
        else Debug.LogWarning("[Solarpunk] Cielo non trovato: " + SkyMaterialPath);
    }
    const string SkyMaterialPath = "Assets/Art/Sky/ABI Sky.mat";

    // ================================================================= HELPERS
    // Gira il livello verso la camera e lo sposta sotto il personaggio.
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
                // il percorso va lungo +X locale: lo facciamo coincidere con la direzione della camera
                yaw = Mathf.Atan2(-f.z, f.x) * Mathf.Rad2Deg;
            }
            Debug.Log($"[Solarpunk] Camera '{cam.name}': livello ruotato di {yaw:0.#} gradi");
        }
        root.rotation = Quaternion.Euler(0f, yaw, 0f);
        root.position = new Vector3(0f, height, 0f);

        Transform character = FindCharacter();
        if (AlignToCamera && character != null && spawnPoint != null)
        {
            // sposta il livello in modo che il PlayerSpawn finisca sotto il personaggio
            Vector3 delta = character.position - spawnPoint.position;
            root.position += new Vector3(delta.x, 0f, delta.z);
            // alza il personaggio sopra l'isola di partenza, senza ruotarlo
            Undo.RecordObject(character, "Move Character to Spawn");
            character.position = new Vector3(character.position.x, spawnPoint.position.y, character.position.z);
            spawnPoint.rotation = character.rotation;
            Debug.Log($"[Solarpunk] Livello centrato sotto '{character.name}', alzato a Y = {spawnPoint.position.y:0.##}");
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
        var ground = GameObject.Find(GroundObjectName);   // trova solo oggetti attivi
        var rend = ground != null ? ground.GetComponentInChildren<Renderer>() : null;
        if (rend == null)
        {
            Debug.Log($"[Solarpunk] '{GroundObjectName}' non trovato: livello a Y = {LevelHeight}");
            return LevelHeight;
        }
        float groundTop = rend.bounds.max.y;                       // superficie del pavimento, in metri
        float waterTopLocal = WaterY * LevelScale;                  // l'acqua sta 1.1 m sotto il livello
        float y = groundTop + 0.05f - waterTopLocal;
        Debug.Log($"[Solarpunk] Superficie di '{GroundObjectName}' a Y = {groundTop:0.###}. Livello posizionato a Y = {y:0.###}");
        return y;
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
        Debug.Log($"[Solarpunk] Trovati {models.Count} modelli in {ModelsFolder}");
    }

    static GameObject FindModel(string[] names)
    {
        foreach (var n in names)
            if (models.TryGetValue(n.ToLowerInvariant(), out var go)) return go;
        return null;
    }

    static bool FarFromIslands(float x, float z, float d)
    {
        foreach (var i in Islands)
            if (new Vector2(x - i.x, z - i.z).magnitude <= d) return false;
        return true;
    }

    // Pezzo Kenney obbligatorio: se manca, crea un segnaposto rosa.
    static GameObject Kenney(string[] names, Transform parent, Vector3 pos, float yaw = 0f, float scale = 1f,
                             bool collider = true, bool recolor = false)
    {
        var go = KenneyOptional(names, parent, pos, yaw, scale, collider, recolor);
        if (go != null) return go;
        Debug.LogWarning($"[Solarpunk] Modello mancante: {names[0]} (segnaposto creato)");
        string n = names[0];
        bool round = n.Contains("round");
        Vector3 size =
            n.Contains("large") ? new Vector3(5f, 0.5f, 5f) :
            n.Contains("medium") ? new Vector3(3f, 0.55f, 3f) :
            n.Contains("falling") ? new Vector3(2.2f, 0.5f, 2.2f) :
            n.StartsWith("platform") ? new Vector3(2f, 0.55f, 2f) :
            n.Contains("coin") && !n.Contains("block") ? new Vector3(0.4f, 0.4f, 0.1f) :
            n.Contains("flag") ? new Vector3(0.1f, 1.24f, 0.1f) :
            Vector3.one;
        var type = round ? PrimitiveType.Cylinder : PrimitiveType.Cube;
        var scaleV = round ? new Vector3(size.x, size.y / 2f, size.z) : size;
        return Prim(type, parent, "MISSING_" + n, pos + Vector3.up * size.y / 2f, scaleV * scale,
                    new Color32(255, 80, 200, 255), collider, new Vector3(0, yaw, 0));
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
                for (int i = 0; i < mats.Length; i++) mats[i] = VibesMaterial(mats[i]);
                r.sharedMaterials = mats;
            }
        return go;
    }

    // ---------------------------------------------------------------- recolor
    // Crea una copia del materiale Kenney con la colormap ricolorata (viola -> pietra,
    // giallo -> ruggine, verde -> verde-giallo...). Monete, bandiera e blocco moneta
    // non vengono toccati.
    static Material VibesMaterial(Material src)
    {
        if (src == null) return null;
        if (vibesMaterials.TryGetValue(src, out var cached)) return cached;
        EnsureFolder(MaterialsFolder);
        string path = $"{MaterialsFolder}/Vibes_{Safe(src.name)}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(src);
            var tex = src.mainTexture;
            var vt = tex != null ? VibesTexture(tex) : null;
            if (vt != null) m.mainTexture = vt;
            else m.color = Recolor(src.color);
            AssetDatabase.CreateAsset(m, path);
        }
        vibesMaterials[src] = m;
        return m;
    }

    static Texture2D VibesTexture(Texture src)
    {
        if (vibesTextures.TryGetValue(src, out var cached)) return cached;
        string srcPath = AssetDatabase.GetAssetPath(src);
        string outPath = $"{MaterialsFolder}/{Path.GetFileNameWithoutExtension(srcPath)}_vibes.png";
        var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(outPath);
        if (existing != null) { vibesTextures[src] = existing; return existing; }
        if (string.IsNullOrEmpty(srcPath) || !File.Exists(srcPath)) { vibesTextures[src] = null; return null; }

        var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!t.LoadImage(File.ReadAllBytes(srcPath))) { vibesTextures[src] = null; return null; }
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
        vibesTextures[src] = result;
        return result;
    }

    // Stessa regola usata per l'anteprima PNG: si lavora sulla tinta e si conserva la luminosita'.
    static Color Recolor(Color c)
    {
        Color.RGBToHSV(c, out float h, out float s, out float v);
        h *= 360f;
        Color Tint(Color32 b, float refV) { float k = v / refV; Color bc = b; return new Color(Mathf.Min(1, bc.r * k), Mathf.Min(1, bc.g * k), Mathf.Min(1, bc.b * k), c.a); }
        if (s < 0.3f) { float l = Mathf.Min(1f, v * 1.55f + 0.12f); return new Color(0.90f * l, 0.886f * l, 0.824f * l, c.a); }
        if (h >= 240f && h <= 300f) return Tint(new Color32(178, 174, 154, 255), 0.89f);  // viola -> pietra muschiosa
        if (h > 300f && h <= 340f) return Tint(Orange, 0.95f);                             // rosa -> arancio
        if (h >= 90f && h <= 175f) return Tint(new Color32(150, 202, 54, 255), 0.80f);     // verde -> verde-giallo
        if (h >= 30f && h < 60f) return Tint(new Color32(160, 96, 56, 255), 1f);           // giallo -> ruggine
        if (h < 30f || h > 340f) return Tint(new Color32(186, 106, 60, 255), 1f);          // arancio/rosso -> ruggine
        if (h > 175f && h < 240f) return Tint(new Color32(70, 152, 172, 255), 0.85f);      // blu -> verde acqua
        return c;
    }

    // ---------------------------------------------------------------- primitives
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
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.Euler(euler);
        go.transform.localScale = localScale;
        go.GetComponent<Renderer>().sharedMaterial = Mat(color);
        if (!keepCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
        else if (type == PrimitiveType.Cylinder)
        {
            // il cilindro di Unity ha un CapsuleCollider: su un disco piatto non funziona, meglio un MeshCollider
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.AddComponent<MeshCollider>().sharedMesh = go.GetComponent<MeshFilter>().sharedMesh;
        }
        return go;
    }

    // Materiali salvati come asset, cosi' la scena li ritrova quando la riapri.
    static Material Mat(Color c, float smoothness = 0.15f)
    {
        string key = ColorUtility.ToHtmlStringRGB(c) + "_" + Mathf.RoundToInt(smoothness * 100);
        if (materials.TryGetValue(key, out var m)) return m;
        EnsureFolder(MaterialsFolder);
        string path = $"{MaterialsFolder}/SP_{key}.mat";
        m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            bool srp = GraphicsSettings.currentRenderPipeline != null;
            var shader = srp ? Shader.Find("Universal Render Pipeline/Lit") : Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Standard");
            m = new Material(shader);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);
            AssetDatabase.CreateAsset(m, path);
        }
        materials[key] = m;
        return m;
    }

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
    static Color32 Leaf() => Foliage[rng.Next(Foliage.Length)];
    static Color32 Shift(Color32 c, int d) =>
        new Color32((byte)Mathf.Clamp(c.r + d, 0, 255), (byte)Mathf.Clamp(c.g + d, 0, 255), (byte)Mathf.Clamp(c.b + d, 0, 255), 255);
}