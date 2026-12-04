using UnityEngine;

/// Quando il player cade dalle isole lo riporta sull'ultimo punto sicuro.
/// Con Damage > 0 gli toglie anche vita (in OvergrownStation è 0: le cadute non costano nulla).
[AddComponentMenu("Hero Blocks/Abilities/Fall Damage")]
[RequireComponent(typeof(Health))]
public class FallDamage : MonoBehaviour, IDamager
{
    [field: SerializeField, Tooltip("Vita tolta a ogni caduta. 0 = nessun danno, solo ritorno a terra.")]
    public int Damage { get; private set; } = 0;

    public bool IsPlayer => false;

    [Tooltip("Sotto questa altezza (Y) il player è considerato caduto.")]
    [SerializeField] float fallLimitY = -10f;
    [Tooltip("Distanza dal bordo richiesta perché un punto venga salvato come punto di respawn.")]
    [SerializeField] float edgeMargin = 0.6f;
    [SerializeField] LayerMask groundLayers = ~0;

    Health _health;
    CharacterController _characterController;
    Vector3 _lastSafePosition;

    void Awake()
    {
        _health = GetComponent<Health>();
        _characterController = GetComponent<CharacterController>();
        _lastSafePosition = transform.position;
    }

    void Update()
    {
        if (transform.position.y < fallLimitY)
        {
            Respawn();
            return;
        }

        if (IsOnSafeGround())
            _lastSafePosition = transform.position;
    }

    bool IsOnSafeGround()
    {
        if (_characterController != null && !_characterController.isGrounded) return false;

        // Il punto è sicuro solo se c'è terreno anche intorno al player, non solo sotto di lui.
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        Vector3[] offsets = { Vector3.zero, Vector3.forward, Vector3.back, Vector3.left, Vector3.right };
        foreach (var offset in offsets)
        {
            if (!Physics.Raycast(origin + offset * edgeMargin, Vector3.down, 1.5f, groundLayers, QueryTriggerInteraction.Ignore))
                return false;
        }
        return true;
    }

    void Respawn()
    {
        if (PlayerController.Instance != null && PlayerController.Instance.gameObject == gameObject)
            PlayerController.Instance.SetPosition(_lastSafePosition);
        else
            transform.position = _lastSafePosition;

        if (Damage > 0)
            _health.TakeDamage(this);
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 c = transform.position;
        Gizmos.DrawWireCube(new Vector3(c.x, fallLimitY, c.z), new Vector3(20f, 0f, 20f));
    }
#endif
}
