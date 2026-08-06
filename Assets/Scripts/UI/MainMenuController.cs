using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class MainMenuController : MonoBehaviour
{
    [SerializeField] string gameSceneName = "GameScene";

    VisualElement settingsPanel;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        settingsPanel = root.Q<VisualElement>("settings-panel");

        root.Q<Button>("play-button").clicked += () => SceneManager.LoadScene(gameSceneName);
        root.Q<Button>("settings-button").clicked += () => settingsPanel.style.display = DisplayStyle.Flex;
        root.Q<Button>("settings-back-button").clicked += () => settingsPanel.style.display = DisplayStyle.None;
        root.Q<Button>("quit-button").clicked += Application.Quit;
    }
}
