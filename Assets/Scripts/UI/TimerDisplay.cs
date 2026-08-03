using System;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class TimerDisplay : MonoBehaviour
{
    float elapsedSeconds;
    Label timerLabel;

    void OnEnable()
    {
        timerLabel = GetComponent<UIDocument>().rootVisualElement.Q<Label>("timer-label");
    }

    void Update()
    {
        elapsedSeconds += Time.deltaTime;
        var t = TimeSpan.FromSeconds(elapsedSeconds);
        timerLabel.text = $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}.{t.Milliseconds:000}";
    }
}
