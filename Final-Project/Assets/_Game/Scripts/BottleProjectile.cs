using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public sealed class BottleProjectile : MonoBehaviour
{
    private float stunSeconds = 3f;
    private bool impacted;

    public void Launch(Transform owner, Vector3 velocity, float stunDuration)
    {
        stunSeconds = stunDuration;
        Collider[] colliders = GetComponentsInChildren<Collider>();
        if (colliders.Length == 0)
        {
            CapsuleCollider shape = gameObject.AddComponent<CapsuleCollider>();
            shape.center = new Vector3(0f, 0.07f, 0f);
            shape.radius = 0.14f;
            shape.height = 0.6f;
            colliders = new Collider[] { shape };
        }
        if (owner != null)
            foreach (Collider own in owner.GetComponentsInChildren<Collider>())
                foreach (Collider bottle in colliders) Physics.IgnoreCollision(own, bottle);
        Rigidbody body = GetComponent<Rigidbody>();
        body.isKinematic = false;
        body.useGravity = true;
        body.mass = 0.4f;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.linearVelocity = velocity;
        Destroy(gameObject, 8f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (impacted) return;
        impacted = true;
        BottleBoxPuzzle puzzle = collision.collider.GetComponentInParent<BottleBoxPuzzle>();
        if (puzzle != null && collision.contactCount > 0)
            puzzle.RegisterBottleHit(-collision.GetContact(0).normal, collision.GetContact(0).point);
        StalkerGuard guard = collision.collider.GetComponentInParent<StalkerGuard>();
        if (guard != null)
        {
            guard.Stun(stunSeconds);
            LightResources supplies = LightResources.FindOrCreate();
            if (supplies != null) supplies.ShowMessage("He's stunned! Get away!");
        }
        Destroy(gameObject);
    }
}
