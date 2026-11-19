using UnityEngine;

public enum PlayerToolMode
{
    Mine = 1,
    Shoot = 2,
    Empty = 3
}

public class PlayerToolModeController : MonoBehaviour
{
    public static PlayerToolMode CurrentMode { get; private set; }

    // Lets the hotbar know when the tool changes
    public static event System.Action<PlayerToolMode> OnModeChanged;

    [Header("References")]
    [SerializeField] private GameObject pickaxeObject;
    //[SerializeField] private Animator playerAnimator;
    [SerializeField] private PlayerAnimationHandler animator;

    [Header("Starting Mode")]
    [SerializeField] private PlayerToolMode startingMode = PlayerToolMode.Shoot;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<PlayerAnimationHandler>();
        }
    }

    private void Start()
    {
        SetMode(startingMode);
    }

    // Changed from private to public so the hotbar can call it
    public void SetMode(PlayerToolMode newMode)
    {
        CurrentMode = newMode;

        if (pickaxeObject != null)
        {
            pickaxeObject.SetActive(CurrentMode == PlayerToolMode.Mine);
        }

        if (animator != null)
        {
            animator.ResetAllTriggers();

            animator.SetToolMode((int)CurrentMode);

            if (CurrentMode == PlayerToolMode.Mine)
            {
                animator.ChangeLibrary("Empty");
            }
            else if (CurrentMode == PlayerToolMode.Empty)
            {
                animator.ChangeLibrary("Empty");
            }
            else if (CurrentMode == PlayerToolMode.Shoot)
            {
                animator.ChangeLibrary("Gun");
            }
        }

        // Tell the UI that the tool changed
        OnModeChanged?.Invoke(CurrentMode);

        Debug.Log("Tool mode: " + CurrentMode);
    }
}