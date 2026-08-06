using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class GameStateTesterUI : MonoBehaviour
{
    Label stateLabel;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        stateLabel = root.Q<Label>("state-label");

        root.Q<Button>("menu-button").clicked += () => GameManager.Instance.SetState(GameState.Menu);
        root.Q<Button>("play-button").clicked += () => GameManager.Instance.SetState(GameState.Playing);
        root.Q<Button>("pause-button").clicked += () => GameManager.Instance.SetState(GameState.Paused);
        root.Q<Button>("death-button").clicked += () => GameManager.Instance.SetState(GameState.Death);

        GameManager.Instance.OnStateChanged += UpdateLabel;
        UpdateLabel(GameManager.Instance.CurrentState);
    }

    void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= UpdateLabel;
    }

    void UpdateLabel(GameState state)
    {
        stateLabel.text = $"Current State: {state}";
    }
}
