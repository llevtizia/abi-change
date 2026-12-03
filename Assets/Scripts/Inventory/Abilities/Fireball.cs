using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Fireball : Damager
{
    Rigidbody _rigidBody;

    float _lifeTime;

    protected override void Awake()
    {
        _rigidBody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        _lifeTime -= Time.deltaTime;
        if (_lifeTime < 0)
            Destroy(gameObject);
    }

    public void Fire(float force, bool isPlayer, float lifeTime)
    {
        _lifeTime = lifeTime;
        IsPlayer = isPlayer;

        _rigidBody.AddRelativeForce(Vector3.forward * force, ForceMode.Impulse);
    }

    protected override void OnTriggerEnter(Collider other)
    {
        Health health = other.GetComponentInParent<Health>();
        if (health == null) return;

        if (health.gameObject == gameObject) return;
        if (transform.parent != null && health.gameObject == transform.parent.gameObject) return;
        if (health.IsPlayer == IsPlayer) return;

        health.TakeDamage(this);
        Destroy(gameObject);
    }
}
