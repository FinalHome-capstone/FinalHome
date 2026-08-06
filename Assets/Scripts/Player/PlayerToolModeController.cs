using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum PlayerToolMode
{
    Mine = 1,
    Shoot = 2,
    Empty = 3
}

public class PlayerToolModeController : MonoBehaviour
{
    public static PlayerToolMode CurrentMode { get; private set; } = PlayerToolMode.Empty;

    public event Action<PlayerToolMode> OnModeChanged;

    [Header("References")]
    [SerializeField] private GameObject pickaxeObject;
    [SerializeField] private Animator playerAnimator;

    [Header("Starting Mode")]
    [SerializeField] private PlayerToolMode startingMode = PlayerToolMode.Mine;

    private void Awake()
    {
        if (playerAnimator == null)
        {
            playerAnimator = GetComponent<Animator>();
        }

        SetMode(startingMode);
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            SetMode(PlayerToolMode.Mine);
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            SetMode(PlayerToolMode.Shoot);
        }

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            SetMode(PlayerToolMode.Empty);
        }
    }

    public void SetMode(PlayerToolMode newMode)
    {
        CurrentMode = newMode;

        if (pickaxeObject != null)
        {
            pickaxeObject.SetActive(CurrentMode == PlayerToolMode.Mine);
        }

        if (playerAnimator != null)
        {
            playerAnimator.ResetTrigger("Shoot");
            playerAnimator.ResetTrigger("Mine");

            playerAnimator.SetInteger("ToolMode", (int)CurrentMode);

            if (CurrentMode == PlayerToolMode.Shoot)
            {
                playerAnimator.CrossFade("GunIdle", 0.05f);
            }
            else
            {
                playerAnimator.CrossFade("Idle", 0.05f);
            }
        }

        Debug.Log("Tool mode: " + CurrentMode);

        OnModeChanged?.Invoke(CurrentMode);
    }
}
