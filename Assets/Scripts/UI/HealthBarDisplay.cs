using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// A plain health bar with a "Life: current/max" readout above it.
/// </summary>
[RequireComponent(typeof(UIDocument))]
public class HealthBarDisplay : MonoBehaviour
{
    [SerializeField] float maxHealth = 100f;

    [Tooltip("How much health the O / P test keys add or remove.")]
    [SerializeField] float testStepAmount = 20f;

    VisualElement fill;
    Label healthText;
    float currentHealth;

    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        fill = root.Q("health-fill");
        healthText = root.Q<Label>("health-text");

        SetHealth(maxHealth);
    }

    // PLACEHOLDER: test keys until the player's real combat code drives this.
    // Delete this method and call TakeDamage()/Heal() from there instead.
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.O)) TakeDamage(testStepAmount);
        if (Input.GetKeyDown(KeyCode.P)) Heal(testStepAmount);
    }

    /// <summary>Removes health. Stops at 0.</summary>
    public void TakeDamage(float amount) => SetHealth(currentHealth - amount);

    /// <summary>Restores health. Stops at maxHealth.</summary>
    public void Heal(float amount) => SetHealth(currentHealth + amount);

    /// <summary>Sets current health. Values outside 0..maxHealth are clamped.</summary>
    public void SetHealth(float health)
    {
        currentHealth = Mathf.Clamp(health, 0f, maxHealth);

        fill.style.width = Length.Percent(currentHealth / maxHealth * 100f);
        healthText.text = $"Life: {Mathf.CeilToInt(currentHealth)}/{Mathf.CeilToInt(maxHealth)}";
    }
}
