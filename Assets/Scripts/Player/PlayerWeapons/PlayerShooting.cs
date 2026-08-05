using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Animator animator;

    [Header("Shooting settings")]
    [SerializeField] private float shootCooldown = 0.3f;

    private float nextShootTime;

    private void Awake()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    private void Update()
    {
        if (PlayerToolModeController.CurrentMode != PlayerToolMode.Shoot)
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame && Time.time >= nextShootTime)
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        nextShootTime = Time.time + shootCooldown;

        Vector3 mouseWorld = GetMouseWorldPosition();
        Vector2 direction = ((Vector2)mouseWorld - (Vector2)firePoint.position).normalized;

        if (animator != null)
        {
            animator.SetTrigger("Shoot");
        }

        GameObject bulletObject = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        BulletProjectile bullet = bulletObject.GetComponent<BulletProjectile>();

        if (bullet != null)
        {
            bullet.Initialize(direction, transform.position);
        }

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        bulletObject.transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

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


