using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(1000)]
public sealed class RaycastSpawner : MonoBehaviour
{
    [SerializeField] private GameObject workLightPrefab;
    [SerializeField] private LayerMask placementLayers = Physics.DefaultRaycastLayers;
    [SerializeField] private float maxDistance = 10f;
    [SerializeField] private bool officeOnly = true;
    [SerializeField, Min(0)] private int batteryCost = 1;
    [SerializeField, Min(1)] private int maxPlacedTorches = 3;
    [SerializeField] private bool requireTorchPickup = true;
    private bool hasTorch;
    private float nextPlacement;
    private readonly Queue<GameObject> placed = new Queue<GameObject>();

    public void CollectTorch()
    {
        hasTorch = true;
    }

    private void Awake()
    {
        // Older scene copies only checked Terrain, skipping the visible Default-layer floor.
        int terrain = LayerMask.NameToLayer("Terrain");
        if (placementLayers.value == 0 ||
            (terrain >= 0 && placementLayers.value == (1 << terrain)))
            placementLayers = Physics.DefaultRaycastLayers;
    }

    private void LateUpdate()
    {
        if (officeOnly && SceneManager.GetActiveScene().name != "Office(finalScene)") return;
        if (SubtitleDialogue.InteractionBlocked || Mouse.current == null ||
            !Mouse.current.rightButton.wasPressedThisFrame ||
            Time.time < nextPlacement) return;
        LightResources supplies = LightResources.FindOrCreate();
        if (workLightPrefab == null)
        {
            if (supplies != null) supplies.ShowMessage("Assign the lantern asset to MainCamera > Raycast Spawner > Work Light Prefab.");
            return;
        }
        if (requireTorchPickup && !hasTorch)
        {
            if (supplies != null) supplies.ShowMessage("Find and pick up the lantern first.");
            return;
        }
        Ray ray = new Ray(transform.position, transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance, placementLayers,
            QueryTriggerInteraction.Ignore))
        {
            if (supplies != null) supplies.ShowMessage("No floor found. Aim down nearby; check the floor collider and Placement Layers.");
            return;
        }
        if (hit.normal.y < 0.7f)
        {
            if (supplies != null) supplies.ShowMessage("Aim at the floor to place a torch.");
            return;
        }
        if (supplies == null || !supplies.TrySpend(batteryCost)) return;
        GameObject torch = Instantiate(workLightPrefab, hit.point + Vector3.up * 0.02f,
            Quaternion.Euler(0f, transform.eulerAngles.y, 0f));
        torch.name = "Placed Torch";
        // Also handle accidentally using the collected, inactive scene object as the template.
        foreach (SupplyPickup pickup in torch.GetComponentsInChildren<SupplyPickup>(true))
            pickup.enabled = false;
        torch.SetActive(true);
        Renderer[] renderers = torch.GetComponentsInChildren<Renderer>();
        if (renderers.Length > 0)
        {
            float bottom = float.PositiveInfinity;
            foreach (Renderer renderer in renderers) bottom = Mathf.Min(bottom, renderer.bounds.min.y);
            torch.transform.position += Vector3.up * (hit.point.y + 0.02f - bottom);
        }
        Light[] lights = torch.GetComponentsInChildren<Light>();
        if (lights.Length == 0)
        {
            GameObject glow = new GameObject("Lantern Glow");
            glow.transform.SetParent(torch.transform, false);
            glow.transform.localPosition = Vector3.up * 0.35f;
            Light light = glow.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.65f, 0.3f);
            light.shadows = LightShadows.None;
            lights = new Light[] { light };
        }
        foreach (Light light in lights)
        {
            light.enabled = true;
            light.intensity = 2f;
            light.range = 6f;
        }
        placed.Enqueue(torch);
        while (placed.Count > Mathf.Max(1, maxPlacedTorches)) Destroy(placed.Dequeue());
        nextPlacement = Time.time + 0.5f;
        supplies.ShowMessage("Torch placed. Used " + batteryCost + " battery charge.");
    }
}
