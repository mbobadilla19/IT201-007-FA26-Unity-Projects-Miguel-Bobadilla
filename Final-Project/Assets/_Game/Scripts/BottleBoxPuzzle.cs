using UnityEngine;

// Put on the existing movable box. The key must be a separate scene object.
[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
[DisallowMultipleComponent]
public sealed class BottleBoxPuzzle : MonoBehaviour
{
    [SerializeField] private GameObject keyToReveal;
    [SerializeField, Min(0.1f)] private float distanceToReveal = 0.65f;
    [SerializeField, Min(0f)] private float impactImpulse = 12f;
    private Rigidbody body;
    private Vector3 startPosition;
    private bool bottleHit;
    private bool revealed;
    private bool ready;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        if (keyToReveal == null || keyToReveal == gameObject ||
            keyToReveal.transform.IsChildOf(transform))
        {
            Debug.LogWarning("BottleBoxPuzzle: assign the spare key as a separate object outside the box hierarchy.", this);
            return;
        }
        if (body.isKinematic)
        {
            Debug.LogWarning("BottleBoxPuzzle: turn off Is Kinematic so bottle impacts can move the box.", this);
            return;
        }
        if (GetComponent<BoxCollider>().isTrigger)
        {
            Debug.LogWarning("BottleBoxPuzzle: uncheck Is Trigger on the box collider.", this);
            return;
        }
        startPosition = body.position;
        keyToReveal.SetActive(false);
        ready = true;
    }

    public void RegisterBottleHit(Vector3 direction, Vector3 contactPoint)
    {
        if (!ready || revealed || body == null || body.isKinematic) return;
        direction = Vector3.ProjectOnPlane(direction, Vector3.up);
        if (direction.sqrMagnitude < 0.001f) return;
        bottleHit = true;
        // This only supplements the actual bottle/box Rigidbody collision.
        // AddForce moves the box through physics; there is no transform teleport.
        body.AddForceAtPosition(direction.normalized * impactImpulse,
            contactPoint, ForceMode.Impulse);
        body.WakeUp();
    }

    private void Update()
    {
        if (!ready || !bottleHit || revealed) return;
        Vector3 moved = Vector3.ProjectOnPlane(body.position - startPosition, Vector3.up);
        if (moved.sqrMagnitude < distanceToReveal * distanceToReveal) return;
        revealed = true;
        keyToReveal.SetActive(true);
        LightResources supplies = LightResources.FindOrCreate();
        if (supplies != null) supplies.ShowMessage("The bottle knocked the box aside. There's a key underneath!");
    }
}
