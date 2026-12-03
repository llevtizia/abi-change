using MoreMountains.Tools;
using UnityEngine;

enum CharacterStates { Idle, Running, Jumping, Falling }

[RequireComponent(typeof(CharacterController))]
public class PlatformCharacter : MonoBehaviour, IController
{
    [SerializeField] Animator animator;
    [SerializeField] float speed = 5f;
    [SerializeField] float pushPower = 3f;

    [SerializeField] AudioClip jumpSound;

    public CharacterController CharacterController { get; private set; }

    readonly int ANIM_IDLE = Animator.StringToHash("Idle");
    readonly int ANIM_WALK = Animator.StringToHash("Walk");
    readonly int ANIM_JUMPING = Animator.StringToHash("Jump");

    float deltaY = 0f;

    MMStateMachine<CharacterStates> _characterStateMachine;

    public bool WorldSpace => true;
    public float SpeedMultiplier { get; set; } = 1f;

    Vector2 _movement;
    public Vector2 Movement
    {
        get => _movement;
        set => _movement = value.normalized;
    }

    Vector3 _impulse;

    bool canJump;

    protected void Awake()
    {
        CharacterController = GetComponent<CharacterController>();
        _characterStateMachine = new MMStateMachine<CharacterStates>(gameObject, true);
        _characterStateMachine.ChangeState(CharacterStates.Idle);
        _characterStateMachine.OnStateChange += StateChange;
    }

    void OnDestroy()
    {
        _characterStateMachine.OnStateChange -= StateChange;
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

    public void Jump()
    {
        if (!canJump) { return; }
        _characterStateMachine.ChangeState(CharacterStates.Jumping);

        if (jumpSound != null)
        {
            MMSoundManagerSoundPlayEvent.Trigger(jumpSound, MMSoundManagerPlayOptions.Default);
        }
    }

    void HandleMovement()
    {
        Vector3 direction = new Vector3(Movement.x, 0f, Movement.y);

        CharacterController.Move(direction * speed * SpeedMultiplier * Time.fixedDeltaTime);
        CharacterController.Move(Vector3.up * (deltaY + Physics.gravity.y) * Time.fixedDeltaTime);

        if (direction.magnitude < Mathf.Epsilon) { return; }

        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(direction, Vector3.up), 0.1f);
    }

    #region Idle

    void EnterIdle()
    {
        animator.CrossFade(ANIM_IDLE, 0.1f);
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
        CharacterController.Move(Vector3.up * (deltaY + Physics.gravity.y) * Time.fixedDeltaTime);
    }

    #endregion

    #region Running

    void EnterRunning()
    {
        if (animator != null)
            animator.CrossFade(ANIM_WALK, 0.1f);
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
        if (animator != null)
            animator.CrossFade(ANIM_JUMPING, 0.1f);
        deltaY = 15;

        canJump = false;
    }

    void ExitJumping()
    {
        deltaY = 0f;
    }

    void JumpingLogic()
    {
        deltaY += Physics.gravity.y * Time.deltaTime;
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

        if (animator != null)
            animator.CrossFade(ANIM_JUMPING, 0.1f);
    }

    void ExitFalling()
    {
    }

    void FallingLogic()
    {
        deltaY += Physics.gravity.y * Time.deltaTime;
        HandleMovement();
        if (CharacterController.isGrounded)
        {
            _characterStateMachine.ChangeState(Movement.magnitude > 0 ? CharacterStates.Running : CharacterStates.Idle);
        }
    }

    #endregion


    public void SetPosition(Vector3 position)
    {
        CharacterController.enabled = false;
        transform.position = position;
        deltaY = 0f;
        CharacterController.enabled = true;
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;

        if (body == null || body.isKinematic)
            return;

        // Don't push objects below the player
        if (hit.moveDirection.y < -0.3f)
            return;

        Vector3 pushDirection = new Vector3(
            hit.moveDirection.x,
            0,
            hit.moveDirection.z
        );

        body.AddForce(pushDirection * pushPower, ForceMode.Impulse);
    }

}
