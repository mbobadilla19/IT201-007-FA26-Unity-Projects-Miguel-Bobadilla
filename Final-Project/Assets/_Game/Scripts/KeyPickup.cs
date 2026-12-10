using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider))]
[DisallowMultipleComponent]
public sealed class KeyPickup : MonoBehaviour
{
    [SerializeField] private string keyId = "HouseKey";
    [SerializeField] private string displayName = "house keys";
    [Tooltip("Optional thought after collecting this key. Empty uses a default pickup message.")]
    [SerializeField, TextArea] private string pickupThought;
    [SerializeField, Min(0.1f)] private float interactionDistance = 2.5f;
    private bool inReach;
    private bool collected;

    private void Reset()
    {
        // Fit the interaction collider to the visible key, including child meshes.
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        Bounds localBounds = new Bounds(Vector3.zero, Vector3.zero);
        bool first = true;
        foreach (Renderer renderer in renderers)
        {
            Bounds bounds = renderer.bounds;
            for (int corner = 0; corner < 8; corner++)
            {
                Vector3 worldCorner = bounds.center + Vector3.Scale(bounds.extents,
                    new Vector3((corner & 1) == 0 ? -1 : 1,
                        (corner & 2) == 0 ? -1 : 1, (corner & 4) == 0 ? -1 : 1));
                Vector3 localCorner = transform.InverseTransformPoint(worldCorner);
                if (first) { localBounds = new Bounds(localCorner, Vector3.zero); first = false; }
                else localBounds.Encapsulate(localCorner);
            }
        }
        BoxCollider box = GetComponent<BoxCollider>();
        box.isTrigger = false;
        if (!first)
        {
            box.center = localBounds.center;
            box.size = Vector3.Max(localBounds.size, Vector3.one * 0.02f);
        }
    }

    private void Update()
    {
        Camera camera = Camera.main;
        inReach = !SubtitleDialogue.InteractionBlocked && !collected && camera != null &&
            Physics.Raycast(camera.transform.position, camera.transform.forward,
                out RaycastHit hit, interactionDistance, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore) &&
            hit.collider.GetComponentInParent<KeyPickup>() == this;
        if (!inReach || Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) return;

        PlayerInventory inventory = camera.GetComponent<PlayerInventory>();
        if (inventory == null) inventory = camera.gameObject.AddComponent<PlayerInventory>();
        inventory.AddKey(keyId);
        SubtitleDialogue dialogue = SubtitleDialogue.FindOrCreate();
        string thought = string.IsNullOrWhiteSpace(pickupThought) ?
            (keyId == "HouseKey" ? "Alright. Got my keys. Time to go." : "Picked up " + displayName + ".") : pickupThought;
        if (dialogue != null) dialogue.Think(thought);
        else inventory.ShowMessage("Picked up " + displayName + ".");
        collected = true;
        gameObject.SetActive(false);
    }

    private void OnGUI()
    {
        if (inReach && !collected)
            GUI.Box(new Rect((Screen.width - 320f) / 2f, Screen.height - 100f, 320f, 36f),
                "E - Pick up " + displayName);
    }
}


