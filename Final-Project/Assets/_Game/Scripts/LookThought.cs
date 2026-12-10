using UnityEngine;

// Reusable one-time thought when the player looks at a nearby object.
[DisallowMultipleComponent]
public sealed class LookThought : MonoBehaviour
{
    [SerializeField, TextArea] private string thought = "There's something under this box. Maybe I can push it aside.";
    [SerializeField, Min(0.1f)] private float noticeDistance = 3f;
    [SerializeField, Min(0f)] private float lookDuration = 0.4f;
    private float lookTimer;
    private bool shown;

    private void Update()
    {
        if (shown) return;
        if (SubtitleDialogue.InteractionBlocked) { lookTimer = 0f; return; }
        Camera camera = Camera.main;
        bool looking = camera != null &&
            Physics.Raycast(camera.transform.position, camera.transform.forward,
                out RaycastHit hit, noticeDistance, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore) &&
            hit.collider.GetComponentInParent<LookThought>() == this;
        lookTimer = looking ? lookTimer + Time.deltaTime : 0f;
        if (!looking || lookTimer < lookDuration) return;
        SubtitleDialogue dialogue = SubtitleDialogue.FindOrCreate();
        if (dialogue == null) return;
        dialogue.Think(thought);
        shown = true;
    }
}
