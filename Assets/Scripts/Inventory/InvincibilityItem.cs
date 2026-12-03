using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MoreMountains.Tools;
using UnityEngine;

[CreateAssetMenu(fileName = "Invincibility Star", menuName = "Hero Blocks/Items/Invincibility")]
public class InvincibilityItem : ActivableItemData
{
    [SerializeField] bool consumable;
    [SerializeField] bool waitForInvincibilityEnd;
    [SerializeField] float duration;
    [SerializeField] Material invincibilityMaterial;
    [SerializeField] GameObject particlePrefab;
    [SerializeField] AudioClip audioClip;

    PlayerController _player;

    static List<Collider> _colliders;
    static Dictionary<Renderer, Material[]> _renderers;
    static Coroutine _invincibilityCoroutine;
    static GameObject _particleInstance;

    public override void OnPickup(InventoryItem inventoryItem)
    {
        base.OnPickup(inventoryItem);

        _player = PlayerController.Instance;

        if (_renderers == null)
            _renderers = _player.GetComponentsInChildren<Renderer>().ToDictionary(x => x, x => x.materials);
    }

    protected override void Activate()
    {
        if (_invincibilityCoroutine != null)
        {
            if (waitForInvincibilityEnd) return;

            Dispose();
        }

        MMSoundManagerSoundPlayEvent.Trigger(audioClip, MMSoundManagerPlayOptions.Default);

        if (consumable)
            InventoryManager.Instance.RemoveItem(this, 1);

        int layer = LayerMask.NameToLayer("HurtBox");

        _colliders = _player.GetComponentsInChildren<Collider>().Where(coll => coll.gameObject.layer == layer).ToList();
        SetColliders(_colliders, false);
        _player.StartCoroutine(InvincibilityCo());

    }

    static void SetColliders(IEnumerable<Collider> colliders, bool value)
    {
        foreach (var collider in colliders)
            collider.gameObject.SetActive(value);
    }

    void SetMaterials(bool original)
    {
        foreach (var renderer in _renderers.Keys)
        {
            if (renderer == null) continue;
            renderer.materials = original ? _renderers[renderer] : new Material[] { invincibilityMaterial };
        }
    }

    void Dispose()
    {
        if (_invincibilityCoroutine != null)
        {
            _player.StopCoroutine(_invincibilityCoroutine);
        }
        _invincibilityCoroutine = null;
        if (_colliders != null)
            SetColliders(_colliders, true);

        SetMaterials(true);
        if (_particleInstance != null)
            Destroy(_particleInstance);
    }

    const float MAT_DELAY = 1;
    IEnumerator InvincibilityCo()
    {
        float countdown = duration;
        float materialCountdown = MAT_DELAY;
        bool invMatApplied = invincibilityMaterial != null;
        if (invMatApplied)
            SetMaterials(false);
        if (particlePrefab != null)
            _particleInstance = Instantiate(particlePrefab, _player.transform);

        while (countdown > 0)
        {
            if (invincibilityMaterial != null)
            {
                materialCountdown -= Time.fixedDeltaTime;

                if (materialCountdown < 0)
                {
                    SetMaterials(invMatApplied);
                    invMatApplied = !invMatApplied;
                    materialCountdown = MAT_DELAY;
                }
            }

            countdown -= Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        Dispose();
    }
}
