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

        if (!control.enabledInHierarchy)
        {
            AudioManager.Instance.PlaySfx("Error");
            return;
        }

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
        if (mouse != null && !mouse.leftButton.isPressed)
        {
            releasePending = false;
            Play(pressedWasButton ? Variant(uiKeyRelease, pressedVariant) : uiMouseRelease);
        }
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

    void OnNavigate(NavigationMoveEvent evt) => Play(uiSelect);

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
