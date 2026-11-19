using UnityEngine;
using UnityEngine.UIElements;

public static class FloatingTooltip
{
    const float Gap = 6f;
    const float Margin = 4f;

    class Anchor
    {
        public Rect rect;
    }

    public static void Attach(VisualElement tooltip)
    {
        tooltip.userData = new Anchor();
        tooltip.RegisterCallback<GeometryChangedEvent>(_ => Clamp(tooltip));
    }

    public static void ShowBeside(VisualElement tooltip, Rect anchorWorld)
    {
        var parent = tooltip.hierarchy.parent;
        if (parent == null || tooltip.userData is not Anchor anchor) return;

        anchor.rect = parent.WorldToLocal(anchorWorld);
        tooltip.style.display = DisplayStyle.Flex;
        tooltip.style.left = anchor.rect.xMax + Gap;
        tooltip.style.top = anchor.rect.y;
        tooltip.BringToFront();
        Clamp(tooltip);
    }

    public static void Hide(VisualElement tooltip)
    {
        tooltip.style.display = DisplayStyle.None;
    }

    static void Clamp(VisualElement tooltip)
    {
        var parent = tooltip.hierarchy.parent;
        if (parent == null || tooltip.userData is not Anchor anchor) return;
        if (tooltip.resolvedStyle.display == DisplayStyle.None) return;

        var size = tooltip.layout.size;
        var bounds = parent.contentRect;
        if (float.IsNaN(size.x) || size.x <= 0f || bounds.width <= 0f) return;

        float left = anchor.rect.xMax + Gap;
        if (left + size.x > bounds.width - Margin)
            left = anchor.rect.xMin - Gap - size.x;

        left = Mathf.Clamp(left, Margin, Mathf.Max(Margin, bounds.width - size.x - Margin));
        float top = Mathf.Clamp(anchor.rect.y, Margin, Mathf.Max(Margin, bounds.height - size.y - Margin));

        if (!Mathf.Approximately(tooltip.resolvedStyle.left, left)) tooltip.style.left = left;
        if (!Mathf.Approximately(tooltip.resolvedStyle.top, top)) tooltip.style.top = top;
    }
}
