using UnityEngine;

public enum CollisionBehaviour
{
    All,
    PlayerOnly,
    EnemyOnly
}

[AddComponentMenu("Hero Blocks/Action/Collider Trigger")]
[RequireComponent(typeof(Collider), typeof(ITrigger))]
public class ColliderTrigger : MonoBehaviour
{
    [SerializeField] CollisionBehaviour _collisionBehaviour;
    [SerializeField] bool _disableOnTrigger = false;

    ITrigger _actionTrigger;

    void Awake()
    {
        _actionTrigger = GetComponent<ITrigger>();
    }

    void OnTriggerEnter(Collider other)
    {
        bool otherIsPlayer = other.CompareTag("Player");

        if (_collisionBehaviour == CollisionBehaviour.PlayerOnly && !otherIsPlayer) return;
        if (_collisionBehaviour == CollisionBehaviour.EnemyOnly && otherIsPlayer) return;

        if (_actionTrigger != null)
            _actionTrigger.Execute();

        if (_disableOnTrigger)
        {
            gameObject.SetActive(false);
        }
    }

    // void OnTriggerExit(Collider other)
    // {

    // }
}
