using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using UnityEngine;

public class FPSPlayer : PlayerController, IController
{
    [SerializeField] float cameraSensibility;
    [SerializeField] float speed = 5f;
    [SerializeField] Transform cam;
    [SerializeField] AudioClip jumpSound;

    [SerializeField] GameObject[] weaponObjects;
    [SerializeField] MMFeedbacks shootFeedbacks;

    public MMFeedbacks ShootFeedbacks => shootFeedbacks;

    public CharacterController CharacterController { get; private set; }

    public bool WorldSpace => false;

    public float SpeedMultiplier { get; set; } = 1;
    public Vector2 Movement { get; set; }

    float deltaY = 0f;

    MMStateMachine<CharacterStates> _characterStateMachine;

    bool canJump;

    public void SetMovement(Vector3 movement)
    {
        Movement = movement.normalized;
    }

    protected override void Awake()
    {
        base.Awake();
        CharacterController = GetComponent<CharacterController>();
        _characterStateMachine = new MMStateMachine<CharacterStates>(gameObject, true);
        _characterStateMachine.ChangeState(CharacterStates.Idle);
        _characterStateMachine.OnStateChange += StateChange;
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void OnDestroy()
    {
        _characterStateMachine.OnStateChange -= StateChange;
        Cursor.lockState = CursorLockMode.None;
    }

    void StateChange()
    {
        switch (_characterStateMachine.PreviousState)
        {
            case CharacterStates.Idle:
                ExitIdle();
                break;
            case CharacterStates.Running:
                ExitRunning();
                break;
            case CharacterStates.Jumping:
                ExitJumping();
                break;
            case CharacterStates.Falling:
                ExitFalling();
                break;
        }

        switch (_characterStateMachine.CurrentState)
        {
            case CharacterStates.Idle:
                EnterIdle();
                break;
            case CharacterStates.Running:
                EnterRunning();
                break;
            case CharacterStates.Jumping:
                EnterJumping();
                break;
            case CharacterStates.Falling:
                EnterFalling();
                break;
        }
    }

    void Update()
    {
        var look = InputManager.Look;
        cam.Rotate(Vector3.right, -look.y * cameraSensibility * Time.deltaTime, Space.Self);
        cam.localRotation = Quaternion.Euler(Mathf.Clamp(cam.localRotation.eulerAngles.x > 90f ? cam.localRotation.eulerAngles.x - 360f : cam.localRotation.eulerAngles.x, -90f, 90f), 0, 0);


        transform.Rotate(Vector3.up, look.x * cameraSensibility * Time.deltaTime);

        Movement = InputManager.Movement;
    }

    void FixedUpdate()
    {
        switch (_characterStateMachine.CurrentState)
        {
            case CharacterStates.Idle:
                IdleLogic();
                break;
            case CharacterStates.Running:
                RunningLogic();
                break;
            case CharacterStates.Jumping:
                JumpingLogic();
                break;
            case CharacterStates.Falling:
                FallingLogic();
                break;
        }
    }

    public override void Jump()
    {
        if (!canJump) { return; }
        _characterStateMachine.ChangeState(CharacterStates.Jumping);

        if (jumpSound != null)
        {
            MMSoundManagerSoundPlayEvent.Trigger(jumpSound, MMSoundManagerPlayOptions.Default);
        }
    }

    public void SetWeapon(bool active)
    {
        foreach (var weapon in weaponObjects)
        {
            if (weapon == null) continue;
            weapon.SetActive(active);
        }
    }

    void HandleMovement()
    {
        Vector3 direction = transform.right * Movement.x + transform.forward * Movement.y;

        CharacterController.Move(direction * speed * SpeedMultiplier * Time.fixedDeltaTime);
        CharacterController.Move(Vector3.up * (deltaY + Physics.gravity.y) * Time.fixedDeltaTime);

        if (direction.magnitude < Mathf.Epsilon) { return; }
    }

    #region Idle

    void EnterIdle()
    {
        canJump = true;
    }

    void ExitIdle()
    {
        canJump = false;
    }

    void IdleLogic()
    {
        if (Movement.magnitude > 0)
        {
            _characterStateMachine.ChangeState(CharacterStates.Running);
        }
    }

    #endregion

    #region Running

    void EnterRunning()
    {
        canJump = true;
    }

    void ExitRunning()
    {
        canJump = false;
    }

    void RunningLogic()
    {
        HandleMovement();

        if (!CharacterController.isGrounded)
        {
            _characterStateMachine.ChangeState(CharacterStates.Falling);
        }
        else if (Movement.magnitude == 0)
        {
            _characterStateMachine.ChangeState(CharacterStates.Idle);
        }
    }

    #endregion

    #region Jump

    void EnterJumping()
    {
        deltaY = 15;
        canJump = false;
    }

    void ExitJumping()
    {
        deltaY = 0f;
    }

    void JumpingLogic()
    {
        deltaY += Physics.gravity.y * Time.fixedDeltaTime;
        HandleMovement();

        if (CharacterController.isGrounded)
        {
            _characterStateMachine.ChangeState(Movement.magnitude > 0 ? CharacterStates.Running : CharacterStates.Idle);
        }
    }

    #endregion

    #region Falling

    void EnterFalling()
    {
        canJump = false;
    }

    void ExitFalling()
    {
    }

    void FallingLogic()
    {
        deltaY += Physics.gravity.y * Time.fixedDeltaTime;
        HandleMovement();
        if (CharacterController.isGrounded)
        {
            _characterStateMachine.ChangeState(Movement.magnitude > 0 ? CharacterStates.Running : CharacterStates.Idle);
        }
    }

    #endregion

    public override void SetPosition(Vector3 position)
    {
        CharacterController.enabled = false;
        transform.position = position;
        CharacterController.enabled = true;
    }
}
