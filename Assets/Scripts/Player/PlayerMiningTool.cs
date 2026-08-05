using UnityEngine;
using System.Collections;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using System.Runtime.CompilerServices;
using System.Transactions;

public class PlayerMineTool : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Tilemap mineableTileMap;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private SpriteRenderer bodySpriteRenderer;

    [Header("Pickaxe")]
    [SerializeField] private Transform pickaxePivot;
    [SerializeField] private GameObject pickaxeSpriteObject;

    [Header("Mining Settings")]
    [SerializeField] private float miningRange = 2.5f;
    [SerializeField] private float swingDuration = 0.2f;
    [SerializeField] private float miningCoolDown = 0.35f;
    [SerializeField] private float swingAngle = 55f;

    private bool isMining;

    private void Start()
    {
        if (pickaxeSpriteObject != null)
        {
            pickaxeSpriteObject.SetActive(false);
        }
    }

    private void Update()
    {
        FaceMouse();

        if(Input.GetMouseButtonDown(0) && !isMining)
        {
            StartCoroutine(Mine());
        }
    }

    private void FaceMouse()
    {
        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);

        if (bodySpriteRenderer != null)
        {
            bodySpriteRenderer.flipX = mouseWorld.x < transform.position.x;
        }
    }

    private IEnumerator Mine()
    {
        isMining = true;

        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0f;

        Vector3Int targetCell = mineableTileMap.WorldToCell(mouseWorld);
        Vector3 targetCellCenter = mineableTileMap.GetCellCenterWorld(targetCell);

        float distance = Vector2.Distance(transform.position, targetCellCenter);

        if (distance < miningRange)
        {
            Debug.Log("Block is too far");
            isMining = false;
            yield break;
        }

        TileBase tile = mineableTileMap.GetTile(targetCell);

        if (tile == null)
        {
            Debug.Log("No tile to mine");
            isMining = false;
            yield break;
        }

        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger("Mine");
        }

        if (pickaxeSpriteObject != null)
        {
            pickaxeSpriteObject.SetActive(true);
        }

        Vector2 direction = targetCellCenter - pickaxePivot.position;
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

        mineableTileMap.SetTile(targetCell, null);

        if(pickaxeSpriteObject != null)
        {
            pickaxeSpriteObject.SetActive(false);
        }

        yield return new WaitForSeconds(miningCoolDown);

        isMining = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, miningRange);
    }
}
