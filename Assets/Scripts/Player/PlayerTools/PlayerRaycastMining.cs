using UnityEngine;
using System.Collections;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using MiningAnimation;
using TerrainGeneration;
public class PlayerRaycastMining : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Tilemap mineableTilemap;
    [SerializeField] private Transform miningOrigin; //pickaxe pivot
    [SerializeField] private Vector2 originOffset = new Vector2(0f, 1f);
    
    [Header("Pickaxe viusal")]
    [SerializeField] private Transform pickaxePivot;
    [SerializeField] private GameObject pickaxeSpriteObject;
    private TerrainOperations terrainOperations;

    [Header("Mining settings")]
    [SerializeField] private LayerMask mineableLayer;
    [SerializeField] private float miningRange = 2.5f; // 1.5f in tutorial 
    [SerializeField] private float miningCoolDown = 0.35f;
    [SerializeField] private float swingDuration = 0.2f;
    [SerializeField] private float swingAngle = 55f;

    [Header("Sounds")]
    [SerializeField] private string[] stoneTileNames = { "StoneTile", "CopperTile", "IronOreTile" };

    [Header("Enemy Damage")]
    [SerializeField] private int pickaxeDamage = 1;

    private PlayerAnimationHandler playerAnimation;

    private bool isMining;
    private Quaternion pickaxeRestRotation = Quaternion.identity;

    private void Start()
    {
        if (pickaxePivot != null)
        {
            pickaxeRestRotation = pickaxePivot.localRotation;
        }
        playerAnimation = GetComponentInChildren<PlayerAnimationHandler>();
        if (miningOrigin == null) miningOrigin = transform;
        if (mainCamera == null) mainCamera = Camera.main;

        terrainOperations = new TerrainOperations();

        GameObject terrainGenInstance = GameObject.FindGameObjectWithTag("TerrainGenerator");
        GameObject tileMiningAnimationInstance = GameObject.FindGameObjectWithTag("MiningAnimation");

        terrainOperations.SetTerrain(terrainGenInstance);
        terrainOperations.SetMiningAnimationHandler(tileMiningAnimationInstance.GetComponent<MiningAnimationTileHandler>());
        terrainOperations.SetTerrainTilemap(mineableTilemap);

    }

    private void Update()
    {
        if (PlayerToolModeController.CurrentMode != PlayerToolMode.Mine) return;
        if (Mouse.current == null) return;
        if (Mouse.current.leftButton.wasPressedThisFrame && !isMining && !UIPointer.IsOverUI && !GameMenus.BlocksGameplay)
        {
            StartCoroutine(Mine());
        }
    }

    private IEnumerator Mine()
    {
        isMining = true;
        
        Vector3 mouseWorld = GetMouseWorldPosition();

        float cellSize = mineableTilemap.layoutGrid.cellSize.x;
        Vector2 origin = (Vector2)miningOrigin.position + originOffset;
        Vector2 toMouse = (Vector2)GetMouseWorldPosition() - origin;
        float distance = toMouse.magnitude;
        
        // If too far away do nothing. Half a tile of slack so a tile whose edge is in range still counts.
        if (distance > miningRange + cellSize * 0.5f)
        {
            isMining = false;
            yield break;
        }

        // The ray stops at the cursor, so nothing behind the cursor gets mined.
        // It hits the FIRST thing on the way: the clicked tile, or whatever blocks it (no mining through walls).


        Vector2 direction = toMouse.normalized;
        RaycastHit2D hit = Physics2D.Raycast(origin, direction, miningRange, mineableLayer);
        if (hit.collider == null)
        {
            Debug.Log("Raycast did not hit anything mineable or damageable");
            isMining = false;
            yield break;
        }

        Debug.Log("Raycast hit: " + hit.collider.gameObject.name);

        if (playerAnimation != null)
        {
            playerAnimation.PlayMine();
        }

        if (pickaxeSpriteObject != null)
        {
            pickaxeSpriteObject.SetActive(false);
        }

        yield return StartCoroutine(SwingPickaxe(direction));

        // Check enemy FIRST before trying tilemap
        EnemySlime enemy = hit.collider.GetComponentInParent<EnemySlime>();

        if (enemy != null)
        {
            enemy.TakeDamage(pickaxeDamage, transform.position);
            Debug.Log("Hit enemy with pickaxe");

            yield return new WaitForSeconds(miningCoolDown);

            RestPickaxe();
            isMining = false;
            yield break;
        }
        else
        {
            // Step slightly into the surface we hit, so we get the tile and not the empty cell beside it
            Vector3Int cell = mineableTilemap.WorldToCell(hit.point - hit.normal * cellSize * 0.2f);

            TileBase tile = mineableTilemap.GetTile(cell);


            //TODO: Implement from 'TerrainOperations.cs' instead
            if (tile != null)
            {
                /*
                bool isStone = System.Array.IndexOf(stoneTileNames, tile.name) >= 0;
                mineableTilemap.SetTile(cell, null);
                AudioManager.Play(isStone ? Sound.Stone : Sound.Dig);

                if (PlayerInventory.Instance != null)
                    PlayerInventory.Instance.CollectTile(tile.name);
                */

                bool isStone = System.Array.IndexOf(stoneTileNames, tile.name) >= 0;
                AudioManager.Play(isStone ? Sound.Stone : Sound.Dig);

                if (isStone)
                {
                        float pickaxe_coefficient = 0.5f;
                        float stone_softness = 0.2f;
                        
                        terrainOperations.MineTile(cell.x, cell.y, stone_softness + pickaxe_coefficient);

                } else
                {
                        terrainOperations.MineTile(cell.x, cell.y, 0.4f);
                }


                if (terrainOperations.IsMiningAnimationFinished())
                {
                    terrainOperations.ResetMineAnimation();
                    if (PlayerInventory.Instance != null)
                        PlayerInventory.Instance.CollectTile(tile.name);
                }
            }
        }

        yield return new WaitForSeconds(miningCoolDown);

        RestPickaxe();
        isMining = false;

        ////Gets the actual tiel instead of collider
        ////Without this offset unity may select air cell beside the block
        //Vector3 tileWorldPoint = hit.point - hit.normal * 0.05f;
        //Vector3Int cellPosition = mineableTilemap.WorldToCell(tileWorldPoint);
        //Vector2 cellCenter = mineableTilemap.GetCellCenterWorld(cellPosition);
        //Vector2 toTarget = cellCenter - Origin;

        //TileBase tile = mineableTilemap.GetTile(cellPosition);

        //if (tile == null)
        //{
        //    Debug.Log("Raycast hit collider but no tile found at cell");

        //    if (pickaxeSpriteObject != null)
        //    {
        //        //pickaxeSpriteObject.SetActive(false);
        //    }

        //    yield return new WaitForSeconds(miningCoolDown);

        //    isMining = false;
        //    yield break;
        //}

        //mineableTilemap.SetTile(cellPosition, null);
        //Debug.Log("Mined tile at: " + cellPosition);

        //if (pickaxeSpriteObject != null)
        //{
        //    //pickaxeSpriteObject.SetActive(false);
        //}

        //yield return new WaitForSeconds(miningCoolDown);

        //isMining = false;
    }

    private void RestPickaxe()
    {
        if (pickaxePivot != null)
        {
            pickaxePivot.localRotation = pickaxeRestRotation;
        }

        if (pickaxeSpriteObject != null)
        {
            pickaxeSpriteObject.SetActive(PlayerToolModeController.CurrentMode == PlayerToolMode.Mine);
        }
    }

    private IEnumerator SwingPickaxe(Vector2 direction)
    {
        if (pickaxePivot == null)
        {
            yield return new WaitForSeconds(swingDuration);
            yield break;
        }

        Quaternion originalRotation = pickaxePivot.rotation;
        float aimAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        float startAngle = aimAngle + swingAngle;
        float endAngle = aimAngle - swingAngle;

        for (float timer = 0f; timer < swingDuration; timer += Time.deltaTime)
        {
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
