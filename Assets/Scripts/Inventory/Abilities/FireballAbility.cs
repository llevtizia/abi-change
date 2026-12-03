using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "Fireball Ability", menuName = "Hero Blocks/Abilities/Fireball Ability")]
public class FireballAbility : ActivableItemData
{
    [SerializeField] Fireball objectPrefab;
    [SerializeField] float force;
    [SerializeField] float lifeTime;
    [SerializeField] float timeBetween;

    public override bool Equippable => true;
    public override ItemType Type => ItemType.Ability;

    PlayerController _player;

    Coroutine _coroutine;
    float _timer;

    protected override void OnEquip()
    {
        base.OnEquip();

        _player = PlayerController.Instance;
        _coroutine = _player.StartCoroutine(UpdateCo());
        _timer = 0;
    }

    protected override void OnUnequip()
    {
        base.OnUnequip();

        if (_player != null) _player.StopCoroutine(_coroutine);
    }

    IEnumerator UpdateCo()
    {
        while (true)
        {
            yield return new WaitForFixedUpdate();
            _timer = Mathf.Max(_timer -= Time.fixedDeltaTime, 0);
        }
    }

    protected override void Activate()
    {
        Debug.Log("Spawning");

        if (_timer > 0) return;

        _timer = timeBetween;

        var pTransform = _player.transform;
        var collider = _player.GetComponent<Collider>();
        var forwardDistance = collider.bounds.size.z * pTransform.forward;

        var instance = Instantiate(objectPrefab, pTransform.position + forwardDistance + Vector3.up, pTransform.rotation);
        instance.Fire(force, true, lifeTime);
    }
}
