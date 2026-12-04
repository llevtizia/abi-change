using UnityEngine;

// Camminata "a papera" per un modello senza scheletro (ABI-3D):
// mentre il personaggio si muove, il modello fa un piccolo saltello a ogni passo,
// dondola a destra e a sinistra e si inclina un po' in avanti. Da fermo torna dritto
// e "respira" piano. Va sul figlio con la grafica (ABI-3D Model), non sul personaggio:
// la rotazione verso la direzione di marcia la fa gia' il personaggio.
public class AbiWaddle : MonoBehaviour
{
    [Header("Camminata")]
    [Tooltip("Passi al secondo a velocita' normale")]
    [SerializeField] float stepsPerSecond = 3.2f;
    [Tooltip("Altezza del saltello a ogni passo, in metri")]
    [SerializeField] float bounce = 0.07f;
    [Tooltip("Dondolio destra/sinistra, in gradi")]
    [SerializeField] float sway = 7f;
    [Tooltip("Inclinazione in avanti mentre cammina, in gradi")]
    [SerializeField] float lean = 4f;
    [Tooltip("Velocita' (m/s) a cui la camminata e' piena")]
    [SerializeField] float fullSpeed = 3f;

    [Header("Da fermo")]
    [Tooltip("Quanto 'respira' da fermo (0 = niente)")]
    [SerializeField] float breathe = 0.012f;

    CharacterController _controller;
    Vector3 _basePos, _baseScale;
    Quaternion _baseRot;
    Vector3 _lastPos;
    float _phase, _amount;

    void Awake()
    {
        _controller = GetComponentInParent<CharacterController>();
        _basePos = transform.localPosition;
        _baseRot = transform.localRotation;
        _baseScale = transform.localScale;
        _lastPos = transform.parent != null ? transform.parent.position : transform.position;
    }

    void LateUpdate()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        // velocita' orizzontale (dal movimento reale, cosi' funziona anche sulle piattaforme)
        var root = transform.parent != null ? transform.parent : transform;
        Vector3 delta = root.position - _lastPos; delta.y = 0f;
        _lastPos = root.position;
        float speed = delta.magnitude / dt;
        bool grounded = _controller == null || _controller.isGrounded;
        if (speed > 20f) speed = 0f;   // teletrasporto / respawn

        float target = grounded ? Mathf.Clamp01(speed / fullSpeed) : 0f;
        _amount = Mathf.MoveTowards(_amount, target, dt * 4f);
        _phase += dt * stepsPerSecond * Mathf.PI * Mathf.Lerp(0.6f, 1f, _amount) * (_amount > 0.01f ? 1f : 0f);

        float step = Mathf.Abs(Mathf.Sin(_phase));                 // un saltello per ogni passo
        float side = Mathf.Sin(_phase);                            // dondolio: un lato per passo
        float idle = Mathf.Sin(Time.time * 2.2f) * breathe * (1f - _amount);

        transform.localPosition = _basePos + Vector3.up * (step * bounce * _amount) / Mathf.Max(0.0001f, root.lossyScale.y);
        transform.localRotation = _baseRot * Quaternion.Euler(lean * _amount, 0f, side * sway * _amount);
        transform.localScale = new Vector3(_baseScale.x * (1f - idle * 0.5f), _baseScale.y * (1f + idle), _baseScale.z * (1f - idle * 0.5f));
    }
}
