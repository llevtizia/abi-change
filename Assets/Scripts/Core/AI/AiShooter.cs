using DG.Tweening;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using UnityEngine;

public enum ShooterTarget
{
    None,
    Transform,
    Player
}

[AddComponentMenu("Hero Blocks/AI/AI Shooter")]
public class AiShooter : MonoBehaviour
{
    [Header("Brain Settings")]
    [SerializeField]
    ShooterTarget targetType;
    [SerializeField, MMEnumCondition("targetType", (int)ShooterTarget.Transform)]
    Transform target;

    [Header("Shoot Settings")]
    [SerializeField] float shootingCountDown;
    [SerializeField] float shootingForce;
    [SerializeField] float fireballLifeTime;

    [Header("Default")]
    [SerializeField] Fireball fireballPrefab;
    [SerializeField] Transform spawnPoint;
    [SerializeField] AudioClip audioClip;


    float _timer;

    void Start()
    {
        _timer = shootingCountDown;
    }

    void Update()
    {
        if (targetType != ShooterTarget.None)
        {
            Transform targetTransform = targetType == ShooterTarget.Player ?
                PlayerController.Instance.transform : target;

            transform.LookAt(targetTransform, transform.up);
        }

        _timer -= Time.deltaTime;

        if (_timer < 0)
        {
            _timer = shootingCountDown;
            Shoot();
        }
    }

    void Shoot()
    {
        DOTween.Sequence(transform)
            .Append(transform.DOScaleZ(0.8f, .3f))
            .Append(transform.DOScaleZ(1.2f, .1f))
            .JoinCallback(() =>
            {
                Instantiate(fireballPrefab, spawnPoint.position, transform.rotation)
                    .Fire(shootingForce, false, fireballLifeTime);
                MMSoundManagerSoundPlayEvent.Trigger(audioClip, MMSoundManagerPlayOptions.Default);
            }
                )
            .Append(transform.DOScaleZ(1f, .1f));
    }

    void OnDestroy()
    {
        transform.DOKill();
    }
}
