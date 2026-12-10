using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider))]
[DisallowMultipleComponent]
public sealed class SupplyPickup : MonoBehaviour
{
    public enum SupplyType { Battery, Flashlight, Bottle, Torch }
    [SerializeField] private SupplyType itemType = SupplyType.Battery;
    [SerializeField, Min(1)] private int batteryCharges = 3;
    [SerializeField, Min(1)] private int bottleCount = 1;
    [SerializeField, Min(0.1f)] private float interactionDistance = 2.5f;
    [SerializeField, TextArea] private string pickupThought;
    private bool inReach;
    private bool collected;

    private void Reset()
    {
        // Include child model bounds so this also works on prefab roots without a mesh.
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        Bounds bounds = new Bounds();
        bool first = true;
        foreach (Renderer renderer in renderers)
        {
            Bounds world = renderer.bounds;
            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = world.center + Vector3.Scale(world.extents,
                    new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                Vector3 local = transform.InverseTransformPoint(corner);
                if (first) { bounds = new Bounds(local, Vector3.zero); first = false; }
                else bounds.Encapsulate(local);
            }
        }
        BoxCollider box = GetComponent<BoxCollider>();
        box.isTrigger = false;
        if (!first)
        {
            box.center = bounds.center;
            box.size = Vector3.Max(bounds.size, Vector3.one * 0.02f);
        }
    }

    private void Update()
    {
        Camera camera = Camera.main;
        inReach = !collected && !SubtitleDialogue.InteractionBlocked && camera != null &&
            Physics.Raycast(camera.transform.position, camera.transform.forward,
                out RaycastHit hit, interactionDistance, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<SupplyPickup>() == this;
        if (!inReach || Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) return;
        LightResources supplies = LightResources.FindOrCreate();
        if (supplies == null) return;
        if (itemType == SupplyType.Battery) supplies.AddCharges(batteryCharges);
        else if (itemType == SupplyType.Flashlight) supplies.CollectFlashlight();
        else if (itemType == SupplyType.Bottle)
        {
            FixedDistanceSpawner thrower = camera.GetComponent<FixedDistanceSpawner>();
            if (thrower == null || !thrower.enabled)
            {
                supplies.ShowMessage("Add and enable Fixed Distance Spawner on MainCamera first.");
                return;
            }
            thrower.AddBottles(bottleCount);
            supplies.ShowMessage("Picked up " + bottleCount + " bottle(s). Left click to throw.");
        }
        else if (itemType == SupplyType.Torch)
        {
            RaycastSpawner placer = camera.GetComponent<RaycastSpawner>();
            if (placer == null || !placer.enabled)
            {
                supplies.ShowMessage("Add and enable Raycast Spawner on MainCamera first.");
                return;
            }
            placer.CollectTorch();
            supplies.ShowMessage("Lantern collected. Right click the floor to place it. Costs 1 battery.");
        }
        if (!string.IsNullOrWhiteSpace(pickupThought))
            SubtitleDialogue.FindOrCreate()?.Think(pickupThought);
        collected = true;
        gameObject.SetActive(false);
    }

    private void OnGUI()
    {
        if (inReach && !collected && !SubtitleDialogue.InteractionBlocked)
            GUI.Box(new Rect((Screen.width - 320f) / 2f, Screen.height - 100f, 320f, 36f),
                itemType == SupplyType.Battery ? "E - Collect batteries" :
                itemType == SupplyType.Flashlight ? "E - Pick up flashlight" :
                itemType == SupplyType.Bottle ? "E - Pick up bottle" : "E - Pick up lantern");
    }
}
