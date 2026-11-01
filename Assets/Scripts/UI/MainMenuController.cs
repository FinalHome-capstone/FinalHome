using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class MainMenuController : MonoBehaviour
{
    const string IntroClass = "intro";
    const float TitleBaseOffsetX = 12f;

    [SerializeField] string gameSceneName = "Game";
    [SerializeField] float titleBobHeight = 4f;
    [SerializeField] float titleBobSpeed = 1.6f;
    [SerializeField] float introDelay = 0.25f;

    VisualElement settingsPanel;
    VisualElement title;
    IVisualElementScheduledItem bobLoop;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        settingsPanel = root.Q<VisualElement>("settings-panel");
        title = root.Q<VisualElement>("title");

        root.Q<Button>("play-button").clicked += () => SceneManager.LoadScene(gameSceneName);
        root.Q<Button>("settings-button").clicked += () => settingsPanel.style.display = DisplayStyle.Flex;
        root.Q<Button>("settings-back-button").clicked += () => settingsPanel.style.display = DisplayStyle.None;
        root.Q<Button>("quit-button").clicked += Application.Quit;

        AudioManager.Instance.PlayMusicSfx("Music");
        PlayIntro(root);
    }

    void OnDisable()
    {
        bobLoop?.Pause();
    }

    void PlayIntro(VisualElement root)
    {
        var animated = root.Query<VisualElement>().Where(e => e == title || (e is Button && e.parent.ClassListContains("button-column"))).ToList();

        foreach (var element in animated) element.AddToClassList(IntroClass);

        root.schedule.Execute(() =>
        {
            foreach (var element in animated) element.RemoveFromClassList(IntroClass);
        }).ExecuteLater((long)(introDelay * 1000f));

        bobLoop?.Pause();
        bobLoop = root.schedule.Execute(UpdateTitleBob).Every(16);
    }

    void UpdateTitleBob()
    {
        float y = Mathf.Round(Mathf.Sin(Time.unscaledTime * titleBobSpeed) * titleBobHeight);
        title.style.translate = new Translate(TitleBaseOffsetX, y);
    }
}
