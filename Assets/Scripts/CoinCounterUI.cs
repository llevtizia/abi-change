// CoinCounterUI.cs  —  bubble delle monete nel HUD (prefab Required, sotto i passi)
// Mostra le monete che hai (anche dai livelli prima) e, piu' piccolo, quelle prese in
// questo livello: "13 3/10". Quando c'e' questa bubble, CoinCounter non disegna piu'
// la vecchia scritta in alto a destra.

using TMPro;
using UnityEngine;

public class CoinCounterUI : MonoBehaviour
{
    [SerializeField] TMP_Text _coinsText;
    [Tooltip("Mostra anche le monete prese in questo livello (es. 3/10)")]
    [SerializeField] bool _showLevelCount = true;

    public static bool IsShown { get; private set; }

    int _wallet = -1, _collected = -1, _total = -1;
    float _pulse;
    Vector3 _baseScale;

    void Awake() => _baseScale = transform.localScale;

    void OnEnable() { IsShown = true; Coin.OnCollected += Pulse; }
    void OnDisable() { IsShown = false; Coin.OnCollected -= Pulse; }

    void Pulse(Coin _) => _pulse = 1f;

    void Update()
    {
        int wallet = InventoryManager.HasInstance && Coin.Item != null ? InventoryManager.Instance.CountOf(Coin.Item) : Coin.Collected;
        int collected = Coin.Collected, total = Coin.All.Count;
        if (wallet != _wallet || collected != _collected || total != _total)
        {
            _wallet = wallet; _collected = collected; _total = total;
            _coinsText.text = _showLevelCount && total > 0
                ? $"{wallet} <size=60%><color=#00000099>{collected}/{total}</color></size>"
                : wallet.ToString();
        }
        if (_pulse > 0f) _pulse = Mathf.Max(0f, _pulse - Time.unscaledDeltaTime * 3f);
        transform.localScale = _baseScale * (1f + _pulse * 0.12f);   // piccolo "pop" quando prendi una moneta
    }
}
