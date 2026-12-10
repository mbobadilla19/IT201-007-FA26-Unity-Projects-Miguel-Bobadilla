using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

// Guide ally: asks for attention, responds to E, then leads along a clear flat route.
[RequireComponent(typeof(BoxCollider))]
[DisallowMultipleComponent]
public sealed class GuideDog : MonoBehaviour
{
    [Header("Player and interaction")]
    [SerializeField] private Transform player;
    [SerializeField, Min(0.1f)] private float interactionDistance = 2.5f;
    [SerializeField, TextArea] private string helpThought = "What is it? Show me.";
    [SerializeField, TextArea] private string arrivalThought = "He found something. I should take a look.";

    [Header("Bark until the player asks for help")]
    [SerializeField] private AudioClip barkClip;
    [SerializeField, Range(0f, 1f)] private float barkVolume = 0.6f;
    [SerializeField, Min(1f)] private float barkInterval = 4f;

    [Header("Route - separate empty objects, in order")]
    [SerializeField] private Transform[] routePoints = new Transform[0];
    [SerializeField, Min(0.01f)] private float moveSpeed = 1.3f;
    [SerializeField, Min(1f)] private float turnSpeed = 240f;
    [SerializeField, Min(0f)] private float pauseAtPoint = 0.6f;
    [SerializeField, Min(1f)] private float waitIfPlayerFartherThan = 6f;
    [SerializeField, Min(0.1f)] private float resumeWhenPlayerWithin = 4f;
    [SerializeField] private UnityEvent onArrived = new UnityEvent();

    [Header("Animator state names")]
    [SerializeField] private Animator characterAnimator;
    [SerializeField] private string idleState = "Idle";
    [SerializeField] private string walkState = "Walk";
    [SerializeField, Min(0.01f)] private float walkAnimationSpeed = 1f;

    private AudioSource barkSource;
    private Camera playerCamera;
    private readonly List<Transform> route = new List<Transform>();
    private bool helping;
    private bool arrived;
    private bool waitingForPlayer;
    private bool inReach;
    private bool warnedAboutAnimation;
    private int routeIndex;
    private int lastState;
    private float nextBarkTime;
    private float waitRemaining;

    private void Reset()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        box.isTrigger = false;
        box.center = new Vector3(0f, 0.4f, 0f);
        box.size = new Vector3(0.6f, 0.8f, 1f);
#if UNITY_EDITOR
        barkClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(
            "Assets/_ThirdParty/Audio/GuideDog/DogBark.wav");
#endif
    }

    private void Start()
    {
        playerCamera = Camera.main;
        if (characterAnimator == null) characterAnimator = GetComponentInChildren<Animator>();
        if (characterAnimator != null) characterAnimator.applyRootMotion = false;
        barkSource = gameObject.AddComponent<AudioSource>();
        barkSource.playOnAwake = false;
        barkSource.spatialBlend = 1f;
        barkSource.minDistance = 3f;
        barkSource.maxDistance = 25f;
        barkSource.rolloffMode = AudioRolloffMode.Linear;
        barkSource.dopplerLevel = 0f;
        nextBarkTime = Time.time + 1f;
        SetWalking(false);
    }

    private void Update()
    {
        if (playerCamera == null) playerCamera = Camera.main;
        inReach = false;
        if (!helping)
        {
            if (barkClip != null && Time.time >= nextBarkTime)
            {
                barkSource.PlayOneShot(barkClip, barkVolume);
                nextBarkTime = Time.time + Mathf.Max(barkInterval, barkClip.length + 0.5f);
            }
            SetWalking(false);
            inReach = !SubtitleDialogue.InteractionBlocked && playerCamera != null &&
                Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward,
                    out RaycastHit hit, interactionDistance, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<GuideDog>() == this;
            if (inReach && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                AskForHelp();
            return;
        }

        if (arrived) { SetWalking(false); return; }
        Transform playerTarget = player != null ? player : (playerCamera != null ? playerCamera.transform : null);
        if (playerTarget == null) { SetWalking(false); return; }
        Vector3 playerOffset = playerTarget.position - transform.position;
        playerOffset.y = 0f;
        float distance = playerOffset.magnitude;
        if (distance > waitIfPlayerFartherThan) waitingForPlayer = true;
        else if (distance <= Mathf.Min(resumeWhenPlayerWithin, waitIfPlayerFartherThan)) waitingForPlayer = false;
        if (waitingForPlayer || SubtitleDialogue.InteractionBlocked)
        {
            SetWalking(false);
            FaceDirection(playerOffset);
            return;
        }
        if (waitRemaining > 0f)
        {
            waitRemaining -= Time.deltaTime;
            SetWalking(false);
            return;
        }
        while (routeIndex < route.Count && route[routeIndex] == null) routeIndex++;
        if (routeIndex >= route.Count) { Arrive(); return; }
        Vector3 target = route[routeIndex].position;
        target.y = transform.position.y;
        Vector3 direction = target - transform.position;
        if (direction.sqrMagnitude <= 0.01f)
        {
            routeIndex++;
            waitRemaining = pauseAtPoint;
            SetWalking(false);
            if (routeIndex >= route.Count) Arrive();
            return;
        }
        FaceDirection(direction);
        bool facingTarget = Quaternion.Angle(transform.rotation, Quaternion.LookRotation(direction)) < 12f;
        SetWalking(facingTarget);
        if (facingTarget)
            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
    }

    public void AskForHelp()
    {
        if (helping) return;
        route.Clear();
        if (routePoints != null)
            foreach (Transform point in routePoints)
                if (point != null && point != transform && !point.IsChildOf(transform)) route.Add(point);
        if (route.Count == 0)
        {
            Debug.LogWarning("GuideDog needs at least one route point outside its hierarchy.", this);
            return;
        }
        helping = true;
        barkSource.Stop();
        WaypointWalker walker = GetComponent<WaypointWalker>();
        if (walker != null) walker.enabled = false;
        NPCSequence sequence = GetComponent<NPCSequence>();
        if (sequence != null) sequence.enabled = false;
        SubtitleDialogue.FindOrCreate()?.Say("You", helpThought);
    }

    private void Arrive()
    {
        arrived = true;
        SetWalking(false);
        SubtitleDialogue.FindOrCreate()?.Think(arrivalThought);
        onArrived.Invoke();
    }

    private void FaceDirection(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.001f) return;
        transform.rotation = Quaternion.RotateTowards(transform.rotation,
            Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
    }

    private void SetWalking(bool walking)
    {
        if (characterAnimator == null || characterAnimator.runtimeAnimatorController == null) return;
        string state = walking ? walkState : idleState;
        int hash = Animator.StringToHash("Base Layer." + state);
        if (!characterAnimator.HasState(0, hash))
        {
            if (!warnedAboutAnimation)
            {
                Debug.LogWarning("GuideDog needs Animator states named Idle and Walk.", this);
                warnedAboutAnimation = true;
            }
            return;
        }
        characterAnimator.speed = walking ? walkAnimationSpeed : 1f;
        if (lastState == hash) return;
        characterAnimator.CrossFadeInFixedTime(hash, 0.15f, 0);
        lastState = hash;
    }

    private void OnDisable()
    {
        if (barkSource != null) barkSource.Stop();
    }

    private void OnGUI()
    {
        if (inReach && !helping && !SubtitleDialogue.InteractionBlocked)
            GUI.Box(new Rect((Screen.width - 320f) / 2f, Screen.height - 100f, 320f, 36f),
                "E - Hey buddy, can you help me?");
    }
}

