using UnityEngine.UIElements;

public static class PanelTransition
{
    const string HiddenClass = "panel-hidden";
    const string ClosingClass = "panel-closing";
    const long ShowDelayMs = 16;
    const long HideDelayMs = 200;

    public static void Show(VisualElement panel)
    {
        panel.RemoveFromClassList(ClosingClass);
        panel.style.display = DisplayStyle.Flex;

        panel.schedule.Execute(() =>
        {
            if (!panel.ClassListContains(ClosingClass))
                panel.RemoveFromClassList(HiddenClass);
        }).StartingIn(ShowDelayMs);
    }

    public static void Hide(VisualElement panel)
    {
        panel.AddToClassList(ClosingClass);
        panel.AddToClassList(HiddenClass);

        panel.schedule.Execute(() =>
        {
            if (!panel.ClassListContains(ClosingClass)) return;

            panel.style.display = DisplayStyle.None;
            panel.RemoveFromClassList(ClosingClass);
        }).StartingIn(HideDelayMs);
    }
}
