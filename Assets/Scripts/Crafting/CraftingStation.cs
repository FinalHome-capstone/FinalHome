using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider2D))]
public class CraftingStation : MonoBehaviour
{
    CraftingPanel panel;
    bool playerInRange;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Start()
    {
        panel = FindFirstObjectByType<CraftingPanel>();
        if (panel == null) Debug.LogWarning("CraftingStation could not find a CraftingPanel.");
    }

    void Update()
    {
        if (!playerInRange || panel == null || Keyboard.current == null) return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
            panel.Toggle();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsPlayer(other)) return;

        playerInRange = true;
        if (panel != null) panel.SetStationInRange(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!IsPlayer(other)) return;

        playerInRange = false;
        if (panel != null)
        {
            panel.SetStationInRange(false);
            panel.Close();
        }
    }

    static bool IsPlayer(Collider2D other) => other.GetComponentInParent<PlayerMovement>() != null;
}
