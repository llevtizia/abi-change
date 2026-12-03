using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(PlatformCharacter))]
public class PlayerPlatform : PlayerController
{
    [SerializeField] CinemachineCamera cameraPrefab;

    PlatformCharacter character;

    protected override void Awake()
    {
        base.Awake();

        character = GetComponent<PlatformCharacter>();
        var camera = Instantiate(cameraPrefab);
        camera.Target.TrackingTarget = transform;
    }

    void Update()
    {
        character.Movement = HasSteps ? InputManager.Movement : Vector2.zero;
    }

    // finiti i passi il personaggio si ferma (non muore)
    static bool HasSteps => StepTracker.Instance == null || StepTracker.Instance.HasSteps;

    public override void Jump()
    {
        if (!HasSteps) return;
        character.Jump();
    }

    public override void SetPosition(Vector3 position)
    {
        character.SetPosition(position);
    }
}
