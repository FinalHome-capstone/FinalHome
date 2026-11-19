using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class CraftFlyEffect : MonoBehaviour
{
    class Flyer
    {
        public VisualElement element;
        public VisualElement target;
        public Vector2 from;
        public Vector2 size;
        public float age;
    }

    class Pop
    {
        public VisualElement slot;
        public float age;
    }

    [Header("Flight")]
    [SerializeField, Min(0.05f)] float duration = 0.55f;
    [SerializeField] AnimationCurve travel = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [Tooltip("How high the icon arcs above the straight line, in pixels. Negative arcs downward.")]
    [SerializeField] float arcHeight = 90f;
    [SerializeField] float spinDegrees;

    [Header("Look")]
    [SerializeField, Range(0f, 1f)] float startOpacity = 0.75f;
    [SerializeField, Range(0f, 1f)] float endOpacity = 0.35f;
    [SerializeField, Min(0.05f)] float startScale = 1f;
    [SerializeField, Min(0.05f)] float endScale = 0.55f;

    [Header("Landing")]
    [SerializeField, Min(1f)] float landPopScale = 1.15f;
    [SerializeField, Min(0f)] float landPopDuration = 0.15f;

    [SerializeField] bool useUnscaledTime = true;

    readonly List<Flyer> flyers = new();
    readonly List<Pop> pops = new();

    VisualElement layer;
    CraftingController controller;
    CraftingPanel panel;
    InventoryOverlay inventoryGrid;

    void OnEnable()
    {
        layer = GetComponent<UIDocument>().rootVisualElement.Q("crafting-overlay");
        panel = GetComponent<CraftingPanel>();
        inventoryGrid = GetComponent<InventoryOverlay>();
    }

    void Start()
    {
        controller = GetComponent<CraftingController>();
        if (controller != null) controller.Crafted += Launch;
    }

    void OnDestroy()
    {
        if (controller != null) controller.Crafted -= Launch;
    }

    void Launch(CraftingRecipe recipe)
    {
        if (layer == null || panel == null || inventoryGrid == null || recipe.Result == null) return;

        var source = panel.ResultIcon;
        var target = inventoryGrid.SlotFor(recipe.Result);
        if (source == null || target == null || recipe.Result.Icon == null) return;

        Rect start = layer.WorldToLocal(source.worldBound);
        if (start.width <= 0f || start.height <= 0f) return;

        var element = new VisualElement { pickingMode = PickingMode.Ignore };
        element.AddToClassList("craft-flyer");
        element.style.backgroundImage = new StyleBackground(recipe.Result.Icon);
        element.style.width = start.width;
        element.style.height = start.height;
        layer.Add(element);

        var flyer = new Flyer { element = element, target = target, from = start.center, size = start.size };
        flyers.Add(flyer);
        Place(flyer, 0f);
    }

    void Update()
    {
        float delta = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

        for (int i = flyers.Count - 1; i >= 0; i--)
        {
            var flyer = flyers[i];
            flyer.age += delta;

            float t = Mathf.Clamp01(flyer.age / duration);
            Place(flyer, t);

            if (t < 1f) continue;

            flyer.element.RemoveFromHierarchy();
            flyers.RemoveAt(i);
            StartPop(flyer.target);
        }

        for (int i = pops.Count - 1; i >= 0; i--)
        {
            var pop = pops[i];
            pop.age += delta;

            float t = landPopDuration > 0f ? Mathf.Clamp01(pop.age / landPopDuration) : 1f;
            float scale = Mathf.Lerp(landPopScale, 1f, t);
            pop.slot.style.scale = new Scale(new Vector3(scale, scale, 1f));

            if (t < 1f) continue;

            pop.slot.style.scale = StyleKeyword.Null;
            pops.RemoveAt(i);
        }
    }

    void Place(Flyer flyer, float t)
    {
        float eased = travel != null ? travel.Evaluate(t) : t;
        Vector2 to = layer.WorldToLocal(flyer.target.worldBound).center;

        Vector2 point = Vector2.LerpUnclamped(flyer.from, to, eased);
        point.y -= arcHeight * 4f * eased * (1f - eased);

        float scale = Mathf.Lerp(startScale, endScale, eased);

        flyer.element.style.left = point.x - flyer.size.x * 0.5f;
        flyer.element.style.top = point.y - flyer.size.y * 0.5f;
        flyer.element.style.scale = new Scale(new Vector3(scale, scale, 1f));
        flyer.element.style.rotate = new Rotate(new Angle(spinDegrees * eased, AngleUnit.Degree));
        flyer.element.style.opacity = Mathf.Lerp(startOpacity, endOpacity, t);
    }

    void StartPop(VisualElement slot)
    {
        if (slot == null || landPopDuration <= 0f || landPopScale <= 1f) return;

        foreach (var pop in pops)
        {
            if (pop.slot != slot) continue;

            pop.age = 0f;
            return;
        }

        pops.Add(new Pop { slot = slot });
    }
}
