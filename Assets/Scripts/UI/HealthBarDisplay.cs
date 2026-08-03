using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class HealthBarDisplay : MonoBehaviour
{
    VisualElement fill;

    void OnEnable()
    {
        fill = GetComponent<UIDocument>().rootVisualElement.Q("health-fill");
    }

    /// <summary>Sets the bar from 0 (empty) to 1 (full).</summary>
    public void SetHealth(float normalized)
    {
        fill.style.width = Length.Percent(Mathf.Clamp01(normalized) * 100f);
    }
}
