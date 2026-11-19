using UnityEngine;
using UnityEngine.InputSystem;

public class ShipConsole : MonoBehaviour
{
    [Tooltip("Offset from this object's position to the spot the player stands at to open the ship overview.")]
    [SerializeField] Vector2 centerOffset;
    [Tooltip("Half width and half height of the area around the center where [E] works.")]
    [SerializeField] Vector2 range = new(2.5f, 5f);

    [Header("Hint Text")]
    [Tooltip("World offset from the ship's center to where the [E] hint floats.")]
    [SerializeField] Vector2 hintOffset = new(0f, 3.4f);
    [SerializeField, Min(1f)] float hintFontSize = 18f;

    ShipOverviewPanel panel;
    Transform player;
    bool inRange;

    Vector2 Center => (Vector2)transform.position + centerOffset;

    void Start()
    {
        panel = FindAnyObjectByType<ShipOverviewPanel>();
        if (panel == null) Debug.LogWarning("ShipConsole could not find a ShipOverviewPanel.");
    }

    void OnDisable()
    {
        if (inRange && panel != null) panel.SetConsoleInRange(false);
        inRange = false;
    }

    void Update()
    {
        if (panel == null || !FindPlayer()) return;

        Vector2 offset = (Vector2)player.position - Center;
        bool nowInRange = Mathf.Abs(offset.x) <= range.x && Mathf.Abs(offset.y) <= range.y;

        if (nowInRange != inRange)
        {
            inRange = nowInRange;
            panel.SetConsoleInRange(inRange);
        }

        if (inRange && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            panel.Toggle();
    }

    void LateUpdate()
    {
        if (inRange && panel != null)
            panel.PlaceConsoleHint((Vector2)transform.position + hintOffset, hintFontSize);
    }

    bool FindPlayer()
    {
        if (player != null) return true;

        var movement = FindAnyObjectByType<PlayerMovement>();
        if (movement != null) player = movement.transform;

        return player != null;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(Center, range * 2f);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere((Vector2)transform.position + hintOffset, 0.25f);
    }
}
