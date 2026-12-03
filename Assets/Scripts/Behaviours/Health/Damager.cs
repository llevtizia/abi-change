using Unity.InferenceEngine;
using UnityEngine;

[AddComponentMenu("Hero Blocks/Abilities/Damager")]
[RequireComponent(typeof(Collider))]
public class Damager : MonoBehaviour, IDamager
{
    [field: SerializeField]
    public int Damage { get; protected set; } = 1;

    public bool IsPlayer { get; protected set; }

    protected virtual void Awake()
    {
        IsPlayer = GetComponentInParent<PlayerController>() != null;
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("HurtBox")) return;
        Health health = other.GetComponentInParent<Health>();

        Transform t = transform;
        while (t != null)
        {
            if (t.gameObject == other.gameObject)
                return;

            t = t.parent;
        }

        if (health == null) return;
        if (health.IsPlayer == IsPlayer) return;

        health.TakeDamage(this);
    }
}
