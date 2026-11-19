using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class EndScreenController : MonoBehaviour
{
    [SerializeField] private string menuSceneName = "Menu";

    private VisualElement winPanel;
    private VisualElement losePanel;
    private GameManager gameManager;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        winPanel = root.Q<VisualElement>("win-panel");
        losePanel = root.Q<VisualElement>("lose-panel");

        if (winPanel == null) Debug.LogWarning("win-panel was not found.");
        if (losePanel == null) Debug.LogWarning("lose-panel was not found.");

        Bind(root, "win-menu-button", ReturnToMainMenu);
        Bind(root, "lose-menu-button", ReturnToMainMenu);

        gameManager = GameManager.Instance;
        gameManager.OnStateChanged += OnStateChanged;
        OnStateChanged(gameManager.CurrentState);
    }

    private void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.OnStateChanged -= OnStateChanged;
        }
    }

    // logic - win only happens with K right now - call SetState Win from the real goal
#if UNITY_EDITOR || DEVELOPMENT_BUILD
    private void Update()
    {
        if (Keyboard.current == null) return;
        if (!Keyboard.current.kKey.wasPressedThisFrame) return;
        if (GameManager.Instance.CurrentState != GameState.Playing) return;

        GameManager.Instance.SetState(GameState.Win);
    }
#endif

    private void Bind(VisualElement root, string buttonName, System.Action onClick)
    {
        Button button = root.Q<Button>(buttonName);

        if (button == null)
        {
            Debug.LogWarning(buttonName + " was not found.");
            return;
        }

        button.clicked += onClick;
    }

    private void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        GameManager.Instance.SetState(GameState.Menu);
        SceneManager.LoadScene(menuSceneName);
    }

    private void OnStateChanged(GameState state)
    {
        if (state == GameState.Win)
        {
            AudioManager.Play(Sound.Victory);
        }
        else if (state == GameState.Death)
        {
            AudioManager.Play(Sound.GameOver);
        }

        if (winPanel != null)
        {
            winPanel.style.display = state == GameState.Win ? DisplayStyle.Flex : DisplayStyle.None;
        }

        if (losePanel != null)
        {
            losePanel.style.display = state == GameState.Death ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
