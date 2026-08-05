using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 5;

    [Header("Damage Cooldown")]
    [SerializeField] private float damageInvincibilityTime = 0.7f;

    private int currentHealth;
    private PlayerMovement playerMovement;
    private float nextTimeCanTakeDamage;
    private bool isDead;

    private void Awake()
    {
        currentHealth = maxHealth;
        playerMovement = GetComponent<PlayerMovement>();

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

        currentHealth -= damange;

        Debug.Log("Player took damage. Health : " + currentHealth);

        if (playerMovement != null)
        {
            playerMovement.ApplyDamageKnockback(attackerPosition);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    private void Die()
    {
        isDead = true;
        Debug.Log("Player Died");
        Destroy(gameObject);
    }
}
