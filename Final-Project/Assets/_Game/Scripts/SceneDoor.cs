using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public sealed class SceneDoor : MonoBehaviour
{
    [SerializeField] private string destinationScene;
    [SerializeField, Min(0.1f)] private float interactionDistance = 2.5f;
    [Header("Optional key requirement")]
    [SerializeField] private bool requireKey;
    [SerializeField] private string requiredKeyId = "HouseKey";
    [SerializeField] private string lockedMessage = "I need my keys first.";

    private bool doorInReach;
    private bool loading;
    private bool unlocked;

    private void Update()
    {
        Camera playerCamera = Camera.main;
        doorInReach = !SubtitleDialogue.InteractionBlocked && !loading && playerCamera != null &&
            Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward,
                out RaycastHit hit, interactionDistance, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore) &&
            hit.collider.GetComponentInParent<SceneDoor>() == this;

        PlayerInventory inventory = playerCamera != null ?
            playerCamera.GetComponent<PlayerInventory>() : null;
        unlocked = !requireKey || (inventory != null && inventory.HasKey(requiredKeyId));

        if (!doorInReach || Keyboard.current == null ||
            !Keyboard.current.eKey.wasPressedThisFrame) return;

        if (!unlocked)
        {
            if (inventory == null) inventory = playerCamera.gameObject.AddComponent<PlayerInventory>();
            inventory.ShowMessage(lockedMessage);
            return;
        }

        if (string.IsNullOrWhiteSpace(destinationScene) ||
            !Application.CanStreamedLevelBeLoaded(destinationScene))
        {
            Debug.LogWarning("Set this door's Destination Scene to a scene enabled in Build Profiles.", this);
            if (inventory != null) inventory.ShowMessage("Destination scene is not set up yet.");
            return;
        }

        loading = true;
        SceneManager.LoadSceneAsync(destinationScene);
    }

    private void OnGUI()
    {
        if (doorInReach && !loading)
            GUI.Box(new Rect((Screen.width - 320f) / 2f, Screen.height - 100f, 320f, 36f),
                unlocked ? "E - Leave" : "E - Check locked door");
    }
}

