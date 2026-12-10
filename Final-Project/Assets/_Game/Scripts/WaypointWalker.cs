using UnityEngine;

// Use separate route points on a clear, flat floor.
[DisallowMultipleComponent]
public sealed class WaypointWalker : MonoBehaviour
{
    public enum RouteMode { StayPut, WalkOnce, GoAndReturn, BackAndForth }

    [Header("Route")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [Tooltip("Optional. Leave empty to use only A and B.")]
    [SerializeField] private Transform pointC;
    [Tooltip("Optional. Empty points are skipped.")]
    [SerializeField] private Transform pointD;
    [SerializeField] private RouteMode routeMode = RouteMode.BackAndForth;
    [SerializeField] private bool movementEnabled = true;
    [SerializeField, Min(0f)] private float startDelay = 2f;
    [SerializeField, Min(0f)] private float pauseAtEachPoint = 3f;

    [Header("Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 1.2f;
    [SerializeField, Min(0f)] private float turnSpeed = 180f;

    [Header("Animation - use these state names in your controller")]
    [SerializeField] private Animator characterAnimator;
    [SerializeField] private string walkState = "Walk";
    [SerializeField] private string idleState = "Idle";
    [SerializeField, Min(0.01f)] private float walkAnimationSpeed = 1f;
    [SerializeField, Min(0f)] private float animationBlendTime = 0.2f;

    private Transform[] route;
    private int targetIndex = 1;
    private int routeDirection = 1;
    private bool finished;
    private float waitRemaining;
    private int lastAnimationState;
    private bool warnedAboutStates;

    private void Start()
    {
        BuildRoute();
        waitRemaining = startDelay;
        if (characterAnimator == null)
            characterAnimator = GetComponentInChildren<Animator>();
        if (characterAnimator != null)
            characterAnimator.applyRootMotion = false;
        SetWalking(false);
    }

    private void Update()
    {
        if (!movementEnabled || finished || routeMode == RouteMode.StayPut ||
            pointA == null || pointB == null || moveSpeed <= 0f)
        {
            SetWalking(false);
            return;
        }

        if (waitRemaining > 0f)
        {
            waitRemaining -= Time.deltaTime;
            SetWalking(false);
            return;
        }

        if (route == null || route.Length < 2 || route[targetIndex] == null)
        {
            SetWalking(false);
            return;
        }
        Vector3 target = route[targetIndex].position;
        target.y = transform.position.y;
        Vector3 direction = target - transform.position;

        if (direction.sqrMagnitude <= 0.0025f)
        {
            bool atLastPoint = targetIndex == route.Length - 1;
            bool backAtStart = targetIndex == 0 && routeDirection < 0;
            if ((routeMode == RouteMode.WalkOnce && atLastPoint) ||
                (routeMode == RouteMode.GoAndReturn && backAtStart))
            {
                finished = true;
            }
            else
            {
                if (atLastPoint)
                    routeDirection = -1;
                else if (backAtStart)
                    routeDirection = 1;
                targetIndex += routeDirection;
            }

            waitRemaining = pauseAtEachPoint;
            SetWalking(false);
            return;
        }

        Quaternion facing = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, facing, turnSpeed * Time.deltaTime);
        bool facingTarget = Quaternion.Angle(transform.rotation, facing) < 10f;
        SetWalking(facingTarget);
        if (facingTarget)
            transform.position = Vector3.MoveTowards(
                transform.position, target, moveSpeed * Time.deltaTime);
    }

    private void BuildRoute()
    {
        // A is the return point; start toward B from the character's placed position.
        var points = new System.Collections.Generic.List<Transform>();
        if (pointA != null) points.Add(pointA);
        if (pointB != null) points.Add(pointB);
        if (pointC != null) points.Add(pointC);
        if (pointD != null) points.Add(pointD);
        route = points.ToArray();
    }

    private void SetWalking(bool walking)
    {
        if (characterAnimator == null || characterAnimator.runtimeAnimatorController == null)
            return;

        string stateName = walking ? walkState : idleState;
        if (string.IsNullOrWhiteSpace(stateName))
            return;
        int stateHash = Animator.StringToHash("Base Layer." + stateName);
        if (!characterAnimator.HasState(0, stateHash))
        {
            if (!warnedAboutStates)
            {
                Debug.LogWarning("WaypointWalker needs Walk and Idle states in the Animator. " +
                    "Match their names to the script's Walk State and Idle State fields.", this);
                warnedAboutStates = true;
            }
            return;
        }

        characterAnimator.speed = walking ? walkAnimationSpeed : 1f;
        if (lastAnimationState != stateHash)
        {
            characterAnimator.CrossFadeInFixedTime(stateHash, animationBlendTime, 0);
            lastAnimationState = stateHash;
        }
    }

    // Can also be called from a Unity event to restart a completed route.
    public void RestartRoute()
    {
        targetIndex = 1;
        routeDirection = 1;
        finished = false;
        BuildRoute();
        waitRemaining = startDelay;
        movementEnabled = true;
    }
}

