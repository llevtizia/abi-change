using System.Collections;
using System.Collections.Generic;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.Events;

public class InputManager : MMPersistentSingleton<InputManager>
{
    InputSystem_Actions inputActions;

    public static Vector2 Look = Vector2.zero;
    public static Vector2 Movement = Vector2.zero;
    public static UnityEvent OnPause = new UnityEvent();
    public static UnityEvent OnJump = new UnityEvent();
    public static UnityEvent OnInteraction = new UnityEvent();
    public static UnityEvent OnInventoryOpen = new UnityEvent();
    public static UnityEvent OnAction = new UnityEvent();
    public static UnityEvent OnShoot = new UnityEvent();
    public static UnityEvent<bool> OnSprint = new UnityEvent<bool>();


    Stack<InputState> _playerInputStack = new Stack<InputState>();

    public bool SprintPressed { get; protected set; }
    public bool IsInputEnabled => inputActions.Player.enabled;

    protected override void Awake()
    {
        base.Awake();
        if (_instance != this) return;

        inputActions = new InputSystem_Actions();
        inputActions.Enable();

        inputActions.Player.Pause.performed += HandlePause;
        inputActions.Player.Jump.performed += HandleJump;
        inputActions.Player.Interact.performed += HandleInteraction;
        inputActions.Player.Inventory.performed += HandleInventory;
        inputActions.Player.Action.performed += HandleAction;
        inputActions.Player.Shoot.performed += HandleShoot;

        inputActions.Player.Sprint.performed += HandleSprintStart;
    }

    void Start()
    {
        inputActions.Player.Enable();
        inputActions.UI.Enable();
    }

    void Update()
    {
        Look = inputActions.Player.Look.ReadValue<Vector2>();
        Movement = inputActions.Player.Move.ReadValue<Vector2>();
    }

    void HandlePause(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
    {
        // Debug.Log("Pause");
        OnPause.Invoke();
    }

    void HandleJump(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
    {
        // Debug.Log("Jump");
        OnJump.Invoke();
    }

    void HandleInteraction(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
    {
        // Debug.Log("Interact");
        OnInteraction.Invoke();
    }

    void HandleInventory(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
    {
        // Debug.Log("Inventory");
        OnInventoryOpen.Invoke();
    }

    void HandleAction(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
    {
        // Debug.Log("Action");
        OnAction.Invoke();
    }

    void HandleShoot(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
    {
        // Debug.Log("Shoot");
        OnShoot.Invoke();
    }

    void HandleSprintStart(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
    {
        // Debug.Log($"Sprint Value {ctx.ReadValueAsButton()}");
        SprintPressed = ctx.ReadValueAsButton();
        OnSprint.Invoke(SprintPressed);
    }

    void OnDestroy()
    {
        if (inputActions == null) return;

        inputActions.Player.Pause.performed -= HandlePause;
        inputActions.Player.Jump.performed -= HandleJump;
        inputActions.Player.Interact.performed -= HandleInteraction;
        inputActions.Player.Inventory.performed -= HandleInventory;
        inputActions.Player.Action.performed -= HandleAction;
        inputActions.Player.Shoot.performed -= HandleShoot;


        inputActions.Player.Sprint.performed -= HandleSprintStart;

        inputActions.Dispose();
    }


    public void ChangePlayerInput(InputState newState)
    {
        _playerInputStack.Push(new InputState() { enabled = inputActions.Player.enabled, cursorLockMode = Cursor.lockState });
        Cursor.lockState = newState.cursorLockMode;

        if (newState.enabled == inputActions.Player.enabled) return;

        if (newState.enabled)
            inputActions.Player.Enable();
        else
            inputActions.Player.Disable();
    }

    public void ChangePlayerInput(bool enabled)
    {
        var newState = new InputState() { enabled = enabled, cursorLockMode = CursorLockMode.None };
        ChangePlayerInput(newState);
    }

    public void SetPreviousPlayerInput()
    {
        if (_playerInputStack.Count == 0) return;

        var inputState = _playerInputStack.Pop();
        Cursor.lockState = inputState.cursorLockMode;

        if (inputState.enabled == inputActions.Player.enabled) return;

        if (inputState.enabled)
            inputActions.Player.Enable();
        else
            inputActions.Player.Disable();
    }

    public void ResetPlayerInput()
    {
        _playerInputStack.Clear();
        if (!inputActions.Player.enabled)
            inputActions.Player.Enable();
        Cursor.lockState = CursorLockMode.None;
    }
}

public struct InputState
{
    public bool enabled;
    public CursorLockMode cursorLockMode;
}