using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class GameCursor : MonoBehaviour
{
    enum Kind { None, Ship, Crosshair, Hand, Fist }

    const int Size = 32;
    const string SlotClass = "slot";

    static readonly Color32 White = new Color32(255, 255, 255, 255);
    static readonly Color32 Hull = new Color32(235, 238, 245, 255);
    static readonly Color32 Wing = new Color32(190, 196, 215, 255);
    static readonly Color32 Cockpit = new Color32(90, 170, 255, 255);
    static readonly Color32 Flame = new Color32(255, 165, 45, 255);

    static readonly Vector2 ShipHotspot = new Vector2(7f, 7f);
    static readonly Vector2 CenterHotspot = new Vector2(Size / 2f, Size / 2f);

    static readonly (RectInt rect, Color32 color)[] ShipParts =
    {
        (new RectInt(15, 3, 2, 2), Hull),
        (new RectInt(14, 5, 4, 2), Hull),
        (new RectInt(13, 7, 6, 12), Hull),
        (new RectInt(8, 15, 5, 5), Wing),
        (new RectInt(19, 15, 5, 5), Wing),
        (new RectInt(14, 19, 4, 2), Wing),
        (new RectInt(15, 8, 2, 3), Cockpit),
        (new RectInt(15, 21, 2, 4), Flame)
    };

    static readonly RectInt[] CrosshairShape =
    {
        new RectInt(19, 15, 10, 2),
        new RectInt(3, 15, 10, 2),
        new RectInt(15, 3, 2, 10),
        new RectInt(15, 19, 2, 10)
    };

    static readonly RectInt[] HandShape =
    {
        new RectInt(9, 16, 15, 11),
        new RectInt(9, 5, 3, 12),
        new RectInt(13, 3, 3, 14),
        new RectInt(17, 4, 3, 13),
        new RectInt(21, 7, 3, 10),
        new RectInt(4, 17, 5, 5)
    };

    static readonly RectInt[] FistShape =
    {
        new RectInt(9, 14, 15, 13),
        new RectInt(9, 11, 3, 3),
        new RectInt(13, 10, 3, 4),
        new RectInt(17, 10, 3, 4),
        new RectInt(21, 11, 3, 3),
        new RectInt(5, 18, 5, 5)
    };

    VisualElement root;
    GameManager gameManager;
    Texture2D ship;
    Texture2D crosshair;
    Texture2D hand;
    Texture2D fist;
    bool playing;
    Kind current;

    void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        ship = BuildShip();
        crosshair = Build(CrosshairShape);
        hand = Build(HandShape);
        fist = Build(FistShape);

        gameManager = GameManager.Instance;
        gameManager.OnStateChanged += HandleStateChanged;
        playing = gameManager.CurrentState == GameState.Playing;

        current = Kind.None;
    }

    void OnDisable()
    {
        if (gameManager != null) gameManager.OnStateChanged -= HandleStateChanged;

        UnityEngine.Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);

        if (ship != null) Destroy(ship);
        if (crosshair != null) Destroy(crosshair);
        if (hand != null) Destroy(hand);
        if (fist != null) Destroy(fist);
    }

    void Update()
    {
        Apply(Resolve());
    }

    void HandleStateChanged(GameState state)
    {
        playing = state == GameState.Playing;
    }

    Kind Resolve()
    {
        var picked = PickUnderPointer();

        if (picked == null)
            return playing ? Kind.Crosshair : Kind.Ship;

        if (!IsClickable(picked))
            return Kind.Ship;

        return Mouse.current.leftButton.isPressed ? Kind.Fist : Kind.Hand;
    }

    VisualElement PickUnderPointer()
    {
        var panel = root.panel;
        if (panel == null || Mouse.current == null) return null;

        Vector2 mouse = Mouse.current.position.ReadValue();
        var position = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(mouse.x, Screen.height - mouse.y));
        var picked = panel.Pick(position);

        return picked != null && picked != root && root.Contains(picked) ? picked : null;
    }

    static bool IsClickable(VisualElement element)
    {
        for (var e = element; e != null; e = e.parent)
        {
            if (e is ScrollView) return false;
            if (e is Button || e.focusable || e.ClassListContains(SlotClass)) return true;
        }

        return false;
    }

    void Apply(Kind kind)
    {
        if (kind == current) return;
        current = kind;

        Texture2D texture = kind switch
        {
            Kind.Ship => ship,
            Kind.Crosshair => crosshair,
            Kind.Hand => hand,
            Kind.Fist => fist,
            _ => null
        };

        UnityEngine.Cursor.SetCursor(texture, kind == Kind.Ship ? ShipHotspot : CenterHotspot, CursorMode.Auto);
    }

    static Texture2D Build(RectInt[] shape)
    {
        var canvas = new Color32[Size, Size];

        foreach (var rect in shape)
            Fill(canvas, rect, White);

        return ToTexture(canvas);
    }

    static Texture2D BuildShip()
    {
        var upright = new Color32[Size, Size];

        foreach (var part in ShipParts)
            Fill(upright, part.rect, part.color);

        return ToTexture(Rotate(upright));
    }

    static void Fill(Color32[,] canvas, RectInt rect, Color32 color)
    {
        for (int y = rect.y; y < rect.yMax; y++)
            for (int x = rect.x; x < rect.xMax; x++)
                canvas[x, y] = color;
    }

    static Color32[,] Rotate(Color32[,] source)
    {
        var rotated = new Color32[Size, Size];
        const float k = 0.70710678f;
        float center = Size / 2f;

        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                float dx = x + 0.5f - center;
                float dy = y + 0.5f - center;
                int sx = Mathf.FloorToInt(k * dx - k * dy + center);
                int sy = Mathf.FloorToInt(k * dx + k * dy + center);

                if (sx >= 0 && sy >= 0 && sx < Size && sy < Size)
                    rotated[x, y] = source[sx, sy];
            }
        }

        return rotated;
    }

    static Texture2D ToTexture(Color32[,] canvas)
    {
        var pixels = new Color32[Size * Size];

        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                int index = (Size - 1 - y) * Size + x;

                if (canvas[x, y].a > 0)
                    pixels[index] = canvas[x, y];
                else if (TouchesFilled(canvas, x, y))
                    pixels[index] = new Color32(0, 0, 0, 255);
            }
        }

        var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            hideFlags = HideFlags.HideAndDontSave
        };

        texture.SetPixels32(pixels);
        texture.Apply();

        return texture;
    }

    static bool TouchesFilled(Color32[,] canvas, int x, int y)
    {
        for (int dy = -1; dy <= 1; dy++)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                int nx = x + dx;
                int ny = y + dy;

                if (nx >= 0 && ny >= 0 && nx < Size && ny < Size && canvas[nx, ny].a > 0) return true;
            }
        }

        return false;
    }
}
