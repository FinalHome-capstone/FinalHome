using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static Vector2 Movement { get; private set; }
    public static bool RunIsHeld { get; private set; }
    public static bool JumpIsHeld { get; private set; }

    private PlayerInput _playerInput;

    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _runAction;

    private static bool _jumpPressQueued;
    private static bool _jumpReleaseQueued;
    private static float _lastJumpPressedTime = -999f;

    private bool _blockedByMenu;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();

        _moveAction = _playerInput.actions["Move"];
        _jumpAction = _playerInput.actions["Jump"];
        _runAction = _playerInput.actions["Run"];

    }

    private void OnEnable()
    {
        _blockedByMenu = false;
        _jumpAction.started += OnJumpPressed;
        _jumpAction.canceled += OnJumpReleased;

        _moveAction.Enable();
        _jumpAction.Enable();
        _runAction.Enable();
    }

    private void OnDisable()
    {
        _jumpAction.started -= OnJumpPressed;
        _jumpAction.canceled -= OnJumpReleased;

        _moveAction.Disable();
        _jumpAction.Disable();
        _runAction.Disable();
    }

    private void Update()
    {
        bool blocked = GameMenus.BlocksGameplay;
        if (blocked != _blockedByMenu)
        {
            _blockedByMenu = blocked;
            SetGameplayActionsEnabled(!blocked);
        }

        Movement = _moveAction.ReadValue<Vector2>();
        RunIsHeld = _runAction.IsPressed();
    }

    private void SetGameplayActionsEnabled(bool enabled)
    {
        if (enabled)
        {
            _moveAction.Enable();
            _jumpAction.Enable();
            _runAction.Enable();
            return;
        }

        _moveAction.Disable();
        _jumpAction.Disable();
        _runAction.Disable();

        JumpIsHeld = false;
        _jumpPressQueued = false;
    }

    private void OnJumpPressed(InputAction.CallbackContext context)
    {
        _jumpPressQueued = true;
        _lastJumpPressedTime = Time.time;

        JumpIsHeld = true;
        _jumpReleaseQueued = false;
    }

    private void OnJumpReleased(InputAction.CallbackContext context)
    {
        JumpIsHeld = false;
        _jumpReleaseQueued = true;
    }

    public static bool HasBufferedJump(float bufferTime)
    {
        if (!_jumpPressQueued)
            return false;

        if (Time.time - _lastJumpPressedTime <= bufferTime)
            return true;

        // If the input is too old, throw it away.
        _jumpPressQueued = false;
        return false;
    }

    public static void ConsumeJumpPress()
    {
        _jumpPressQueued = false;
    }

    public static bool ConsumeJumpRelease()
    {
        if (!_jumpReleaseQueued)
            return false;

        _jumpReleaseQueued = false;
        return true;
    }

}
