using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class HealthBarDisplay : MonoBehaviour
{
    const int MaxHearts = 20;
    const string EmptyClass = "empty";
    const string HitClass = "hit";
    const string PulseClass = "pulse";
    const long HitHoldMs = 70;
    const long PulseIntervalMs = 450;

    [SerializeField, Min(1)] private int healthPerHeart = 1;

    private readonly List<VisualElement> hearts = new();

    private VisualElement heartContainer;
    private VisualElement flash;
    private VisualElement pulseHeart;
    private IVisualElementScheduledItem pulseLoop;
    private float lastHealth = -1f;

    private void OnEnable()
    {
        BuildHearts();
    }

    private void BuildHearts()
    {
        hearts.Clear();

        var container = GetComponent<UIDocument>().rootVisualElement.Q("health-hearts");
        if (container == null)
        {
            Debug.LogWarning("health-hearts was not found in GameHUD.uxml");
            return;
        }

        container.Clear();

        heartContainer = container;
        flash = GetComponent<UIDocument>().rootVisualElement.Q("damage-flash");

        pulseLoop?.Pause();
        pulseLoop = container.schedule.Execute(() => pulseHeart?.ToggleInClassList(PulseClass)).Every(PulseIntervalMs);

        for (int i = 0; i < MaxHearts; i++)
        {
            var heart = new VisualElement { pickingMode = PickingMode.Ignore };
            heart.AddToClassList("heart");
            heart.style.display = DisplayStyle.None;

            container.Add(heart);
            hearts.Add(heart);
        }
    }

    private void Hit()
    {
        flash?.AddToClassList(HitClass);
        heartContainer.AddToClassList(HitClass);

        heartContainer.schedule.Execute(() =>
        {
            flash?.RemoveFromClassList(HitClass);
            heartContainer.RemoveFromClassList(HitClass);
        }).StartingIn(HitHoldMs);
    }

    public void SetHealth(float currentHealth, float maxHealth)
    {
        if (hearts.Count == 0)
        {
            BuildHearts();
        }

        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        int heartCount = Mathf.Clamp(Mathf.CeilToInt(maxHealth / healthPerHeart), 1, MaxHearts);
        int fullHearts = Mathf.CeilToInt(currentHealth / healthPerHeart);

        if (lastHealth >= 0f && currentHealth < lastHealth) Hit();
        lastHealth = currentHealth;

        pulseHeart = currentHealth > 0f && fullHearts == 1 ? hearts[0] : null;

        for (int i = 0; i < hearts.Count; i++)
            if (hearts[i] != pulseHeart) hearts[i].RemoveFromClassList(PulseClass);

        for (int i = 0; i < hearts.Count; i++)
        {
            hearts[i].style.display = i < heartCount ? DisplayStyle.Flex : DisplayStyle.None;
            hearts[i].EnableInClassList(EmptyClass, i >= fullHearts);
        }
    }
}
