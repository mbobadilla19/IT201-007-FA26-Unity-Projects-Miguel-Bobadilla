using UnityEngine;

// Attach to the same object as the player's CharacterController.
[RequireComponent(typeof(CharacterController))]
[DisallowMultipleComponent]
public sealed class PlayerPhysicsPush : MonoBehaviour
{
    [SerializeField] private LayerMask pushLayers = Physics.DefaultRaycastLayers;
    [SerializeField, Min(0f)] private float pushForce = 50f;
    [SerializeField, Min(0.1f)] private float maxPushSpeed = 2f;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;
        if (body == null || body.isKinematic ||
            (pushLayers.value & (1 << body.gameObject.layer)) == 0) return;

        // Ignore floor/top contacts, rather than rejecting the player's grounded gravity motion.
        if (Mathf.Abs(hit.normal.y) > 0.5f) return;
        Vector3 direction = Vector3.ProjectOnPlane(hit.moveDirection, Vector3.up);
        if (direction.sqrMagnitude < 0.001f) return;
        direction.Normalize();
        if (Vector3.Dot(body.linearVelocity, direction) >= maxPushSpeed) return;

        // Time-scaled impulse keeps push strength consistent across rendering frame rates.
        body.AddForce(direction * pushForce * Time.deltaTime, ForceMode.Impulse);
    }
}
