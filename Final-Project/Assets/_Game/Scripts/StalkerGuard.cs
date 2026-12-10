using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

// Spots the player, pursues over a baked NavMesh, and stops when sight is blocked.
[RequireComponent(typeof(NavMeshAgent))]
[DisallowMultipleComponent]
public sealed class StalkerGuard : MonoBehaviour
{
    [Header("Player and sight")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform eyePoint;
    [SerializeField, Min(0.1f)] private float sightRange = 12f;
    [SerializeField, Range(10f, 180f)] private float viewAngle = 80f;
    [SerializeField] private LayerMask sightLayers = Physics.DefaultRaycastLayers;
    [SerializeField, Min(0f)] private float arrivalGraceTime = 6f;

    [Header("Chase")]
    [SerializeField, Min(0.1f)] private float chaseSpeed = 3.5f;
    [SerializeField, Min(0.2f)] private float catchDistance = 1.1f;
    [SerializeField, Min(0.05f)] private float repathInterval = 0.2f;
    [SerializeField] private AudioClip alertSound;
    [SerializeField, Range(0f, 1f)] private float alertVolume = 0.6f;
    [SerializeField, Min(0f)] private float alertCooldown = 3f;

    [Header("Chase music - plays only during pursuit")]
    [SerializeField] private AudioClip chaseMusic;
    [SerializeField, Range(0f, 1f)] private float chaseMusicVolume = 0.5f;

    [Header("Idle scanning")]
    [SerializeField] private bool scanFullCircle = true;
    [SerializeField, Min(1f)] private float fullCircleSeconds = 12f;
    [SerializeField] private bool scanSideToSide = true;
    [SerializeField, Range(0f, 90f)] private float scanHalfAngle = 45f;
    [SerializeField, Min(1f)] private float scanCycleSeconds = 8f;

    [Header("Animation state names")]
    [SerializeField] private Animator characterAnimator;
    [SerializeField] private string idleState = "Idle";
    [SerializeField] private string chaseState = "Run";

    [Header("Caught")]
    [SerializeField] private AudioClip caughtSound;
    [SerializeField, Range(0f, 1f)] private float caughtVolume = 0.6f;
    [SerializeField, Min(0.5f)] private float restartDelay = 2.5f;

    private NavMeshAgent agent;
    private AudioSource soundSource;
    private AudioSource chaseMusicSource;
    private Quaternion initialRotation;
    private float startedAt;
    private float nextRepath;
    private float nextAlert;
    private float stunnedUntil;
    private bool chasing;
    private bool caught;
    private bool warnedAboutNavMesh;
    private bool warnedAboutAnimation;
    private int lastAnimation;
    private GUIStyle labelStyle;

    private void Reset()
    {
#if UNITY_EDITOR
        caughtSound = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(
            "Assets/_ThirdParty/Audio/HallwayScare/HallwayScare_Normalized.wav");
        alertSound = caughtSound;
        chaseMusic = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(
            "Assets/_Game/Sounds/Music/leberch-tension-580087.mp3");
#endif
    }

    private void Start()
    {
        initialRotation = transform.rotation;
        startedAt = Time.time;
        // The agent navigates; a collider makes physical bottle hits register.
        bool hasSolidCollider = false;
        foreach (Collider shape in GetComponentsInChildren<Collider>())
            if (shape.enabled && !shape.isTrigger) hasSolidCollider = true;
        if (!hasSolidCollider)
        {
            CapsuleCollider body = gameObject.AddComponent<CapsuleCollider>();
            body.center = Vector3.up * 0.9f;
            body.height = 1.8f;
            body.radius = 0.3f;
        }
        if (player == null)
        {
            GameObject found = GameObject.FindGameObjectWithTag("Player");
            if (found != null) player = found.transform;
        }
        StalkerWatcher watcher = GetComponent<StalkerWatcher>();
        if (watcher != null) watcher.enabled = false;
        NPCSequence sequence = GetComponent<NPCSequence>();
        if (sequence != null) sequence.enabled = false;
        WaypointWalker walker = GetComponent<WaypointWalker>();
        if (walker != null) walker.enabled = false;
        agent = GetComponent<NavMeshAgent>();
        if (agent == null) agent = gameObject.AddComponent<NavMeshAgent>();
        agent.speed = chaseSpeed;
        agent.acceleration = 12f;
        agent.angularSpeed = 360f;
        agent.stoppingDistance = catchDistance * 0.7f;
        agent.updateRotation = true;
        if (characterAnimator == null) characterAnimator = GetComponentInChildren<Animator>();
        if (characterAnimator != null) characterAnimator.applyRootMotion = false;
        soundSource = gameObject.AddComponent<AudioSource>();
        soundSource.playOnAwake = false;
        soundSource.spatialBlend = 0f;
        if (alertSound == null) alertSound = caughtSound;
        if (chaseMusic == null) chaseMusic = Resources.Load<AudioClip>("ChaseMusic/Tension");
        chaseMusicSource = gameObject.AddComponent<AudioSource>();
        chaseMusicSource.playOnAwake = false;
        chaseMusicSource.loop = true;
        chaseMusicSource.spatialBlend = 0f;
        chaseMusicSource.volume = chaseMusicVolume;
        chaseMusicSource.clip = chaseMusic;
        StopPursuit();
    }

    private void Update()
    {
        if (caught || player == null || Time.time < stunnedUntil) return;
        float elapsed = Time.time - startedAt;
        if (!chasing && scanFullCircle)
        {
            transform.Rotate(0f, 360f / Mathf.Max(1f, fullCircleSeconds) * Time.deltaTime, 0f, Space.World);
        }
        else if (!chasing && scanSideToSide)
        {
            float yaw = Mathf.Sin(elapsed * Mathf.PI * 2f / Mathf.Max(1f, scanCycleSeconds)) * scanHalfAngle;
            transform.rotation = initialRotation * Quaternion.Euler(0f, yaw, 0f);
        }
        if (elapsed < arrivalGraceTime) return;

        Vector3 origin = eyePoint != null ? eyePoint.position : transform.position + Vector3.up * 1.5f;
        Vector3 chest = player.position + Vector3.up * 0.9f;
        Vector3 head = player.position + Vector3.up * 1.5f;
        Vector3 direction = chest - origin;
        Vector3 horizontal = Vector3.ProjectOnPlane(direction, Vector3.up);
        // Once pursuing, leaving the initial view cone/range will not cancel pursuit; cover will.
        bool detectable = chasing || (direction.magnitude <= sightRange &&
            (horizontal.sqrMagnitude < 0.001f || Vector3.Angle(transform.forward, horizontal) <= viewAngle * 0.5f));
        bool visible = detectable && (ClearSight(origin, chest) || ClearSight(origin, head));
        if (!visible)
        {
            if (chasing) StopPursuit();
            return;
        }

        if (!chasing)
        {
            chasing = true;
            nextRepath = 0f;
            if (chaseMusicSource != null && chaseMusic != null)
            {
                chaseMusicSource.volume = chaseMusicVolume;
                chaseMusicSource.Play();
            }
            if (Time.time >= nextAlert && alertSound != null)
            {
                soundSource.PlayOneShot(alertSound, alertVolume);
                nextAlert = Time.time + alertCooldown;
            }
        }

        Vector3 toPlayer = player.position - transform.position;
        if (Mathf.Abs(toPlayer.y) < 1.5f && Vector3.ProjectOnPlane(toPlayer, Vector3.up).magnitude <= catchDistance)
        {
            StartCoroutine(Caught());
            return;
        }
        if (!agent.enabled || !agent.isOnNavMesh)
        {
            if (!warnedAboutNavMesh)
            {
                Debug.LogWarning("Bake a NavMesh Surface and place the stalker on its blue walkable area.", this);
                warnedAboutNavMesh = true;
            }
            SetAnimation(idleState);
            return;
        }
        agent.isStopped = false;
        agent.speed = chaseSpeed;
        if (Time.time >= nextRepath)
        {
            if (NavMesh.SamplePosition(player.position, out NavMeshHit destination, 1f, agent.areaMask))
                agent.SetDestination(destination.position);
            nextRepath = Time.time + repathInterval;
        }
        SetAnimation(agent.velocity.sqrMagnitude > 0.04f ? chaseState : idleState);
    }

    public void Stun(float seconds)
    {
        if (caught) return;
        stunnedUntil = Mathf.Max(stunnedUntil, Time.time + Mathf.Max(0.1f, seconds));
        StopPursuit();
    }

    private void StopPursuit()
    {
        if (chasing) initialRotation = transform.rotation;
        chasing = false;
        if (chaseMusicSource != null) chaseMusicSource.Stop();
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
        SetAnimation(idleState);
    }

    private bool ClearSight(Vector3 origin, Vector3 target)
    {
        Vector3 direction = target - origin;
        foreach (RaycastHit hit in Physics.RaycastAll(origin, direction.normalized, direction.magnitude,
            sightLayers, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
            if (hit.transform == player || hit.transform.IsChildOf(player)) continue;
            return false;
        }
        return true;
    }

    private void SetAnimation(string state)
    {
        if (characterAnimator == null || characterAnimator.runtimeAnimatorController == null || string.IsNullOrWhiteSpace(state)) return;
        int hash = Animator.StringToHash("Base Layer." + state);
        if (!characterAnimator.HasState(0, hash))
        {
            if (!warnedAboutAnimation)
            {
                Debug.LogWarning("StalkerGuard needs Idle and Run states in its Animator controller.", this);
                warnedAboutAnimation = true;
            }
            return;
        }
        characterAnimator.speed = 1f;
        if (lastAnimation == hash) return;
        characterAnimator.CrossFadeInFixedTime(hash, 0.15f, 0);
        lastAnimation = hash;
    }

    private IEnumerator Caught()
    {
        caught = true;
        StopPursuit();
        foreach (MonoBehaviour behaviour in player.GetComponents<MonoBehaviour>())
            if (behaviour.GetType().Name == "FirstPersonController") behaviour.enabled = false;
        if (caughtSound != null) soundSource.PlayOneShot(caughtSound, caughtVolume);
        yield return new WaitForSecondsRealtime(restartDelay);
        Scene scene = SceneManager.GetActiveScene();
        if (Application.CanStreamedLevelBeLoaded(scene.path)) SceneManager.LoadSceneAsync(scene.path);
        else Debug.LogError("Enable this office scene in Build Profiles so it can restart.", this);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        StopPursuit();
        if (soundSource != null) soundSource.Stop();
    }

    private void OnGUI()
    {
        if (caught)
            GUI.Box(new Rect((Screen.width - 440f) / 2f, (Screen.height - 90f) / 2f, 440f, 90f),
                "He caught you.\nRestarting the office...");
        else if (Time.time < stunnedUntil)
            GUI.Box(new Rect((Screen.width - 320f) / 2f, 65f, 320f, 35f), "Stalker stunned. Run!");
        else if (chasing)
        {
            if (labelStyle == null)
                labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, alignment = TextAnchor.MiddleCenter };
            Rect area = new Rect(20f, 65f, Screen.width - 40f, 45f);
            labelStyle.normal.textColor = Color.black;
            GUI.Label(new Rect(area.x + 2f, area.y + 2f, area.width, area.height), "Run! Break his line of sight!", labelStyle);
            labelStyle.normal.textColor = new Color(1f, 0.65f, 0.5f);
            GUI.Label(area, "Run! Break his line of sight!", labelStyle);
        }
    }
}
