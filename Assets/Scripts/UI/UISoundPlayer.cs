using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Plays UI feedback sounds for a whole UIDocument at once.
///
/// Callbacks are registered on the root rather than on each control, so
/// elements built at runtime (slots, volume rows) are covered automatically.
/// Add one of these next to each UIDocument.
/// </summary>
[RequireComponent(typeof(UIDocument))]
public class UISoundPlayer : MonoBehaviour
{
    [Tooltip("Pointer moves onto a control.")]
    [SerializeField] AudioClip uiHover;

    [Tooltip("Keyboard or gamepad moves between controls.")]
    [SerializeField] AudioClip uiSelect;

    [Tooltip("A control is actually pressed.")]
    [SerializeField] AudioClip uiClick;

    VisualElement root;

    void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        // TrickleDown so the root sees events aimed at its descendants.
        root.RegisterCallback<PointerEnterEvent>(OnHover, TrickleDown.TrickleDown);
        root.RegisterCallback<ClickEvent>(OnClick, TrickleDown.TrickleDown);
        root.RegisterCallback<NavigationMoveEvent>(OnNavigate);
    }

    void OnDisable()
    {
        root.UnregisterCallback<PointerEnterEvent>(OnHover, TrickleDown.TrickleDown);
        root.UnregisterCallback<ClickEvent>(OnClick, TrickleDown.TrickleDown);
        root.UnregisterCallback<NavigationMoveEvent>(OnNavigate);
    }

    void OnHover(PointerEnterEvent evt)
    {
        if (IsControl(evt.target)) Play(uiHover);
    }

    void OnClick(ClickEvent evt)
    {
        if (IsControl(evt.target)) Play(uiClick);
    }

    void OnNavigate(NavigationMoveEvent evt) => Play(uiSelect);

    /// <summary>
    /// Buttons, sliders and toggles are focusable; plain layout containers are
    /// not, which keeps these sounds off backgrounds and panels.
    /// </summary>
    static bool IsControl(IEventHandler target) => target is Focusable f && f.focusable;

    static void Play(AudioClip clip)
    {
        if (clip != null) AudioManager.Instance.PlayOneShot(clip);
    }
}
