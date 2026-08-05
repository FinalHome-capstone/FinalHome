using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMouseFacing : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private SpriteRenderer playerSpriteRenderer;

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

    }

    private void Update()
    {
        FaceMouse();
    }
    
    private void FaceMouse()
    {
        if (playerSpriteRenderer == null || Mouse.current == null) return;

        Vector3 mouseWorld = GetMouseWorldPosition();

        bool shouldFaceLeft = mouseWorld.x < transform.position.x;

        playerSpriteRenderer.flipX = shouldFaceLeft;

        float sideMultiplier = shouldFaceLeft ? -1f : 1f;

        for (int i = 0; i < sideSwitchPoints.Length; i++)
        {
            //Move the sideSwitchPoints to the correct side of the player
            if (sideSwitchPoints[i] == null) continue;
            
            Vector3 localPos = sideSwitchPoints[i].localPosition;
            localPos.x = originalAbsXPositions[i] * sideMultiplier;
            sideSwitchPoints[i].localPosition = localPos;            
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
