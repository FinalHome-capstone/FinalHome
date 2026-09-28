using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public static class UIPointer
{
    public static bool IsOverUI
    {
        get
        {
            if (Mouse.current == null) return false;

            Vector2 mouse = Mouse.current.position.ReadValue();
            var screenPosition = new Vector2(mouse.x, Screen.height - mouse.y);

            foreach (var document in Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                var root = document.rootVisualElement;
                var panel = root?.panel;
                if (panel == null) continue;

                var picked = panel.Pick(RuntimePanelUtils.ScreenToPanel(panel, screenPosition));
                if (picked != null && picked != root && root.Contains(picked))
                    return true;
            }

            return false;
        }
    }
}
