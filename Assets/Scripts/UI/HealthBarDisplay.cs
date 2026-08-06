using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class HealthBarDisplay : MonoBehaviour
{
    private VisualElement fill;
    private Label healthText;

    private void OnEnable()
    {
        CacheUIElements();
    }

    private void CacheUIElements()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        fill = root.Q("health-fill");
        healthText = root.Q<Label>("health-text");

        if (fill == null)
        {
            Debug.LogWarning("health-fill was not found in GameHUD.uxml");
        }

        if (healthText == null)
        {
            Debug.LogWarning("health-text was not found in GameHUD.uxml");
        }
    }

    public void SetHealth(float currentHealth, float maxHealth)
    {
        if (fill == null || healthText == null)
        {
            CacheUIElements();
        }

        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        float normalizedHealth = currentHealth / maxHealth;

        if (fill != null)
        {
            fill.style.width = Length.Percent(normalizedHealth * 100f);
        }

        if (healthText != null)
        {
            healthText.text = $"Life: {Mathf.CeilToInt(currentHealth)}/{Mathf.CeilToInt(maxHealth)}";
        }

        Debug.Log("Health UI updated: " + currentHealth + "/" + maxHealth);
    }
}
