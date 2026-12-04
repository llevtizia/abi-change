// BridgeWalls.cs  —  Assets/Editor
// Muretti invisibili ai lati dei ponti: solo un BoxCollider (niente grafica), cosi' ABI
// non cade dai lati ma entra ed esce dalle estremita' come prima.
// Usato da SakuraLevelBuilder (ponte ad arco, ponte di legno) e DesertLevelBuilder (ponti di corda).

using UnityEngine;

public static class BridgeWalls
{
    public const string WallName = "Side Wall (invisible)";
    const float Height = 1.2f;      // coordinate del livello (x2 nel mondo = 2.4 m, piu' alto di ABI)
    const float Thickness = 0.08f;
    const float EndGap = 0.15f;     // lascia libere le estremita' del ponte

    // Ponte dritto costruito lungo l'asse z locale, da 0 a len, largo width.
    public static void Straight(Transform bridge, float len, float width)
    {
        Clear(bridge);
        float wallLen = Mathf.Max(0.1f, len - 2f * EndGap);
        foreach (float side in new[] { -1f, 1f })
            Wall(bridge, new Vector3(side * (width / 2f + Thickness / 2f), Height / 2f, len / 2f), Quaternion.identity,
                 new Vector3(Thickness, Height, wallLen));
    }

    // Ponte fatto di assi inclinate (es. il ponte ad arco): un muretto per lato accanto a ogni asse.
    public static void FromDecks(Transform bridge, string deckName)
    {
        Clear(bridge);
        var decks = new System.Collections.Generic.List<Transform>();
        foreach (Transform c in bridge) if (c.name == deckName) decks.Add(c);
        foreach (var d in decks)
            foreach (float side in new[] { -1f, 1f })
                Wall(bridge, d.localPosition + d.localRotation * new Vector3(side * (d.localScale.x / 2f + Thickness / 2f), Height / 2f, 0f),
                     d.localRotation, new Vector3(Thickness, Height, d.localScale.z));
    }

    // Per i ponti gia' in una scena: riconosce il tipo dal nome e dai pezzi che contiene.
    public static bool AddTo(Transform bridge)
    {
        if (bridge.name.StartsWith("Arched Bridge")) { FromDecks(bridge, "Deck"); return true; }
        foreach (Transform c in bridge)
            if (c.name == "Rope" || c.name == "Rail")   // corda/ringhiera: lunga quanto il ponte, sul bordo
            {
                Straight(bridge, c.localScale.z, Mathf.Abs(c.localPosition.x) * 2f);
                return true;
            }
        return false;
    }

    static void Clear(Transform bridge)
    {
        for (int i = bridge.childCount - 1; i >= 0; i--)
            if (bridge.GetChild(i).name == WallName) Object.DestroyImmediate(bridge.GetChild(i).gameObject);
    }

    static void Wall(Transform parent, Vector3 pos, Quaternion rot, Vector3 scale)
    {
        var go = new GameObject(WallName, typeof(BoxCollider));
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = rot;
        go.transform.localScale = scale;
        go.isStatic = true;
    }
}
