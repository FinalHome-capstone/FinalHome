using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class UISoundPlayer : MonoBehaviour
{
    const string SlotClass = "slot";

    static readonly string[] keyClasses =
    {
        "state-button", "craft-button", "build-toggle", "volume-step", "volume-mute", "button-red"
    };

    [Tooltip("Keyboard or gamepad moves between controls.")]
    [SerializeField, ClipDropdown] AudioClip uiSelect;

    [Tooltip("Plain clickable things like list entries and tabs: pressed down.")]
    [SerializeField, ClipDropdown] AudioClip uiMousePress;

    [Tooltip("Plain clickable things like list entries and tabs: released.")]
    [SerializeField, ClipDropdown] AudioClip uiMouseRelease;

    [Tooltip("Blue and red buttons: pressed down.")]
    [SerializeField, ClipDropdown] AudioClip[] uiKeyPress;

    [Tooltip("Blue and red buttons: released.")]
    [SerializeField, ClipDropdown] AudioClip[] uiKeyRelease;

    VisualElement root;
    VisualElement pressedControl;
    bool pressedWasButton;
    int pressedVariant;
    int escapeVariant;
    bool releasePending;

    void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        root.RegisterCallback<PointerDownEvent>(OnPress, TrickleDown.TrickleDown);
        root.RegisterCallback<NavigationSubmitEvent>(OnSubmit, TrickleDown.TrickleDown);
        root.RegisterCallback<NavigationMoveEvent>(OnNavigate);
    }

    void OnDisable()
    {
        root.UnregisterCallback<PointerDownEvent>(OnPress, TrickleDown.TrickleDown);
        root.UnregisterCallback<NavigationSubmitEvent>(OnSubmit, TrickleDown.TrickleDown);
        root.UnregisterCallback<NavigationMoveEvent>(OnNavigate);
    }

    void OnPress(PointerDownEvent evt)
    {
        var control = FindControl(evt.target);
        if (control == null) return;
        if (IsInHotbar(control)) return;

        if (!control.enabledInHierarchy)
        {
            AudioManager.Play(Sound.Error);
            return;
        }

        pressedControl = control;
        pressedWasButton = IsBlueOrRed(control);
        releasePending = true;

        if (pressedWasButton)
        {
            pressedVariant = RandomIndex(uiKeyPress);
            Play(Variant(uiKeyPress, pressedVariant));
        }
        else
        {
            Play(uiMousePress);
        }
    }

    void Update()
    {
        PlayEscapeSounds();

        if (!releasePending) return;

        var mouse = Mouse.current;
        if (mouse == null) return;

        if (!mouse.leftButton.isPressed)
        {
            releasePending = false;
            pressedControl = null;
            Play(pressedWasButton ? Variant(uiKeyRelease, pressedVariant) : uiMouseRelease);
        }
        else if (!IsShown(pressedControl))
        {
            releasePending = false;
            pressedControl = null;
        }
        else if (!IsPointerOver(pressedControl, mouse.position.ReadValue()))
        {
            releasePending = false;
            pressedControl = null;
            AudioManager.Play(Sound.Error);
        }
    }

    static bool IsShown(VisualElement element)
    {
        return element != null && element.panel != null && element.visible
            && element.resolvedStyle.display != DisplayStyle.None
            && element.worldBound.width > 0f;
    }

    static bool IsPointerOver(VisualElement element, Vector2 mouse)
    {
        var screen = new Vector2(mouse.x, Screen.height - mouse.y);
        return element.worldBound.Contains(RuntimePanelUtils.ScreenToPanel(element.panel, screen));
    }

    void PlayEscapeSounds()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            escapeVariant = RandomIndex(uiKeyPress);
            Play(Variant(uiKeyPress, escapeVariant));
        }
        else if (keyboard.escapeKey.wasReleasedThisFrame)
        {
            Play(Variant(uiKeyRelease, escapeVariant));
        }
    }

    void OnSubmit(NavigationSubmitEvent evt)
    {
        var control = FindControl(evt.target);
        if (control == null || !control.enabledInHierarchy) return;

        Play(IsBlueOrRed(control) ? Variant(uiKeyPress, RandomIndex(uiKeyPress)) : uiMousePress);
    }

    void OnNavigate(NavigationMoveEvent evt)
    {
        if (GameManager.Instance.CurrentState == GameState.Playing) return;
        if (evt.target is not VisualElement target || target.focusController?.focusedElement == null) return;

        Play(uiSelect);
    }

    static VisualElement FindControl(IEventHandler target)
    {
        var element = target as VisualElement;
        while (element != null)
        {
            if (element.focusable || element.ClassListContains(SlotClass))
                return element;
            element = element.parent;
        }
        return null;
    }

    static bool IsInHotbar(VisualElement element)
    {
        for (var e = element; e != null; e = e.parent)
            if (e.name == "hotbar") return true;

        return false;
    }

    static bool IsBlueOrRed(VisualElement element)
    {
        foreach (var name in keyClasses)
            if (element.ClassListContains(name)) return true;
        return false;
    }

    static int RandomIndex(AudioClip[] clips) => clips == null ? 0 : Random.Range(0, clips.Length);

    static AudioClip Variant(AudioClip[] clips, int index)
    {
        if (clips == null || clips.Length == 0) return null;
        return clips[Mathf.Min(index, clips.Length - 1)];
    }

    static void Play(AudioClip clip)
    {
        if (clip != null) AudioManager.Instance.PlayOneShot(clip);
    }
}
