using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[Serializable]
public class StormEntry
{
    public string name;
    [Range(0f, 1f)] public float start;
    [Range(0f, 1f)] public float length = 0.1f;
    // art - storm icons go in this field on each storm - shows the name as text without them
    public Sprite icon;
    public Color color = new Color(0.6f, 0.6f, 0.7f, 0.6f);
}

[RequireComponent(typeof(UIDocument))]
public class StormTimeline : MonoBehaviour
{
    const string AlertClass = "alert";
    const float PulseSpeed = 2.5f;
    const string FogName = "Fog";
    const float FogOpacity = 0.28f;
    const float FogFadeSeconds = 2f;

    [SerializeField]
    List<StormEntry> storms = new()
    {
        new StormEntry { name = "Lightning", start = 0.08f, length = 0.2f, color = new Color(0.9f, 0.8f, 0.3f, 0.55f) },
        new StormEntry { name = "Fog", start = 0.42f, length = 0.22f, color = new Color(0.7f, 0.75f, 0.8f, 0.55f) },
        new StormEntry { name = "Wind", start = 0.72f, length = 0.2f, color = new Color(0.4f, 0.7f, 0.9f, 0.55f) }
    };

    [SerializeField, Min(1f)] float cycleSeconds = 300f;
    [SerializeField, Min(0f)] float warnSeconds = 20f;

    VisualElement timeline;
    VisualElement segments;
    VisualElement labels;
    VisualElement marker;
    VisualElement fogOverlay;
    float fogCurrent;
    Label status;
    float progress;
    bool externallyDriven;
    StormEntry shownActive;
    StormEntry shownNext;
    int shownSeconds = -1;
    bool shownAlert;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        timeline = root.Q("storm-timeline");
        segments = root.Q("storm-segments");
        labels = root.Q("storm-labels");
        marker = root.Q("storm-marker");
        fogOverlay = root.Q("fog-overlay");
        status = root.Q<Label>("storm-status");

        BuildSegments();
        Refresh();
    }

    void Update()
    {
        if (!externallyDriven)
            progress = Mathf.Repeat(progress + Time.deltaTime / cycleSeconds, 1f);

        Refresh();
        UpdateFog();
    }

    void UpdateFog()
    {
        if (fogOverlay == null) return;

        float target = shownActive != null && shownActive.name == FogName ? FogOpacity : 0f;
        float step = FogOpacity * Time.unscaledDeltaTime / FogFadeSeconds;

        fogCurrent = Mathf.MoveTowards(fogCurrent, target, step);
        fogOverlay.style.opacity = fogCurrent;
    }

    // logic - runs on a fake timer and fake storms - call SetProgress with the real time and SetStorms with the real schedule
    public void SetStorms(IReadOnlyList<StormEntry> upcoming)
    {
        storms = new List<StormEntry>(upcoming);
        BuildSegments();
    }

    public void SetProgress(float normalizedTime)
    {
        externallyDriven = true;
        progress = Mathf.Clamp01(normalizedTime);
        Refresh();
    }

    void BuildSegments()
    {
        segments.Clear();
        labels.Clear();

        foreach (var storm in storms)
        {
            var segment = new VisualElement { pickingMode = PickingMode.Ignore };
            segment.AddToClassList("storm-segment");
            Place(segment, storm);
            segment.style.backgroundColor = storm.color;
            segments.Add(segment);

            var slot = new VisualElement { pickingMode = PickingMode.Ignore };
            slot.AddToClassList("storm-label-slot");
            Place(slot, storm);

            if (storm.icon != null)
            {
                var icon = new VisualElement { pickingMode = PickingMode.Ignore };
                icon.AddToClassList("storm-icon");
                icon.style.backgroundImage = new StyleBackground(storm.icon);
                slot.Add(icon);
            }
            else
            {
                var label = new Label(storm.name) { pickingMode = PickingMode.Ignore };
                label.AddToClassList("storm-name");
                slot.Add(label);
            }

            labels.Add(slot);
        }
    }

    static void Place(VisualElement element, StormEntry storm)
    {
        element.style.left = Length.Percent(storm.start * 100f);
        element.style.width = Length.Percent(storm.length * 100f);
    }

    void Refresh()
    {
        marker.style.left = Length.Percent(progress * 100f);

        StormEntry active = null;
        StormEntry next = null;
        float nextWait = float.MaxValue;

        foreach (var storm in storms)
        {
            if (progress >= storm.start && progress < storm.start + storm.length)
            {
                active = storm;
                break;
            }

            float wait = storm.start - progress;
            if (wait < 0f) wait += 1f;

            if (wait < nextWait)
            {
                nextWait = wait;
                next = storm;
            }
        }

        float secondsToNext = next != null ? nextWait * cycleSeconds : 0f;
        int seconds = Mathf.CeilToInt(secondsToNext);

        if (active != shownActive || next != shownNext || (active == null && seconds != shownSeconds))
        {
            if (active != shownActive) AudioManager.Instance.SetWeather(active?.name);

            shownActive = active;
            shownNext = next;
            shownSeconds = seconds;

            status.text = active != null
                ? $"{active.name} in progress"
                : next != null ? $"{next.name} in {FormatTime(seconds)}" : "Clear skies";
        }

        bool imminent = active != null || (next != null && secondsToNext <= warnSeconds);
        bool alert = imminent && Mathf.Sin(Time.unscaledTime * PulseSpeed * Mathf.PI) > 0f;

        if (alert != shownAlert)
        {
            shownAlert = alert;
            timeline.EnableInClassList(AlertClass, alert);
        }
    }

    static string FormatTime(int totalSeconds) => $"{totalSeconds / 60}:{totalSeconds % 60:00}";
}
