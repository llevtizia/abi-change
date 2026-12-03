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
        character.Movement = InputManager.Movement;
    }

    public override void Jump()
    {
        character.Jump();
    }

    public override void SetPosition(Vector3 position)
    {
        character.SetPosition(position);
    }
}
