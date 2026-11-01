using UnityEngine;
using System.Collections;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
public class PlayerRaycastMining : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Tilemap mineableTilemap;
    [SerializeField] private Transform miningOrigin; //pickaxe pivot
    [SerializeField] private Animator playerAnimator;

    [Header("Pickaxe viusal")]
    [SerializeField] private Transform pickaxePivot;
    [SerializeField] private GameObject pickaxeSpriteObject;

    [Header("Mining settings")]
    [SerializeField] private LayerMask mineableLayer;
    [SerializeField] private float miningRange = 2.5f;
    [SerializeField] private float miningCoolDown = 0.35f;
    [SerializeField] private float swingDuration = 0.2f;
    [SerializeField] private float swingAngle = 55f;

    [Header("Sounds")]
    [SerializeField] private string[] stoneTileNames = { "AllTiles-Sheet-2_10", "AllTiles-Sheet-2_2" };

    [Header("Enemy Damage")]
    [SerializeField] private int pickaxeDamage = 1;

    private static readonly string[] dirtSounds = { "Dig1", "Dig2", "Dig3", "Dig4", "Dig5" };
    private static readonly string[] stoneSounds = { "Stone1", "Stone2", "Stone3", "Stone4" };

    private bool isMining;

    private void Start()
    {
        if (pickaxeSpriteObject != null)
        {
            //pickaxeSpriteObject.SetActive(false);
        } 
    }

    private void Update()
    {
        if (PlayerToolModeController.CurrentMode != PlayerToolMode.Mine)
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame && !isMining && !UIPointer.IsOverUI)
        {
            StartCoroutine(Mine());
        }
    }

    private IEnumerator Mine()
    {
        isMining = true;

        Vector3 mouseWorld = GetMouseWorldPosition();

        Vector2 Origin = miningOrigin.position;
        Vector2 direction = ((Vector2)mouseWorld - Origin).normalized;
        
        RaycastHit2D hit = Physics2D.Raycast(Origin, direction, miningRange, mineableLayer);

        if (hit.collider == null)
        {
            Debug.Log("Raycast did not hit anything mineable or damageable");
            isMining = false;
            yield break;
        }

        Debug.Log("Raycast hit: " + hit.collider.gameObject.name);

        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger("Mine");
        }

        if (pickaxeSpriteObject != null)
        {
            //pickaxeSpriteObject.SetActive(true);
        }

        yield return StartCoroutine(SwingPickaxe(direction));

        // Check enemy FIRST before trying tilemap
        EnemySlime enemy = hit.collider.GetComponentInParent<EnemySlime>();

        if (enemy != null)
        {
            enemy.TakeDamage(pickaxeDamage, transform.position);
            Debug.Log("Hit enemy with pickaxe");

            if (pickaxeSpriteObject != null)
            {
                //pickaxeSpriteObject.SetActive(false);
            }

            yield return new WaitForSeconds(miningCoolDown);

            isMining = false;
            yield break;
        }

        //Gets the actual tiel instead of collider
        //Without this offset unity may select air cell beside the block
        Vector3 tileWorldPoint = hit.point - hit.normal * 0.05f;
        Vector3Int cellPosition = mineableTilemap.WorldToCell(tileWorldPoint);

        TileBase tile = mineableTilemap.GetTile(cellPosition);

        if (tile == null)
        {
            Debug.Log("Raycast hit collider but no tile found at cell");

            if (pickaxeSpriteObject != null)
            {
                //pickaxeSpriteObject.SetActive(false);
            }

            yield return new WaitForSeconds(miningCoolDown);

            isMining = false;
            yield break;
        }

        bool isStone = System.Array.IndexOf(stoneTileNames, tile.name) >= 0;
        mineableTilemap.SetTile(cellPosition, null);
        AudioManager.Instance.PlayRandomSfx(isStone ? stoneSounds : dirtSounds);
        Debug.Log("Mined tile at: " + cellPosition);

        if (pickaxeSpriteObject != null)
        {
            //pickaxeSpriteObject.SetActive(false);
        }

        yield return new WaitForSeconds(miningCoolDown);

        isMining = false;
    }

    private IEnumerator SwingPickaxe(Vector2 direction)
    {
        if (pickaxePivot == null)
        {
            yield break;
        }

        float aimAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        float startAngle = aimAngle + swingAngle;
        float endAngle = aimAngle - swingAngle;

        float timer = 0f;

        while (timer < swingDuration)
        {
            timer += Time.deltaTime;

            float t = timer / swingDuration;
            float currentAngle = Mathf.Lerp(startAngle, endAngle, t);

            pickaxePivot.rotation = Quaternion.Euler(0f, 0f, currentAngle);

            yield return null;
        }
    }

    private Vector3 GetMouseWorldPosition()
    {
        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();

        Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(
            new Vector3(mouseScreenPosition.x, mouseScreenPosition.y, -mainCamera.transform.position.z));

        mouseWorldPosition.z = 0f;
        return mouseWorldPosition;
    }

    private void OnDrawGizmosSelected()
    {
        if (miningOrigin == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(miningOrigin.position, miningRange);
    }
}
