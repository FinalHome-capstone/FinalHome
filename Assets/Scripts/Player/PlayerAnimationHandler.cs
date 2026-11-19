using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D.Animation;

public class PlayerAnimationHandler : MonoBehaviour
{
    private SpriteLibrary spriteLibrary;
    private SpriteResolver spriteResolver;
    private SpriteRenderer spriteRenderer;
    [SerializeField] SpriteLibraryAsset defaultLibrary;
    [SerializeField] SpriteLibraryAsset gunLibrary;
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (spriteLibrary == null)
            spriteLibrary = GetComponent<SpriteLibrary>();

        if (spriteResolver == null)
            spriteResolver = GetComponent<SpriteResolver>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (animator == null)
        {
            animator = GetComponent<Animator>();//wRONG
        }
    }

    // void set library using "Gun", "Empty"
    public void ChangeLibrary(string mode)
    {
        if(mode == "Gun"){
            spriteLibrary.spriteLibraryAsset = gunLibrary;
        }
        else
        {
            spriteLibrary.spriteLibraryAsset = defaultLibrary;
        }
    }

    public void SetMoving(bool moving)
    {
        animator.SetBool("isRunning", moving);
    }

    public void TurnLeft(bool left)
    {
        spriteRenderer.flipX = left;
    }

    public void PlayMine()
    {
        animator.SetTrigger("Mine");
        //animator.ResetTrigger("Mine");
    }

    public void SetJumping(bool jump)
    {
        animator.SetBool("isJumping", jump);
    }

    public void SetFalling(bool fall)
    {
        animator.SetBool("isFalling", fall);
    }

    public void SetToolMode(int mode)
    {
        animator.SetInteger("ToolMode", mode);
    }

    public void Footstep()
    {
        if (InputManager.Movement.x == 0f || GameMenus.BlocksGameplay) return;

        AudioManager.Play(Sound.Footstep);
    }

    public void ResetAllTriggers()
    {
        animator.ResetTrigger("Shoot");
        animator.ResetTrigger("Mine");
    }
}
