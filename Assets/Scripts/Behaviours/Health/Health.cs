using System.Collections;
using System.Collections.Generic;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.Events;

[AddComponentMenu("Hero Blocks/Abilities/Health")]
public class Health : MonoBehaviour
{
    [field: SerializeField]
    public int MaxHealth { get; private set; }
    [field: SerializeField]
    public int CurrentHealth { get; private set; }


    [SerializeField] AudioClip hitSound;
    [SerializeField] AudioClip deathSound;
    [SerializeField] GameObject deathEffectPrefab;
    [SerializeField] UnityEvent onDeath;

    public bool IsPlayer { get; private set; }

    Coroutine hitAnimationCoroutine;

    void Awake()
    {
        IsPlayer = GetComponentInParent<PlayerController>() != null;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);
    }

    public void Heal(int amount)
    {
        CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0, MaxHealth);
        HealthEvent.Trigger(HealthEventType.Heal, amount, this, null);
    }

    public void TakeDamage(IDamager damager)
    {
        CurrentHealth = Mathf.Clamp(CurrentHealth - damager.Damage, 0, MaxHealth);
        HealthEvent.Trigger(HealthEventType.Damage, damager.Damage, this, damager);
        if (hitAnimationCoroutine != null)
        {
            StopCoroutine(hitAnimationCoroutine);
        }

        if (CurrentHealth > 0)
        {
            hitAnimationCoroutine = StartCoroutine(HitAnimation());
            if (hitSound != null)
                MMSoundManagerSoundPlayEvent.Trigger(hitSound, MMSoundManagerPlayOptions.Default);

            return;
        }

        HealthEvent.Trigger(HealthEventType.Death, damager.Damage, this, damager);
        onDeath.Invoke();

        if (deathSound != null)
            MMSoundManagerSoundPlayEvent.Trigger(deathSound, MMSoundManagerPlayOptions.Default);

        if (deathEffectPrefab != null)
        {
            Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }

    IEnumerator HitAnimation()
    {
        var renderers = GetComponentsInChildren<Renderer>();
        Dictionary<Renderer, Material[]> originalMaterials = new();

        SetColliders(false);

        foreach (var renderer in renderers)
        {
            originalMaterials.Add(renderer, renderer.materials);
        }

        for (int i = 0; i < 4; i++)
        {
            foreach (var renderer in renderers)
            {
                var materials = i % 2 == 0 ? new Material[] { LevelManager.Instance.GameSettings.HitMaterial } : originalMaterials[renderer];
                renderer.materials = materials;
            }
            yield return new WaitForSeconds(0.1f);
        }

        hitAnimationCoroutine = null;

        SetColliders(true);
    }

    void SetColliders(bool value)
    {
        var colliders = GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            if (!collider.isTrigger) continue;
            collider.enabled = value;
        }
    }

    void OnDestroy()
    {
        if (hitAnimationCoroutine != null)
        {
            StopCoroutine(hitAnimationCoroutine);
        }
    }
}
