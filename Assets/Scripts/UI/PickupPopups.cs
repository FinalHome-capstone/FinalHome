using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class PickupPopups : MonoBehaviour
{
    class Popup
    {
        public VisualElement element;
        public Label label;
        public ItemDefinition item;
        public int amount;
        public float age;
        public Vector3 origin;
    }

    [SerializeField] Vector2 headOffset = new(0f, 1.5f);
    [SerializeField] float lifetime = 1.2f;
    [SerializeField] float riseDistance = 36f;
    [SerializeField] float stackSpacing = 18f;
    [SerializeField] float mergeWindow = 0.6f;
    [SerializeField, Range(0f, 1f)] float fadeStart = 0.6f;

    readonly List<Popup> popups = new();

    VisualElement layer;
    PlayerInventory inventory;
    Transform player;
    Camera cam;

    void OnEnable()
    {
        layer = GetComponent<UIDocument>().rootVisualElement.Q("pickup-layer");
    }

    void Start()
    {
        inventory = PlayerInventory.Instance;
        if (inventory != null) inventory.Collected += Show;
    }

    void OnDestroy()
    {
        if (inventory != null) inventory.Collected -= Show;
    }

    void Show(ItemDefinition item, int amount)
    {
        if (layer == null || item == null) return;

        foreach (var existing in popups)
        {
            if (existing.item != item || existing.age > mergeWindow) continue;

            existing.amount += amount;
            existing.label.text = TextFor(existing);
            existing.age = 0f;
            return;
        }

        if (!FindTargets()) return;

        var popup = new Popup { item = item, amount = amount, origin = player.position + (Vector3)headOffset };

        popup.element = new VisualElement { pickingMode = PickingMode.Ignore };
        popup.element.AddToClassList("pickup-popup");

        if (item.Icon != null)
        {
            var icon = new VisualElement { pickingMode = PickingMode.Ignore };
            icon.AddToClassList("pickup-icon");
            icon.style.backgroundImage = new StyleBackground(item.Icon);
            popup.element.Add(icon);
        }

        popup.label = new Label(TextFor(popup)) { pickingMode = PickingMode.Ignore };
        popup.label.AddToClassList("pickup-text");
        popup.element.Add(popup.label);

        layer.Add(popup.element);
        popups.Add(popup);
        Place(popup, popups.Count - 1);
    }

    void LateUpdate()
    {
        for (int i = popups.Count - 1; i >= 0; i--)
        {
            var popup = popups[i];
            popup.age += Time.deltaTime;

            if (popup.age < lifetime) continue;

            popup.element.RemoveFromHierarchy();
            popups.RemoveAt(i);
        }

        for (int i = 0; i < popups.Count; i++)
            Place(popups[i], i);
    }

    void Place(Popup popup, int index)
    {
        if (!FindTargets() || layer.panel == null)
        {
            popup.element.style.display = DisplayStyle.None;
            return;
        }

        Vector2 point = RuntimePanelUtils.CameraTransformWorldToPanel(layer.panel, popup.origin, cam);

        float t = Mathf.Clamp01(popup.age / lifetime);
        float rise = riseDistance * (1f - (1f - t) * (1f - t));
        int newer = popups.Count - 1 - index;

        popup.element.style.display = DisplayStyle.Flex;
        popup.element.style.left = point.x;
        popup.element.style.top = point.y - rise - newer * stackSpacing;
        popup.element.style.opacity = t < fadeStart ? 1f : 1f - Mathf.InverseLerp(fadeStart, 1f, t);
    }

    bool FindTargets()
    {
        if (cam == null) cam = Camera.main;

        if (player == null)
        {
            var movement = FindAnyObjectByType<PlayerMovement>();
            if (movement != null) player = movement.transform;
        }

        return cam != null && player != null;
    }

    static string TextFor(Popup popup) => $"+{popup.amount} {popup.item.DisplayName}";
}
