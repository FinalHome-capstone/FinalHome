using UnityEngine;
using System.Collections;

public class EnemyGolemLogic : MonoBehaviour
{

    [SerializeField] public EnemySpawner enemySpawner;

    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Rigidbody2D rb;
    private Collider2D golemCollider;
    

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float detectionRange = 6f;
    [SerializeField] private float stopDistance = 0.8f;

    [Header("Attack")]
    [SerializeField] private int damage = 2;
    [SerializeField] private float attackRange = 1f;
    [SerializeField] private float attackCooldown = 1.2f;

    [Header("Health")]
    [SerializeField] private int maxHealth = 5;

    [Header("Knockback")]
    [SerializeField] private float knockbackForceX = 4f;
    [SerializeField] private float knockbackForceY = 5f;
    [SerializeField] private float knockbackControlLockTime = 0.5f;

    [Header("Death")]
    [SerializeField] private float deathDestroyDelay = 0.6f;


    private const float StepInterval = 0.45f;

    private float nextStepTime;
    private int currentHealth;
    private float nextAttackTime;
    private bool isHitStunned;
    private bool isDead;

    private Coroutine knockbackCoroutine;
    private Collider2D[] playerColliders;

    private void Awake()
    {
        currentHealth = maxHealth;

        if (animator == null) animator = GetComponent<Animator>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (golemCollider == null) golemCollider = GetComponent<Collider2D>();

    }

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }
    }

    private void FixedUpdate()
    {
        if (isDead || isHitStunned || player == null)
        {
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        float edgeDistance = EdgeDistanceToPlayer(distanceToPlayer);

        if (distanceToPlayer <= detectionRange && edgeDistance > stopDistance)
        {
            MoveTowardPlayer();
        }
        else
        {
            StopMoving();
        }

        if (edgeDistance <= attackRange && Time.time >= nextAttackTime)
        {
            AttackPlayer();
        }
    }

    private float EdgeDistanceToPlayer(float centerDistance)
    {
        if (golemCollider == null)
        {
            return centerDistance;
        }

        if (playerColliders == null)
        {
            playerColliders = player.GetComponentsInChildren<Collider2D>();
        }

        float closest = float.MaxValue;

        foreach (Collider2D playerCollider in playerColliders)
        {
            if (playerCollider == null || !playerCollider.enabled || playerCollider.isTrigger)
            {
                continue;
            }

            closest = Mathf.Min(closest, golemCollider.Distance(playerCollider).distance);
        }

        return closest == float.MaxValue ? centerDistance : closest;
    }

    private void MoveTowardPlayer()
    {
        float directionX = Mathf.Sign(player.position.x - transform.position.x);

        rb.linearVelocity = new Vector2(directionX * moveSpeed, rb.linearVelocity.y);

        if (Mathf.Abs(rb.linearVelocity.y) < 0.1f && Time.time >= nextStepTime)
        {
            nextStepTime = Time.time + StepInterval;
            //AudioManager.Play(Sound.SlimeStep);
        }

        animator.SetBool("isMoving", true);

        if (directionX < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (directionX > 0)
        {
            spriteRenderer.flipX = false;
        }

    }

    private void StopMoving()
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        animator.SetBool("isMoving", false);
    }

    private void AttackPlayer()
    {
        nextAttackTime = Time.time + attackCooldown;

        Debug.Log("Enemy attacked player");

        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();

        if (playerHealth == null)
        {
            playerHealth = player.GetComponentInChildren<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            playerHealth = player.GetComponentInParent<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            Debug.LogWarning("PlayerHealth not found on player object");
            return;
        }

        playerHealth.TakeDamage(damage, transform.position);

    }
    public void TakeDamage(int damageAmount, Vector2 attackerPosition)
    {
        if (isDead) return;

        currentHealth -= damageAmount;

        AudioManager.Play(Sound.EnemyHit);

        Debug.Log("Golem took damage. Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (animator != null)
        {
            animator.SetTrigger("Hit");
            animator.SetBool("isMoving", false);
        }

        if (knockbackCoroutine != null)
        {
            StopCoroutine(knockbackCoroutine);
        }

        knockbackCoroutine = StartCoroutine(ApplyKnockback(attackerPosition));

    }

    private IEnumerator ApplyKnockback(Vector2 attackerPosition)
    {
        isHitStunned = true;

        float knockbackDirection = transform.position.x > attackerPosition.x ? 1f : -1f;

        //Launch slime upward and backward
        rb.linearVelocity = new Vector2(knockbackDirection * knockbackForceX, knockbackForceY);

        //Eenemy movement is disabled during this so it does not cancel knockback
        yield return new WaitForSeconds(knockbackControlLockTime);

        isHitStunned = false;
    }

    private void Die()
    {
        isDead = true;

        if (knockbackCoroutine != null)
        {
            StopCoroutine(knockbackCoroutine);
        }

        rb.linearVelocity = Vector2.zero;

        if (golemCollider != null)
        {
            golemCollider.enabled = false;
        }

        if (animator != null)
        {
            animator.SetBool("isMoving", false);
            animator.SetTrigger("Death");
        }

        if (enemySpawner != null)
        {
            enemySpawner.ReportDeath(transform.position);
        }
        Destroy(gameObject, deathDestroyDelay);
    }
}
