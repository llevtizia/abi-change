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
        character.Movement = HasSteps ? RelativeToCamera(InputManager.Movement) : Vector2.zero;
    }

    // "avanti" (W / levetta su) va verso l'alto dello schermo anche quando la camera e' girata (Q / E)
    static Vector2 RelativeToCamera(Vector2 input)
    {
        var cam = Camera.main;
        if (cam == null || input.sqrMagnitude < 1e-6f) return input;
        var dir = Quaternion.Euler(0f, cam.transform.eulerAngles.y, 0f) * new Vector3(input.x, 0f, input.y);
        return new Vector2(dir.x, dir.z);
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
