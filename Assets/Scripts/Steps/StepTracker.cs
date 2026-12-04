using UnityEngine;

/// I passi sono la vita del personaggio.
/// Si parte da una riserva di passi (per ora fissa, poi arriverà dal contapassi del telefono)
/// e ogni metro camminato nel gioco ne consuma. La barra della vita del HUD segue i passi rimasti.
/// Il personaggio non muore: quando i passi finiscono si ferma.
[AddComponentMenu("Hero Blocks/Steps/Step Tracker")]
public class StepTracker : MonoBehaviour
{
    public static StepTracker Instance { get; private set; }

    [Tooltip("Passi a disposizione all'inizio del livello (in futuro: quelli registrati dal contapassi).")]
    [SerializeField] int startingSteps = 6000;
    [Tooltip("Lunghezza di un passo nel gioco, in metri: ogni volta che il personaggio la percorre consuma 1 passo.")]
    [SerializeField] float strideLength = 0.75f;
    [Tooltip("Passi rimasti all'inizio di QUESTO livello. -1 = pieno (Starting Steps). Es. 2000 per partire con la stamina bassa.")]
    [SerializeField] int remainingAtStart = -1;
    [Tooltip("Passi restituiti da una cura (azione Heal, es. la cioccolata del pinguino).")]
    [SerializeField] int healSteps = 1500;

    public int StartingSteps => startingSteps;
    public int RemainingSteps => Mathf.Max(0, Mathf.CeilToInt(_remaining));
    public bool HasSteps => _remaining > 0f;
    /// 0..1, per la barra della vita.
    public float NormalizedSteps => startingSteps > 0 ? Mathf.Clamp01(_remaining / startingSteps) : 0f;

    float _remaining;
    Vector3? _lastPlayerPosition;

    void Awake()
    {
        Instance = this;
        _remaining = remainingAtStart >= 0 ? Mathf.Min(remainingAtStart, startingSteps) : startingSteps;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        var player = PlayerController.Instance;
        if (player == null) { _lastPlayerPosition = null; return; }

        Vector3 position = player.transform.position;
        position.y = 0f;

        if (_lastPlayerPosition.HasValue && IsGrounded(player))
        {
            float moved = Vector3.Distance(position, _lastPlayerPosition.Value);
            if (moved < 1f)   // spostamenti grandi = teletrasporto o ritorno dopo una caduta, non passi
                Spend(moved / strideLength);
        }
        _lastPlayerPosition = position;
    }

    /// Toglie passi.
    public void Spend(float steps)
    {
        if (steps > 0f) _remaining = Mathf.Max(0f, _remaining - steps);
    }

    /// Aggiunge passi (es. in futuro i passi veri dal contapassi).
    public void Add(float steps)
    {
        if (steps > 0f) _remaining = Mathf.Min(startingSteps, _remaining + steps);
    }

    /// Una cura (azione Heal): restituisce healSteps passi, senza superare Starting Steps.
    public void Heal() => Add(healSteps);

    static bool IsGrounded(PlayerController player)
    {
        var cc = player.GetComponent<CharacterController>();
        return cc == null || cc.isGrounded;
    }
}
