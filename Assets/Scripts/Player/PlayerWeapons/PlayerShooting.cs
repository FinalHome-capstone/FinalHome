using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.U2D.Animation;

public class PlayerShooting : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private PlayerAnimationHandler animator;

    [Header("Shooting settings")]
    [SerializeField] private float shootCooldown = 0.3f;
    [SerializeField] private float shootAnimationDuration = 0.25f;


    private float nextShootTime;
    //private Coroutine shootAnimationCoroutine;

    private void Awake()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (animator == null)
        {
            animator = GetComponentInChildren<PlayerAnimationHandler>();
        }
    }

    private void Update()
    {
        if (PlayerToolModeController.CurrentMode != PlayerToolMode.Shoot)
        {
            return;
        }
        if (PlayerToolModeController.CurrentMode == PlayerToolMode.Shoot)
        {
            animator.ChangeLibrary("Gun");
        }
        if (Mouse.current.leftButton.wasPressedThisFrame && Time.time >= nextShootTime && !UIPointer.IsOverUI && !GameMenus.BlocksGameplay)
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        nextShootTime = Time.time + shootCooldown;
        AudioManager.Play(Sound.Pew);

        Vector3 mouseWorld = GetMouseWorldPosition();
        Vector2 direction = ((Vector2)mouseWorld - (Vector2)firePoint.position).normalized;

        //if (animator != null)
        //{
        //    animator.ResetTrigger("Shoot");
        //    animator.SetTrigger("Shoot");

        //    //if (shootAnimationCoroutine != null)
        //    //{
        //    //    StopCoroutine(shootAnimationCoroutine);
        //    //}

        //    //shootAnimationCoroutine = StartCoroutine(ReturnToGunIdleAfterShoot());
        //}

        GameObject bulletObject = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        BulletProjectile bullet = bulletObject.GetComponent<BulletProjectile>();

        if (bullet != null)
        {
            bullet.Initialize(direction, transform.position);
        }

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        bulletObject.transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    //private IEnumerator ReturnToGunIdleAfterShoot()
    //{
    //    yield return new WaitForSeconds(shootAnimationDuration);

    //    if (PlayerToolModeController.CurrentMode == PlayerToolMode.Shoot && animator != null)
    //    {
    //        animator.CrossFade("GunIdle", 0.05f);
    //    }
    //}


    private Vector3 GetMouseWorldPosition()
    {
        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();

        Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(
            new Vector3(mouseScreenPosition.x, mouseScreenPosition.y, -mainCamera.transform.position.z)
            );

        mouseWorldPosition.z = 0f;
        return mouseWorldPosition;
    }
}


