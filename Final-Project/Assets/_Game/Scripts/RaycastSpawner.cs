using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(1000)]
public sealed class RaycastSpawner : MonoBehaviour
{
    [SerializeField] private GameObject workLightPrefab;
    [SerializeField] private LayerMask placementLayers;
    [SerializeField] private float maxDistance = 30f;

    private void LateUpdate()
    {
        if (Mouse.current == null ||
            !Mouse.current.rightButton.wasPressedThisFrame ||
            workLightPrefab == null)
            return;

        // Cast from the camera toward the center of the player's view.
        Ray ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance,
            placementLayers, QueryTriggerInteraction.Ignore))
        {
            Instantiate(workLightPrefab, hit.point, Quaternion.identity);
        }
    }
}