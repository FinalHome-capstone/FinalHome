using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class PauseMenuController : MonoBehaviour
{
    [SerializeField] private string menuSceneName = "Menu";

    private VisualElement pausePanel;
    private VisualElement settingsPanel;
    private GameManager gameManager;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        pausePanel = root.Q<VisualElement>("pause-panel");
        settingsPanel = root.Q<VisualElement>("settings-panel");

        Button resumeButton = root.Q<Button>("resume-button");
        Button settingsButton = root.Q<Button>("pause-settings-button");
        Button quitButton = root.Q<Button>("pause-quit-button");
        Button settingsBackButton = root.Q<Button>("settings-back-button");

        if (pausePanel == null) Debug.LogWarning("pause-panel was not found.");
        if (settingsPanel == null) Debug.LogWarning("settings-panel was not found.");
        if (resumeButton == null) Debug.LogWarning("resume-button was not found.");
        if (settingsButton == null) Debug.LogWarning("pause-settings-button was not found.");
        if (quitButton == null) Debug.LogWarning("pause-quit-button was not found.");
        if (settingsBackButton == null) Debug.LogWarning("settings-back-button was not found.");

        if (resumeButton != null) resumeButton.clicked += Resume;
        if (settingsButton != null) settingsButton.clicked += OpenSettings;
        if (quitButton != null) quitButton.clicked += ReturnToMainMenu;
        if (settingsBackButton != null) settingsBackButton.clicked += CloseSettings;

        if (GameManager.Instance != null)
        {
            gameManager = GameManager.Instance;
            gameManager.OnStateChanged += OnStateChanged;
            OnStateChanged(gameManager.CurrentState);
        }
        else
        {
            Debug.LogWarning("GameManager.Instance was not found.");
        }
    }

    private void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.OnStateChanged -= OnStateChanged;
        }
    }

    private void Update()
    {
        if (Keyboard.current == null) return;
        if (!Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (GameManager.Instance == null)
        {
            Debug.LogWarning("Cannot pause because GameManager is missing.");
            return;
        }

        if (GameManager.Instance.CurrentState == GameState.Playing)
        {
            if (GameMenus.CloseAll()) return;

            GameManager.Instance.SetState(GameState.Paused);
        }
        else if (GameManager.Instance.CurrentState == GameState.Paused)
        {
            if (settingsPanel != null && settingsPanel.resolvedStyle.display == DisplayStyle.Flex)
                CloseSettings();
            else
                Resume();
        }
    }

    private void Resume()
    {
        if (settingsPanel != null)
        {
            settingsPanel.style.display = DisplayStyle.None;
        }

        if (pausePanel != null)
        {
            pausePanel.style.display = DisplayStyle.None;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetState(GameState.Playing);
        }
    }

    private void OpenSettings()
    {
        if (pausePanel != null)
        {
            pausePanel.style.display = DisplayStyle.None;
        }

        if (settingsPanel != null)
        {
            settingsPanel.style.display = DisplayStyle.Flex;
        }
    }

    private void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.style.display = DisplayStyle.None;
        }

        if (pausePanel != null)
        {
            pausePanel.style.display = DisplayStyle.Flex;
        }
    }

    private void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetState(GameState.Menu);
        }

        SceneManager.LoadScene(menuSceneName);
    }

    private void OnStateChanged(GameState state)
    {
        if (pausePanel != null)
        {
            pausePanel.style.display = state == GameState.Paused
                ? DisplayStyle.Flex
                : DisplayStyle.None;
        }

        if (state != GameState.Paused && settingsPanel != null)
        {
            settingsPanel.style.display = DisplayStyle.None;
        }
    }
}