using UnityEngine;

// Put this on a separate empty object, then size its trigger box.
[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
[DisallowMultipleComponent]
public sealed class SequenceTrigger : MonoBehaviour
{
    [Tooltip("Drag PlayerCapsule here. Its child colliders are accepted too.")]
    [SerializeField] private Transform player;
    [SerializeField] private NPCSequence sequence;
    [SerializeField] private bool triggerOnlyOnce = true;
    private bool triggered;

    private void Reset()
    {
        ConfigureTrigger();
    }

    private void Awake()
    {
        ConfigureTrigger();
        if (player == null || sequence == null)
            Debug.LogWarning("Assign Player and Sequence on SequenceTrigger.", this);
    }

    private void ConfigureTrigger()
    {
        GetComponent<BoxCollider>().isTrigger = true;
        Rigidbody body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if ((triggerOnlyOnce && triggered) || player == null || sequence == null)
            return;
        if (other.transform != player && !other.transform.IsChildOf(player))
            return;
        if (sequence.TryPlay()) triggered = true;
    }
}
