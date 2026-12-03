using System;
using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "Firegun", menuName = "Hero Blocks/Abilities/Shoot Ability")]
public class ShootAbility : ItemData, IDamager
{
    [field: SerializeField]
    public int Damage { get; protected set; } = 1;

    [SerializeField]
    float fireRate = 0.2f;

    public bool IsPlayer => true;
    public override ItemType Type => ItemType.Ability;
    public override bool Equippable => true;

    Camera _camera;
    FPSPlayer _player;

    Coroutine _shootCoroutine;
    bool _canShoot;

    public override void OnPickup(InventoryItem inventoryItem)
    {
        base.OnPickup(inventoryItem);
        _canShoot = true;
        _shootCoroutine = null;
        _player = PlayerController.Instance as FPSPlayer;
        _camera = Camera.main;
    }

    protected override void OnEquip()
    {
        InputManager.OnShoot.AddListener(Shoot);
        _player.SetWeapon(true);
    }

    protected override void OnUnequip()
    {
        InputManager.OnShoot.RemoveListener(Shoot);
        _player.SetWeapon(false);

        if (_shootCoroutine != null)
        {
            _player.StopCoroutine(_shootCoroutine);
            _shootCoroutine = null;
        }
    }

    void Shoot()
    {
        if (_player == null) return;
        if (!_canShoot) return;

        _player.StartCoroutine(ShootCo());
        _player.ShootFeedbacks?.PlayFeedbacks();
        Ray ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 100, LayerMask.GetMask("HurtBox")))
        {
            Debug.Log($"Hit {hit.collider.name}");
            var health = hit.collider.GetComponentInParent<Health>();
            if (health != null)
            {
                health.TakeDamage(this);
            }
        }
    }

    IEnumerator ShootCo()
    {
        _canShoot = false;
        yield return new WaitForSeconds(fireRate);
        _canShoot = true;
        _shootCoroutine = null;
    }
}
