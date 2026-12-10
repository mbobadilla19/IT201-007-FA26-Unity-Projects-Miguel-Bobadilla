using System;
using System.Collections;
using UnityEngine;

// A small sequence of reusable actions. Uses Animator state names, not clip filenames.
[DisallowMultipleComponent]
public sealed class NPCSequence : MonoBehaviour
{
    public enum ActionType { Animation, MoveTo, Wait, SetObjectActive, TeleportTo }

    [Serializable]
    public sealed class Step
    {
        public string description;
        public ActionType action;
        [Tooltip("Animator state name, e.g. Idle, Walk, Run, Talk or Listen. Empty keeps the current animation.")]
        public string animationState;
        [Min(0.01f)] public float animationSpeed = 1f;
        [Tooltip("Seconds for Animation or Wait steps.")]
        [Min(0f)] public float duration = 2f;
        [Tooltip("MoveTo or TeleportTo destination. Keep outside the character's hierarchy.")]
        public Transform destination;
        [Min(0.01f)] public float moveSpeed = 1.2f;
        [Min(1f)] public float turnSpeed = 360f;
        [Tooltip("Optional sound played when this step begins.")]
        public AudioClip sound;
        [Range(0f, 1f)] public float soundVolume = 0.7f;
        public GameObject objectToToggle;
        public bool makeActive = true;
    }

    [SerializeField] private Animator characterAnimator;
    [SerializeField] private AudioSource soundSource;
    [Tooltip("0 = consistent scare volume; 1 = positional sound that fades with distance. Used for automatically created sources.")]
    [SerializeField, Range(0f, 1f)] private float soundSpatialBlend = 0f;
    [SerializeField] private bool playOnStart;
    [SerializeField] private bool playOnlyOnce = true;
    [SerializeField, Min(0f)] private float startDelay;
    [SerializeField, Min(0f)] private float blendTime = 0.2f;
    [Tooltip("Played after the last step. Leave empty to keep the last animation.")]
    [SerializeField] private string finalAnimationState = "Idle";
    [SerializeField] private Step[] steps = new Step[0];

    public bool IsPlaying { get; private set; }
    private bool hasPlayed;

    private void Awake()
    {
        if (characterAnimator == null)
            characterAnimator = GetComponentInChildren<Animator>();
        if (characterAnimator != null)
            characterAnimator.applyRootMotion = false;
    }

    private void Start()
    {
        if (playOnStart) Play();
    }

    // Also usable from UnityEvents, such as a button or another interaction.
    public void Play()
    {
        TryPlay();
    }

    public bool TryPlay()
    {
        if (!isActiveAndEnabled || IsPlaying || (playOnlyOnce && hasPlayed))
            return false;
        if (steps == null || steps.Length == 0)
        {
            Debug.LogWarning("NPCSequence has no steps assigned.", this);
            return false;
        }
        IsPlaying = true;
        hasPlayed = true;
        // Only one component should control this character's position and animation.
        WaypointWalker walker = GetComponent<WaypointWalker>();
        if (walker != null) walker.enabled = false;
        StartCoroutine(Run());
        return true;
    }

    private IEnumerator Run()
    {
        if (startDelay > 0f) yield return new WaitForSeconds(startDelay);
        foreach (Step step in steps)
        {
            if (step == null) continue;
            PlayAnimation(step.animationState, step.animationSpeed);
            PlaySound(step.sound, step.soundVolume);
            switch (step.action)
            {
                case ActionType.MoveTo:
                    if (step.destination == null)
                        Debug.LogWarning("NPCSequence MoveTo step needs a destination.", this);
                    else if (step.destination == transform || step.destination.IsChildOf(transform))
                        Debug.LogWarning("Move the sequence destination outside the NPC hierarchy.", this);
                    else
                        yield return MoveTo(step);
                    break;
                case ActionType.TeleportTo:
                    if (step.destination != null && step.destination != transform &&
                        !step.destination.IsChildOf(transform))
                        transform.SetPositionAndRotation(step.destination.position, step.destination.rotation);
                    else
                        Debug.LogWarning("TeleportTo needs a destination outside the NPC hierarchy.", this);
                    break;
                case ActionType.SetObjectActive:
                    if (step.objectToToggle != null)
                        step.objectToToggle.SetActive(step.makeActive);
                    break;
                default:
                    if (step.duration > 0f) yield return new WaitForSeconds(step.duration);
                    break;
            }
        }
        PlayAnimation(finalAnimationState, 1f);
        IsPlaying = false;
    }

    private IEnumerator MoveTo(Step step)
    {
        // Direct movement for clear, flat routes. This does not navigate around obstacles.
        while (step.destination != null)
        {
            Vector3 target = step.destination.position;
            target.y = transform.position.y;
            Vector3 direction = target - transform.position;
            if (direction.sqrMagnitude <= 0.0025f) yield break;
            Quaternion facing = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing,
                Mathf.Max(1f, step.turnSpeed) * Time.deltaTime);
            if (Quaternion.Angle(transform.rotation, facing) < 10f)
                transform.position = Vector3.MoveTowards(transform.position, target,
                    Mathf.Max(0.01f, step.moveSpeed) * Time.deltaTime);
            yield return null;
        }
    }

    private void PlayAnimation(string stateName, float speed)
    {
        if (string.IsNullOrWhiteSpace(stateName) || characterAnimator == null ||
            characterAnimator.runtimeAnimatorController == null) return;
        string fullName = stateName.Contains(".") ? stateName : "Base Layer." + stateName;
        int stateHash = Animator.StringToHash(fullName);
        if (!characterAnimator.HasState(0, stateHash))
        {
            Debug.LogWarning("NPCSequence cannot find Animator state: " + fullName, this);
            return;
        }
        characterAnimator.speed = Mathf.Max(0.01f, speed);
        characterAnimator.CrossFadeInFixedTime(stateHash, blendTime, 0);
    }

    private void PlaySound(AudioClip clip, float volume)
    {
        if (clip == null) return;
        if (soundSource == null)
        {
            soundSource = gameObject.AddComponent<AudioSource>();
            soundSource.playOnAwake = false;
            soundSource.spatialBlend = soundSpatialBlend;
            soundSource.dopplerLevel = 0f;
            soundSource.minDistance = 1f;
            soundSource.maxDistance = 20f;
        }
        soundSource.PlayOneShot(clip, volume);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        IsPlaying = false;
    }
}


