using System.Collections;
using UnityEngine;

// Put this on a separate trigger volume in the bathroom aisle.
[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
[DisallowMultipleComponent]
public sealed class BathroomScare : MonoBehaviour
{
    [Header("Scene references")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform figure;
    [Tooltip("Separate empty object in front of the stall, outside the figure hierarchy.")]
    [SerializeField] private Transform lungeEnd;

    [Header("Sudden appearance")]
    [SerializeField, Min(0.05f)] private float lungeSeconds = 0.3f;
    [SerializeField] private AudioClip scareSound;
    [SerializeField, Range(0f, 1f)] private float scareVolume = 0.7f;
    [SerializeField, Range(0.5f, 1.5f)] private float scarePitch = 0.8f;
    [SerializeField, Min(0f)] private float delayBeforeSpeech = 0.8f;

    [Header("Automatic dialogue after the scare")]
    [SerializeField] private string speakerName = "Stranger";
    [SerializeField, TextArea] private string[] lines =
    {
        "You shouldn't have come in here...",
        "He's already waiting for you."
    };
    [Tooltip("Short vocal sample for subtitle sounds, not a recording of the written words.")]
    [SerializeField] private AudioClip voiceOverride;
    [SerializeField] private bool disappearAfterDialogue;

    private bool triggered;
    private AudioSource soundSource;

    private void Reset()
    {
        ConfigureTrigger();
#if UNITY_EDITOR
        scareSound = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(
            "Assets/_Game/Sounds/NPCTalk/demon_4.ogg");
        voiceOverride = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(
            "Assets/_Game/Sounds/NPCTalk/whisper_2.ogg");
#endif
    }

    private void Awake()
    {
        ConfigureTrigger();
        if (player == null)
        {
            GameObject found = GameObject.FindGameObjectWithTag("Player");
            if (found != null) player = found.transform;
        }
        soundSource = gameObject.AddComponent<AudioSource>();
        soundSource.playOnAwake = false;
        soundSource.spatialBlend = 0f;
        soundSource.pitch = scarePitch;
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
        if (triggered || player == null) return;
        if (other.transform != player && !other.transform.IsChildOf(player)) return;
        if (figure == null || lungeEnd == null || figure == transform ||
            figure.IsChildOf(transform) || lungeEnd == figure || lungeEnd.IsChildOf(figure))
        {
            Debug.LogWarning("BathroomScare needs a separate Figure and Lunge End. Keep both outside this trigger hierarchy.", this);
            return;
        }
        triggered = true;
        StartCoroutine(Scare());
    }

    private IEnumerator Scare()
    {
        // Finish any opening thought before interrupting with this encounter.
        while (SubtitleDialogue.InteractionBlocked) yield return null;
        figure.gameObject.SetActive(true);
        Animator animator = figure.GetComponentInChildren<Animator>();
        if (animator != null) animator.applyRootMotion = false;
        if (scareSound != null) soundSource.PlayOneShot(scareSound, scareVolume);
        Vector3 start = figure.position;
        Vector3 end = lungeEnd.position;
        end.y = start.y;
        float duration = Mathf.Max(0.05f, lungeSeconds);
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
        {
            figure.position = Vector3.Lerp(start, end, Mathf.Clamp01(elapsed / duration));
            FacePlayer();
            yield return null;
        }
        figure.position = end;
        FacePlayer();
        yield return new WaitForSeconds(delayBeforeSpeech);
        SubtitleDialogue dialogue = SubtitleDialogue.FindOrCreate();
        if (dialogue != null && lines != null)
        {
            foreach (string line in lines)
                if (!string.IsNullOrWhiteSpace(line)) dialogue.Say(speakerName, line, voiceOverride);
            while (dialogue.IsBusy)
            {
                FacePlayer();
                yield return null;
            }
        }
        if (disappearAfterDialogue) figure.gameObject.SetActive(false);
    }

    private void FacePlayer()
    {
        if (figure == null || player == null) return;
        Vector3 direction = Vector3.ProjectOnPlane(player.position - figure.position, Vector3.up);
        if (direction.sqrMagnitude > 0.001f) figure.rotation = Quaternion.LookRotation(direction);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (soundSource != null) soundSource.Stop();
    }
}
