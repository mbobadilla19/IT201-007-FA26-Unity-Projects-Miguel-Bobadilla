using UnityEngine;
using UnityEngine.InputSystem;

// Attach to an NPC root with a non-trigger collider on it or one of its children.
public sealed class NPCDialogue : MonoBehaviour
{
    [SerializeField] private string speakerName = "Family member";
    [SerializeField, TextArea] private string[] lines = { "Heading to work? Your keys are on the table.", "Be careful out there tonight." };
    [SerializeField] private AudioClip voiceOverride;
    [SerializeField, Min(0.1f)] private float interactionDistance = 2.5f;
    [SerializeField] private bool speakOnlyOnce;
    private bool spoken;
    private bool inReach;

    private void Update()
    {
        Camera camera = Camera.main;
        inReach = !SubtitleDialogue.InteractionBlocked && (!speakOnlyOnce || !spoken) && camera != null &&
            Physics.Raycast(camera.transform.position, camera.transform.forward, out RaycastHit hit,
                interactionDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
            hit.collider.GetComponentInParent<NPCDialogue>() == this;
        if (!inReach || Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) return;
        SubtitleDialogue dialogue = SubtitleDialogue.FindOrCreate();
        if (dialogue == null || lines == null || lines.Length == 0) return;
        foreach (string line in lines) dialogue.Say(speakerName, line, voiceOverride);
        spoken = true;
        inReach = false;
    }

    private void OnGUI()
    {
        if (inReach && !SubtitleDialogue.InteractionBlocked)
            GUI.Box(new Rect((Screen.width - 320f) / 2f, Screen.height - 100f, 320f, 36f),
                "E - Talk to " + speakerName);
    }
}
