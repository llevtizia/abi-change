using MoreMountains.Tools;
using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(CarController))]
public class PlayerCar : PlayerController
{
    [SerializeField] CinemachineCamera cameraPrefab;
    [SerializeField] AudioClip jumpSound;

    CarController controller;

    protected override void Awake()
    {
        base.Awake();
        controller = GetComponent<CarController>();
        var camera = Instantiate(cameraPrefab);
        camera.Target.TrackingTarget = transform;
    }

    void Update()
    {
        controller.Movement = InputManager.Movement;
    }

    public override void Jump()
    {
        if (!controller.IsGrounded) return;
        controller.Rigidbody.AddForce(Vector3.up * 10f, ForceMode.Impulse);

        if (jumpSound != null)
        {
            MMSoundManagerSoundPlayEvent.Trigger(jumpSound, MMSoundManagerPlayOptions.Default);
        }
    }

    public override void SetPosition(Vector3 position)
    {
        controller.SetPosition(position);
    }
}
