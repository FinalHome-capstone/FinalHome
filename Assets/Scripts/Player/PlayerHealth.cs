using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 5;

    [Header("Damage Cooldown")]
    [SerializeField] private float damageInvincibilityTime = 0.7f;

    [Header("UI")]
    [SerializeField] private HealthBarDisplay healthBarDisplay;

    private static readonly string[] damageSounds =
    {
        "PlayerDamage1", "PlayerDamage2", "PlayerDamage3", "PlayerDamage4"
    };

    private int currentHealth;
    private PlayerMovement playerMovement;
    private float nextTimeCanTakeDamage;
    private bool isDead;

    private void Awake()
    {
        currentHealth = maxHealth;
        playerMovement = GetComponent<PlayerMovement>();

    }

    private void Start()
    {
        UpdateHealthUI();
    }

    // fixing player endless fall issue
    [SerializeField] private float fallLimitY = -20f;

    private void Update()
    {
        if (isDead || transform.position.y >= fallLimitY) return;

        Die();
    }

    public void TakeDamage(int damange, Vector2 attackerPosition)
    {
        if (isDead) return;

        //prevents taking damage too quickly
        if (Time.time < nextTimeCanTakeDamage)
        {
            return;
        }

        nextTimeCanTakeDamage = Time.time + damageInvincibilityTime;

        AudioManager.Instance.PlayRandomSfx(damageSounds);

        currentHealth -= damange;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log("Player took damage. Health : " + currentHealth);

        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (playerMovement != null)
        {
            playerMovement.ApplyDamageKnockback(attackerPosition);
        }
    }

    private void UpdateHealthUI()
    {
        if (healthBarDisplay == null)
        {
            healthBarDisplay = FindAnyObjectByType<HealthBarDisplay>();
        }

        if (healthBarDisplay != null)
        {
            healthBarDisplay.SetHealth(currentHealth, maxHealth);
        }
        else
        {
            Debug.LogWarning("HealthBarDisplay was not found.");
        }
    }

    private void Die()
    {
        isDead = true;
        Debug.Log("Player Died");
        GameManager.Instance.SetState(GameState.Death);
        Destroy(gameObject);
    }
}
