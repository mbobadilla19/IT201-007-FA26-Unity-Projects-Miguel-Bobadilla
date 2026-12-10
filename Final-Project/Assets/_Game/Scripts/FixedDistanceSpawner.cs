using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(1000)]
public sealed class FixedDistanceSpawner : MonoBehaviour
{
    [SerializeField] private GameObject bottlePrefab;
    [SerializeField] private bool bottlePlacementEnabled = false;
    private const float SpawnDistance = 3f;

    private bool spawnRequested;

    private void Update()
    {
        spawnRequested = bottlePlacementEnabled &&
            Mouse.current?.leftButton.wasPressedThisFrame == true;
    }

    // Run after the first-person camera has finished moving for this frame.
    private void LateUpdate()
    {
        if (!bottlePlacementEnabled || !spawnRequested || bottlePrefab == null)
            return;

        Vector3 spawnPosition = transform.position + transform.forward * SpawnDistance;
        Instantiate(bottlePrefab, spawnPosition, Quaternion.identity);
    }
}