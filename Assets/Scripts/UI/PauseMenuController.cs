using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class PauseMenuController : MonoBehaviour
{
    VisualElement pausePanel;
    VisualElement settingsPanel;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        pausePanel = root.Q<VisualElement>("pause-panel");
        settingsPanel = root.Q<VisualElement>("settings-panel");

        root.Q<Button>("resume-button").clicked += Resume;
        root.Q<Button>("pause-settings-button").clicked += OpenSettings;
        root.Q<Button>("pause-quit-button").clicked += Application.Quit;
        root.Q<Button>("settings-back-button").clicked += CloseSettings;

        GameManager.Instance.OnStateChanged += OnStateChanged;
    }

    void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= OnStateChanged;
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        if (GameManager.Instance.CurrentState == GameState.Playing)
            GameManager.Instance.SetState(GameState.Paused);
        else if (GameManager.Instance.CurrentState == GameState.Paused)
            Resume();
    }

    void Resume()
    {
        settingsPanel.style.display = DisplayStyle.None;
        GameManager.Instance.SetState(GameState.Playing);
    }

    void OpenSettings()
    {
        pausePanel.style.display = DisplayStyle.None;
        settingsPanel.style.display = DisplayStyle.Flex;
    }

    void CloseSettings()
    {
        settingsPanel.style.display = DisplayStyle.None;
        pausePanel.style.display = DisplayStyle.Flex;
    }

    void OnStateChanged(GameState state)
    {
        pausePanel.style.display = state == GameState.Paused ? DisplayStyle.Flex : DisplayStyle.None;
    }
}
