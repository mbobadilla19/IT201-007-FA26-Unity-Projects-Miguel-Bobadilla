using UnityEngine;

// Reactive stalking: waits until noticed, then starts an action when the player looks away.
[DisallowMultipleComponent]
public sealed class StalkerWatcher : MonoBehaviour
{
    public enum Activation { AfterPlayerLooksAway, WhenPlayerSeesMe, WhenPlayerGetsClose }

    [SerializeField] private Camera playerCamera;
    [Tooltip("Optional head/chest marker. If empty, uses 1.4 metres above this object's origin.")]
    [SerializeField] private Transform visibilityPoint;
    [SerializeField] private NPCSequence sequence;
    [SerializeField] private Activation activation = Activation.AfterPlayerLooksAway;
    [SerializeField, Min(0.1f)] private float activationRange = 15f;
    [SerializeField, Min(0f)] private float noticeTime = 0.4f;
    [SerializeField, Min(0f)] private float lookAwayDelay = 0.75f;
    [Tooltip("Walls and scenery that block sight. Ignore Raycast is excluded by default.")]
    [SerializeField] private LayerMask sightLayers = Physics.DefaultRaycastLayers;
    [SerializeField] private bool facePlayer = true;
    [SerializeField, Min(0f)] private float turnSpeed = 90f;

    private float seenTimer;
    private float hiddenTimer;
    private bool noticed;
    private bool activated;

    private void Start()
    {
        if (playerCamera == null) playerCamera = Camera.main;

        if (sequence == null)
            Debug.LogWarning("Assign an NPC Sequence on StalkerWatcher.", this);
    }

    private void Update()
    {
        if (sequence != null && sequence.IsPlaying) return;
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
            if (playerCamera == null) return;
        }

        Vector3 point = visibilityPoint != null ? visibilityPoint.position :
            transform.position + Vector3.up * 1.4f;
        bool closeEnough = Vector3.Distance(playerCamera.transform.position, point) <= activationRange;


        if (facePlayer && closeEnough)
        {
            Vector3 direction = playerCamera.transform.position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation,
                    Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
        }

        // Facing works without an assigned sequence, and resumes after a sequence finishes.
        if (activated || sequence == null) return;
        bool visible = closeEnough && IsVisible(point);

        if (visible)
        {
            seenTimer += Time.deltaTime;
            hiddenTimer = 0f;
            if (seenTimer >= noticeTime) noticed = true;
        }
        else
        {
            seenTimer = 0f;
            // Leaving the area should not trigger a distant scare.
            hiddenTimer = closeEnough ? hiddenTimer + Time.deltaTime : 0f;
        }

        bool shouldActivate = activation == Activation.WhenPlayerGetsClose ? closeEnough :
            activation == Activation.WhenPlayerSeesMe ? visible && noticed :
            noticed && closeEnough && !visible && hiddenTimer >= lookAwayDelay;
        if (shouldActivate && sequence.TryPlay()) activated = true;
    }

    private bool IsVisible(Vector3 point)
    {
        Vector3 viewport = playerCamera.WorldToViewportPoint(point);
        if (viewport.z < playerCamera.nearClipPlane || viewport.z > playerCamera.farClipPlane ||
            viewport.x < 0f || viewport.x > 1f || viewport.y < 0f || viewport.y > 1f)
            return false;

        Vector3 origin = playerCamera.transform.position;
        Vector3 direction = point - origin;
        // Sort hits so the player's own colliders do not block the visibility test.
        RaycastHit[] hits = Physics.RaycastAll(origin, direction.normalized, direction.magnitude,
            sightLayers, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.GetComponentInParent<CharacterController>() != null) continue;
            if (hit.transform == transform || hit.transform.IsChildOf(transform)) return true;
            return false;
        }
        return true;
    }
}

