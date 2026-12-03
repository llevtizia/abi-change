// CoinCounter.cs  —  mettilo in Assets/Scripts (NON nella cartella Editor)
// Mostra "Monete 3/15" in alto a destra e, quando le hai prese tutte, lancia
// l'evento "On All Collected" (dall'Inspector puoi collegarci quello che vuoi:
// aprire un passaggio, attivare uno switch, mostrare un messaggio...).
// Lo script SolarpunkLevelBuilder lo crea da solo nel gruppo Gameplay.

using UnityEngine;
using UnityEngine.Events;

public class CoinCounter : MonoBehaviour
{
    public bool showOnScreen = true;
    public string label = "Monete";
    public int fontSize = 30;
    public Color textColor = new Color(1f, 0.82f, 0.25f);

    [Tooltip("Chiamato una volta, quando l'ultima moneta viene raccolta")]
    public UnityEvent onAllCollected;

    bool done;
    float pulse;
    GUIStyle style;

    void OnEnable() => Coin.OnCollected += HandleCoin;
    void OnDisable() => Coin.OnCollected -= HandleCoin;

    void HandleCoin(Coin coin)
    {
        pulse = 1f;
        if (!done && Coin.All.Count > 0 && Coin.Collected >= Coin.All.Count)
        {
            done = true;
            Debug.Log("[Coins] Tutte le monete raccolte!");
            onAllCollected?.Invoke();
        }
    }

    void Update()
    {
        if (pulse > 0f) pulse = Mathf.Max(0f, pulse - Time.deltaTime * 3f);
    }

    void OnGUI()
    {
        if (!showOnScreen || Coin.All.Count == 0) return;
        if (style == null) { style = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold }; style.normal.textColor = Color.white; style.alignment = TextAnchor.UpperRight; }
        style.fontSize = Mathf.RoundToInt(fontSize * (1f + pulse * 0.25f));

        string text = done ? $"{label} {Coin.Collected}/{Coin.All.Count}  ★" : $"{label} {Coin.Collected}/{Coin.All.Count}";
        var rect = new Rect(Screen.width - 624, 18, 600, 60); // in alto a destra, per non coprire la barra della vita

        var old = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.45f);                 // ombra
        GUI.Label(new Rect(rect.x + 2, rect.y + 2, rect.width, rect.height), text, style);
        GUI.color = textColor;
        GUI.Label(rect, text, style);
        GUI.color = old;
    }
}