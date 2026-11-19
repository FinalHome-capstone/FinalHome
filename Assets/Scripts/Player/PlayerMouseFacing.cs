using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMouseFacing : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;
    //[SerializeField] private SpriteRenderer playerSpriteRenderer;
    [SerializeField] private PlayerAnimationHandler animator;

    [Header("Points that switch sides")]
    [SerializeField] private Transform[] sideSwitchPoints;

    private float[] originalAbsXPositions;

    private void Awake()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        originalAbsXPositions = new float[sideSwitchPoints.Length];

        for (int i = 0; i < sideSwitchPoints.Length; i++)
        {
            if (sideSwitchPoints[i] != null)
            {
                originalAbsXPositions[i] = Mathf.Abs(sideSwitchPoints[i].localPosition.x);
            }
        }

        if (animator == null)
        {
            animator = GetComponentInChildren<PlayerAnimationHandler>();
        }

    }

    // fixing player direction
    private void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.isPressed && !GameMenus.BlocksGameplay)
        {
            FaceMouse();
        }
        else if (InputManager.Movement.x != 0f)
        {
            FaceSide(InputManager.Movement.x < 0f);
        }
    }

    private void FaceMouse()
    {
        if (animator == null || Mouse.current == null) return;

        Vector3 mouseWorld = GetMouseWorldPosition();

        FaceSide(mouseWorld.x < transform.position.x);
    }

    private void FaceSide(bool shouldFaceLeft)
    {
        if (animator == null) return;

        //playerSpriteRenderer.flipX = shouldFaceLeft;
        animator.TurnLeft(shouldFaceLeft);

        float sideMultiplier = shouldFaceLeft ? -1f : 1f;

        for (int i = 0; i < sideSwitchPoints.Length; i++)
        {
            //Move the sideSwitchPoints to the correct side of the player
            if (sideSwitchPoints[i] == null) continue;
            
            Vector3 localPos = sideSwitchPoints[i].localPosition;
            localPos.x = originalAbsXPositions[i] * sideMultiplier;
            sideSwitchPoints[i].localPosition = localPos;

            Vector3 localScale = sideSwitchPoints[i].localScale;
            localScale.x = Mathf.Abs(localScale.x) * sideMultiplier;
            sideSwitchPoints[i].localScale = localScale;
        }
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
