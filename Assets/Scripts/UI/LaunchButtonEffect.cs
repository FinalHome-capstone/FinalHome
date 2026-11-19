using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class LaunchButtonEffect : MonoBehaviour
{
    [Header("Emerge")]
    [SerializeField, Min(0.05f)] float emergeDuration = 0.6f;
    [SerializeField] AnimationCurve emergeScale = new(
        new Keyframe(0f, 0.3f),
        new Keyframe(0.6f, 1.12f),
        new Keyframe(1f, 1f));

    [Header("Red Flash (shader filter)")]
    [Tooltip("Flashes per second. Keep this well under 3 so it is safe for photosensitive players.")]
    [SerializeField, Range(0.1f, 2f)] float flashSpeed = 0.7f;
    [SerializeField] Color flashDim = new(0.75f, 0.3f, 0.3f);
    [SerializeField] Color flashBright = new(1f, 0.45f, 0.42f);

    [Header("Pulse")]
    [SerializeField, Range(0f, 0.1f)] float pulseAmount = 0.02f;

    Button button;
    VisualElement face;
    bool wasVisible;
    float visibleTime;

    readonly List<FilterFunction> filters = new();

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        button = root.Q<Button>("ship-launch-button");
        face = root.Q("ship-launch-face");
    }

    void Update()
    {
        if (button == null || face == null) return;

        bool visible = button.resolvedStyle.display == DisplayStyle.Flex && button.panel != null;
        if (visible && !wasVisible) visibleTime = 0f;
        wasVisible = visible;
        if (!visible) return;

        visibleTime += Time.unscaledDeltaTime;
        float t = visibleTime;

        float emerge = Mathf.Clamp01(t / emergeDuration);
        float wave = (1f - Mathf.Cos(t * flashSpeed * Mathf.PI * 2f)) * 0.5f;

        float scale = emergeScale.Evaluate(emerge) * (1f + wave * pulseAmount * emerge);
        button.style.scale = new Scale(new Vector3(scale, scale, 1f));
        button.style.opacity = Mathf.Clamp01(emerge * 2f);

        var tint = new FilterFunction(FilterFunctionType.Tint);
        tint.AddParameter(new FilterParameter(Color.Lerp(flashDim, flashBright, wave)));

        filters.Clear();
        filters.Add(tint);
        face.style.filter = new List<FilterFunction>(filters);
    }
}
