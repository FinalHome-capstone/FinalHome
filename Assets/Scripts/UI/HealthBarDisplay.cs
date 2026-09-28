using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class HealthBarDisplay : MonoBehaviour
{
    const int MaxHearts = 20;
    const string EmptyClass = "empty";

    [SerializeField, Min(1)] private int healthPerHeart = 1;

    private readonly List<VisualElement> hearts = new();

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

        for (int i = 0; i < MaxHearts; i++)
        {
            var heart = new VisualElement { pickingMode = PickingMode.Ignore };
            heart.AddToClassList("heart");
            heart.style.display = DisplayStyle.None;

            container.Add(heart);
            hearts.Add(heart);
        }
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

        for (int i = 0; i < hearts.Count; i++)
        {
            hearts[i].style.display = i < heartCount ? DisplayStyle.Flex : DisplayStyle.None;
            hearts[i].EnableInClassList(EmptyClass, i >= fullHearts);
        }
    }
}
