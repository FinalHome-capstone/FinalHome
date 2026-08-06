using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CameraBackgroundLayer : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Camera targetCamera;

    [Header("Scale")]
    [SerializeField] private float extraScale = 1.25f;

    [Header("Follow Amount")]
    [Range(0f, 1f)]
    [SerializeField] private float followAmountX = 0.9f;

    [Range(0f, 1f)]
    [SerializeField] private float followAmountY = 0.75f;

    private SpriteRenderer spriteRenderer;
    private Vector3 cameraStartPosition;
    private Vector3 backgroundStartPosition;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        cameraStartPosition = targetCamera.transform.position;

        backgroundStartPosition = new Vector3(
            targetCamera.transform.position.x,
            targetCamera.transform.position.y,
            transform.position.z
        );

        transform.position = backgroundStartPosition;

        FitToCamera();
    }

    private void LateUpdate()
    {
        Vector3 cameraMovement = targetCamera.transform.position - cameraStartPosition;

        transform.position = new Vector3(
            backgroundStartPosition.x + cameraMovement.x * followAmountX,
            backgroundStartPosition.y + cameraMovement.y * followAmountY,
            transform.position.z
        );
    }

    private void FitToCamera()
    {
        float cameraHeight = targetCamera.orthographicSize * 2f;
        float cameraWidth = cameraHeight * targetCamera.aspect;

        float spriteHeight = spriteRenderer.sprite.bounds.size.y;
        float spriteWidth = spriteRenderer.sprite.bounds.size.x;

        float scaleX = cameraWidth / spriteWidth;
        float scaleY = cameraHeight / spriteHeight;

        float finalScale = Mathf.Max(scaleX, scaleY) * extraScale;

        transform.localScale = new Vector3(finalScale, finalScale, 1f);
    }
}
