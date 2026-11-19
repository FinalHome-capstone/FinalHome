using System;
using UnityEngine;
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public PlayerMovemenStats MoveStats;
    [SerializeField] private Collider2D _feetColl;
    [SerializeField] private Collider2D _bodyColl;

    [Header("Damage Knockback")]
    [SerializeField] private float knockbackForceX = 6f;
    [SerializeField] private float knockbackForceY = 8f;
    [SerializeField] private float knockbackDuration = 0.35f;

    private bool _isKnockedBack;
    private float _knockbackTimer;
    private float _knockbackXVelocity;

    private Rigidbody2D _rb;
    private PlayerAnimationHandler _animation;

    //movement vars
    private Vector2 _moveVelocity;
    private bool _isFacingRight;

    //collision check vars
    private RaycastHit2D _groundHit;
    private RaycastHit2D _headHit;
    private bool _isGrounded;
    private bool _bumpedHead;
    private bool _hasCheckedGround;
    private float _airTime;

    private const float LandSoundMinAirTime = 0.12f;
    private const float GroundSnapProbe = 0.05f;
    private const float GroundSnapThickness = 0.01f;

    //jump vars
    public float VerticalVelocity { get; private set; }
    private bool _isJumping;
    private bool _isFalling;
    private bool _isFastFalling;

    private float _fastFallTime;
    private float _fastFallReleaseSpeed;

    private int _numberOfJumpsUsed;

    //apex vars
    private float _apexPoint;
    private float _timePastApexThreshold;
    private bool _isPastApexThreshold;

    //coyote time vars
    private float _coyoteTimer;

    private void Awake()
    {
        _isFacingRight = true;

        _rb = GetComponent<Rigidbody2D>();
        _animation = GetComponentInChildren<PlayerAnimationHandler>();
    }

    private void FixedUpdate()
    {
        //1. First check if you are touching ground or ceiling.
        CollissionChecks();

        // If player is knocked back, do not allow normal movement to cancel it
        if (_isKnockedBack)
        {
            HandleDamageKnockback();
            UpdateAnimations();
            return;
        }

        //2. Update timers like coyote time.
        CountTimers();

        //3. Read stored jump input and decide if we should jump.
        HandleJumpInput();

        //4. Apply vertical movement: gravity, apex hang, fast fall, etc.
        ApplyJumpPhysics();

        //5. Apply horizontal movement.
        if (_isGrounded)
        {
            Move(MoveStats.GroundAcceleration, MoveStats.GroundDecelertion, InputManager.Movement);
        }
        else
        {
            Move(MoveStats.AirAceleration, MoveStats.AirDeceleration, InputManager.Movement);
        }

        //6. Update animator.
        UpdateAnimations();
    }

    #region Movement
    private void Move(float acceleration, float deceleration, Vector2 moveInput)
    {
        if (moveInput != Vector2.zero)
        {   
            //Mouse facing handles turning for now
            //TurnCheck(moveInput);
            Vector2 targetVelcotiy = Vector2.zero;

            if (InputManager.RunIsHeld)
            {
                targetVelcotiy = new Vector2(moveInput.x, 0f) * MoveStats.MaxRunSpeed;
            }
            else
            {
                targetVelcotiy = new Vector2(moveInput.x, 0f) * MoveStats.MaxWalkSpeed;
            }

            _moveVelocity = Vector2.Lerp(_moveVelocity, targetVelcotiy, acceleration * Time.fixedDeltaTime);
            _rb.linearVelocity = new Vector2(_moveVelocity.x, _rb.linearVelocity.y);

        }
        else
        {
            _moveVelocity = Vector2.Lerp(
                _moveVelocity,
                Vector2.zero,
                deceleration * Time.fixedDeltaTime
            );

            _rb.linearVelocity = new Vector2(_moveVelocity.x, _rb.linearVelocity.y);
        }
    }

    private void TurnCheck(Vector2 movepInput)
    {
        if (_isFacingRight && movepInput.x < 0)
        {
            Turn(false);
        }

        else if (!_isFacingRight && movepInput.x > 0)
        {
            Turn(true);
        }
    }

    private void Turn(bool turnRight)
    {
        if (turnRight)
        {
            _isFacingRight = true;
            transform.Rotate(0f, 180f, 0f);
        }
        else
        {
            _isFacingRight = false;
            transform.Rotate(0f, -180f, 0f);
        }

    }

    #endregion

    #region Collision Checks
    private void IsGrounded()
    {
        //RESEARCH
        Vector2 boxCastOrigin = new Vector2(_feetColl.bounds.center.x, _feetColl.bounds.min.y);
        Vector2 boxCastSize = new Vector2(_feetColl.bounds.size.x, MoveStats.GroundDetectionRayLength);

        _groundHit = Physics2D.BoxCast(boxCastOrigin, boxCastSize, 0f, Vector2.down, MoveStats.GroundDetectionRayLength, MoveStats.GroundLayer);

        _isGrounded = _groundHit.collider != null;


        #region Debug Visualization

        if (MoveStats.DebugShowIsGroundedBox)
        {
            Color rayColor = _isGrounded ? Color.green : Color.red;

            Debug.DrawRay(new Vector2(boxCastOrigin.x - boxCastSize.x / 2, boxCastOrigin.y), Vector2.down * MoveStats.GroundDetectionRayLength, rayColor);
            Debug.DrawRay(new Vector2(boxCastOrigin.x + boxCastSize.x / 2, boxCastOrigin.y), Vector2.down * MoveStats.GroundDetectionRayLength, rayColor);
            Debug.DrawRay(new Vector2(boxCastOrigin.x - boxCastSize.x / 2, boxCastOrigin.y - MoveStats.GroundDetectionRayLength), Vector2.right * boxCastSize.x, rayColor);

        }
        #endregion
    }

    private void SnapToGround()
    {
        Bounds feet = _feetColl.bounds;
        Vector2 origin = new Vector2(feet.center.x, feet.min.y + GroundSnapProbe);
        Vector2 size = new Vector2(feet.size.x, GroundSnapThickness);
        float maxDistance = GroundSnapProbe + MoveStats.GroundDetectionRayLength * 2f;

        RaycastHit2D hit = Physics2D.BoxCast(origin, size, 0f, Vector2.down, maxDistance, MoveStats.GroundLayer);

        if (hit.collider == null)
            return;

        float gap = hit.distance + GroundSnapThickness * 0.5f - GroundSnapProbe;
        float skin = Physics2D.defaultContactOffset;

        if (gap > skin)
        {
            _rb.position += Vector2.down * (gap - skin);
        }
    }

    private void BumpedHead()
    {
        Vector2 boxCastOrigin = new Vector2(_feetColl.bounds.center.x, _bodyColl.bounds.max.y);
        Vector2 boxCastSize = new Vector2(_feetColl.bounds.size.x * MoveStats.HeadWidth, MoveStats.HeadDetectionRayLength);

        _headHit = Physics2D.BoxCast(boxCastOrigin, boxCastSize, 0f, Vector2.up, MoveStats.HeadDetectionRayLength, MoveStats.GroundLayer);

        _bumpedHead = _headHit.collider != null;

        #region Debug Visualization

        if (MoveStats.DebugShowHeadBumpBox)
        {
            float headWidth = MoveStats.HeadWidth;
            Color rayColor = _bumpedHead ? Color.green : Color.red;

            Debug.DrawRay(new Vector2(boxCastOrigin.x - boxCastSize.x / 2 * headWidth, boxCastOrigin.y), Vector2.up * MoveStats.HeadDetectionRayLength, rayColor);
            Debug.DrawRay(new Vector2(boxCastOrigin.x + (boxCastSize.x / 2) * headWidth, boxCastOrigin.y), Vector2.up * MoveStats.HeadDetectionRayLength, rayColor);
            Debug.DrawRay(new Vector2(boxCastOrigin.x - boxCastSize.x / 2 * headWidth, boxCastOrigin.y + MoveStats.HeadDetectionRayLength), Vector2.right * boxCastSize.x * headWidth, rayColor);
        }
        #endregion
    }

    private void CollissionChecks()
    {
        bool wasGrounded = _isGrounded;

        IsGrounded();
        BumpedHead();

        if (_isGrounded)
        {
            if (!wasGrounded && _airTime >= LandSoundMinAirTime)
                AudioManager.Play(Sound.Land);

            _airTime = 0f;
        }
        else
        {
            _airTime += Time.fixedDeltaTime;
        }

        _hasCheckedGround = true;
    }

    #endregion

    #region Jump

    private void HandleJumpInput()
    {
        //if we are standing on the ground refresh the jump state
        if (_isGrounded && VerticalVelocity <= 0f)
        {
            ResetJumpState();
        }

        //Jump release = short hop/jump cut
        if (InputManager.ConsumeJumpRelease())
        {
            TryJumpCut();
        }

        //Jump press is buffered in InputManager
        //Input remebered for a small time window
        if (InputManager.HasBufferedJump(MoveStats.JumpBufferTime))
        {
            if (CanJump())
            {
                InputManager.ConsumeJumpPress();
                InitiateJump();

                //if the player pressed and released jump before it happened
                //make it a short jump.
                if (!InputManager.JumpIsHeld)
                {
                    TryJumpCut();
                }
            }
        }
    }

    public bool CanJump()
    {
        //Normal ground jump
        if (_isGrounded)
        {
            return true;
        }

        //Coyote jump
        if (_coyoteTimer > 0f && _numberOfJumpsUsed == 0)
        {
            return true;
        }

        //Air jump/double jump
        if (_numberOfJumpsUsed < MoveStats.NumberOfJumpsAllowed)
        {
            return true;
        }
        return false;

    }

    private void InitiateJump()
    {
        _isJumping = true;
        _isFalling = false;
        _isFastFalling = false;

        _fastFallTime = 0f;
        _fastFallReleaseSpeed = 0f;

        _isPastApexThreshold = false;
        _timePastApexThreshold = 0f;

        //Stop coyote time after we've used it
        _coyoteTimer = 0f;

        //Every jump only uses one jump'
        //Ground jump = 1
        //Double jump = 2
        _numberOfJumpsUsed++;

        VerticalVelocity = MoveStats.InitialJumpVelocity;

        AudioManager.Play(Sound.Jump);
    }

    private void TryJumpCut()
    {
        //Only cut if the player is still moving upward.
        if (!_isGrounded && VerticalVelocity > 0f)
        {
            _isFastFalling = true;
            _fastFallTime = 0f;
            _fastFallReleaseSpeed = VerticalVelocity;
        }
    }

    private void ResetJumpState()
    {
        _isJumping = false;
        _isFalling = false;
        _isFastFalling = false;

        _fastFallTime = 0f;
        _fastFallReleaseSpeed = 0f;

        _isPastApexThreshold = false;
        _timePastApexThreshold = 0f;

        _numberOfJumpsUsed = 0;
        VerticalVelocity = 0f;
    }

    private void ApplyJumpPhysics()
    {
        //If standing on ground and not jumping, stay stable.
        if (_isGrounded && !_isJumping && VerticalVelocity <= 0f)
        {
            VerticalVelocity = 0f;
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, VerticalVelocity);
            SnapToGround();
            return;
        }

        //if head hits ceiling while going up, stop upward movement.
        if (_bumpedHead && VerticalVelocity > 0f)
        {
            VerticalVelocity = 0f;
            _isFastFalling = true;
            _fastFallTime = MoveStats.TimeForUpwardsCancel;
        }

        if (_isFastFalling)
        {
            ApplyFastFallGravity();
        }
        else if (_isJumping && VerticalVelocity >= 0f)
        {
            ApplyUpwardJumpGravity();
        }
        else
        {
            ApplyNormalFallingGravity();
        }

        //once velocity becomes zero, we are falling.
        if (!_isGrounded && VerticalVelocity < 0)
        {
            _isJumping = false;
            _isFalling = true;
            _isPastApexThreshold = false;
        }

        //Clamp fall speed so the player doesn't fall infinitely faster and faster.
        VerticalVelocity = Mathf.Clamp(VerticalVelocity, -MoveStats.MaxFallSpeed, 50f);

        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, VerticalVelocity);
    }

    private void ApplyUpwardJumpGravity()
    {
        _apexPoint = Mathf.InverseLerp(MoveStats.InitialJumpVelocity, 0f, VerticalVelocity);


        //Apex hang: when close to the top of the jump,
        //pause the vertical velocity briefly
        if (_apexPoint > MoveStats.ApexThreshold)
        {
            if (!_isPastApexThreshold)
            {
                _isPastApexThreshold = true;
                _timePastApexThreshold = 0f;
            }

            _timePastApexThreshold += Time.fixedDeltaTime;

            if (_timePastApexThreshold < MoveStats.ApexHangTime)
            {
                VerticalVelocity = 0f;
            }
            else
            {
                VerticalVelocity = -0.1f;
            }
        }
        else
        {
            VerticalVelocity += MoveStats.Gravity * Time.fixedDeltaTime;
        }
    }

    private void ApplyFastFallGravity()
    {
        //This is jump cut
        //It smoothly reduces upward seped to 0 after releasing jump
        if (_fastFallTime < MoveStats.TimeForUpwardsCancel && _fastFallReleaseSpeed > 0f)
        {
            float lerpAmount = _fastFallTime / MoveStats.TimeForUpwardsCancel;

            VerticalVelocity = Mathf.Lerp(_fastFallReleaseSpeed, 0f, lerpAmount);

            _fastFallTime += Time.fixedDeltaTime;
        }
        else
        {
            VerticalVelocity += MoveStats.Gravity * MoveStats.GravityOnReleaseMultiplier * Time.fixedDeltaTime;
        }
    }

    private void ApplyNormalFallingGravity()
    {
        VerticalVelocity += MoveStats.Gravity * MoveStats.FallGravityMultiplier *  Time.fixedDeltaTime;
    }


    #endregion

    #region Timers

    private void CountTimers()
    {
        if (_isGrounded)
        {
            _coyoteTimer = MoveStats.JumpCoyoteTime;
        }
        else
        {
            _coyoteTimer -= Time.fixedDeltaTime;

            //If the player walks of the a ledge and coyote time expires,
            //count the ground jump as used.
            //This prevents waling of a ledge and still getting 2 air jumps.
            if (_coyoteTimer < 0f && _numberOfJumpsUsed == 0)
            {
                _numberOfJumpsUsed = 1;
            }
        }
    }

    #endregion

    #region Animation

    private void UpdateAnimations()
    {
        if (_animation == null)
            return;

        bool isRunning = Mathf.Abs(_rb.linearVelocity.x) > 0.1f && _isGrounded;
        bool isJumping = !_isGrounded && _rb.linearVelocity.y > 0.1f;
        bool isFalling = !_isGrounded && _rb.linearVelocity.y < -0.1f;

        //_animator.SetBool("isRunning", isRunning);
        _animation.SetMoving(isRunning);
        //_animator.SetBool("isJumping", isJumping);
        _animation.SetJumping(isJumping);
        //_animator.SetBool("isFalling", isFalling);
        _animation.SetFalling(isFalling);
    }

    #endregion

    #region Enemy logic

    public void ApplyDamageKnockback(Vector2 attackerPosition)
    {
        float knockbackDirection = transform.position.x > attackerPosition.x ? 1f : -1f;

        _isKnockedBack = true;
        _knockbackTimer = knockbackDuration;

        _knockbackXVelocity = knockbackDirection * knockbackForceX;

        _moveVelocity = Vector2.zero;

        _isJumping = false;
        _isFalling = true;
        _isFastFalling = false;

        VerticalVelocity = knockbackForceY;

        _rb.linearVelocity = new Vector2(_knockbackXVelocity, VerticalVelocity);
    }

    private void HandleDamageKnockback()
    {
        _knockbackTimer -= Time.fixedDeltaTime;

        // Use custom gravity system so the player falls normally
        VerticalVelocity += MoveStats.Gravity * MoveStats.FallGravityMultiplier * Time.fixedDeltaTime;
        VerticalVelocity = Mathf.Clamp(VerticalVelocity, -MoveStats.MaxFallSpeed, knockbackForceY);

        _rb.linearVelocity = new Vector2(_knockbackXVelocity, VerticalVelocity);

        if (_knockbackTimer <= 0f)
        {
            _isKnockedBack = false;
            _moveVelocity = Vector2.zero;
        }
    }

    #endregion

}
