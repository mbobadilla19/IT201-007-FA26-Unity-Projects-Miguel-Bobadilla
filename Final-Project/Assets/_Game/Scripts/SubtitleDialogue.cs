using System;
using System.Collections.Generic;
using UnityEngine;

// One on the active MainCamera. All lines type out and advance automatically.
[DisallowMultipleComponent]
public sealed class SubtitleDialogue : MonoBehaviour
{
    [Header("Opening thought - enable only in the scene that needs it")]
    [SerializeField] private bool showOpeningThought;
    [SerializeField, Min(0f)] private float openingDelay = 2f;
    [SerializeField, TextArea] private string openingThought = "Another night shift. Better grab my keys.";
    [Header("Voice sounds")]
    [SerializeField] private AudioClip thoughtVoice;
    [SerializeField] private AudioClip npcVoice;
    [SerializeField, Range(0f, 1f)] private float thoughtVolume = 0.12f;
    [SerializeField, Range(0f, 1f)] private float npcVolume = 0.22f;
    [SerializeField, Range(0.5f, 2f)] private float thoughtPitch = 0.85f;
    [SerializeField, Range(0.5f, 2f)] private float npcPitch = 0.9f;
    [SerializeField, Min(1f)] private float lettersPerSecond = 28f;
    [SerializeField, Min(0.05f)] private float voiceInterval = 0.12f;
    [SerializeField, Min(1f)] private float thoughtHoldTime = 3f;

    private sealed class Line
    {
        public string speaker;
        public string text;
        public bool thought;
        public AudioClip voice;
    }
    private readonly Queue<Line> pending = new Queue<Line>();
    private Line current;
    private AudioSource voiceSource;
    private float letterProgress;
    private float holdRemaining;
    private float nextVoiceTime;
    private float openingRemaining;
    private bool openingQueued;
    private float lineAge;
    private GUIStyle textStyle;
    public bool IsBusy => current != null || pending.Count > 0;
    public static bool InteractionBlocked { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState() { InteractionBlocked = false; }

    private void Reset()
    {
#if UNITY_EDITOR
        thoughtVoice = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(
            "Assets/_ThirdParty/Audio/DialogVocalSamples/whisper_1.ogg");
        npcVoice = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(
            "Assets/_ThirdParty/Audio/DialogVocalSamples/male_deep_1.ogg");
#endif
    }

    private void Awake()
    {
        // Runtime-created dialogue in later scenes also gets sound defaults.
        if (thoughtVoice == null) thoughtVoice = Resources.Load<AudioClip>("DialogueVoices/Thought");
        if (npcVoice == null) npcVoice = Resources.Load<AudioClip>("DialogueVoices/Speech");
        // A dedicated source prevents dialogue settings from changing background music.
        voiceSource = gameObject.AddComponent<AudioSource>();
        voiceSource.playOnAwake = false;
        voiceSource.spatialBlend = 0f;
        openingRemaining = openingDelay;
    }

    public static SubtitleDialogue FindOrCreate()
    {
        Camera camera = Camera.main;
        if (camera == null) return null;
        SubtitleDialogue dialogue = camera.GetComponent<SubtitleDialogue>();
        if (dialogue == null) dialogue = camera.gameObject.AddComponent<SubtitleDialogue>();
        return dialogue;
    }

    public void Think(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return;
        pending.Enqueue(new Line { speaker = "Thought", text = text, thought = true });
        InteractionBlocked = true;
    }

    public void Say(string speaker, string text, AudioClip voice = null)
    {
        if (string.IsNullOrWhiteSpace(text)) return;
        pending.Enqueue(new Line { speaker = speaker, text = text, voice = voice });
        InteractionBlocked = true;
    }

    private void Update()
    {
        if (showOpeningThought && !openingQueued)
        {
            openingRemaining -= Time.deltaTime;
            if (openingRemaining <= 0f)
            {
                openingQueued = true;
                Think(openingThought);
            }
        }
        if (current == null && pending.Count > 0) BeginLine();
        if (current == null) { InteractionBlocked = false; return; }
        InteractionBlocked = true;

        int previousLetters = Mathf.FloorToInt(letterProgress);
        letterProgress = Mathf.Min(current.text.Length, letterProgress + lettersPerSecond * Time.unscaledDeltaTime);
        int visibleLetters = Mathf.FloorToInt(letterProgress);
        if (visibleLetters > previousLetters && Time.unscaledTime >= nextVoiceTime)
        {
            for (int i = previousLetters; i < visibleLetters; i++)
            {
                if (!char.IsLetterOrDigit(current.text[i])) continue;
                AudioClip clip = current.voice != null ? current.voice : (current.thought ? thoughtVoice : npcVoice);
                if (clip != null && !voiceSource.isPlaying)
                {
                    // Let each short voice sample finish instead of repeatedly cutting it off.
                    voiceSource.pitch = current.thought ? thoughtPitch : npcPitch;
                    voiceSource.PlayOneShot(clip, current.thought ? thoughtVolume : npcVolume);
                }
                nextVoiceTime = Time.unscaledTime + voiceInterval;
                break;
            }
        }

        lineAge += Time.unscaledDeltaTime;
        if (visibleLetters >= current.text.Length)
        {
            holdRemaining -= Time.unscaledDeltaTime;
            if (holdRemaining <= 0f) EndLine();
        }
    }

    private void BeginLine()
    {
        current = pending.Dequeue();
        letterProgress = 0f;
        // Keep longer lines readable, counting the time spent typing them too.
        int words = current.text.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
        float typingTime = current.text.Length / Mathf.Max(1f, lettersPerSecond);
        holdRemaining = Mathf.Max(thoughtHoldTime, words / 3f + 1f - typingTime);
        nextVoiceTime = 0f;
        lineAge = 0f;
    }

    private void EndLine()
    {
        voiceSource.Stop();
        current = null;
        // Release interaction blocking on the next update after the line finishes.
    }

    private void OnDisable()
    {
        if (voiceSource != null) voiceSource.Stop();
        pending.Clear();
        current = null;
        InteractionBlocked = false;
    }

    private void OnGUI()
    {
        if (current == null) return;
        if (textStyle == null)
            textStyle = new GUIStyle(GUI.skin.label) { wordWrap = true, richText = false,
                alignment = TextAnchor.UpperCenter, padding = new RectOffset(4, 4, 2, 2) };
        textStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.026f), 18, 30);
        textStyle.fontStyle = current.thought ? FontStyle.Italic : FontStyle.Normal;
        float width = Mathf.Min(900f, Screen.width * 0.82f);
        float height = textStyle.CalcHeight(new GUIContent(current.text), width);
        float bottomMargin = Mathf.Clamp(Screen.height * 0.14f, 115f, 160f);
        Rect area = new Rect((Screen.width - width) / 2f,
            Screen.height - bottomMargin - height, width, height);
        string visible = current.text.Substring(0,
            Mathf.Min(current.text.Length, Mathf.FloorToInt(letterProgress)));
        bool complete = letterProgress >= current.text.Length;
        float fade = Mathf.Min(Mathf.Clamp01(lineAge / 0.18f),
            complete ? Mathf.Clamp01(holdRemaining / 0.35f) : 1f);
        Color oldColor = GUI.color;
        GUI.color = new Color(oldColor.r, oldColor.g, oldColor.b, oldColor.a * fade);
        DrawSubtitle(area, visible, textStyle);
        if (!current.thought && !string.IsNullOrWhiteSpace(current.speaker))
        {
            var speakerStyle = new GUIStyle(textStyle) { fontSize = Mathf.Max(14, textStyle.fontSize - 5),
                fontStyle = FontStyle.Normal };
            DrawSubtitle(new Rect(area.x, area.y - 27f, area.width, 25f), current.speaker, speakerStyle);
        }
        GUI.color = oldColor;
    }

    private static void DrawSubtitle(Rect area, string text, GUIStyle style)
    {
        // A small dark outline keeps white text readable without a panel behind it.
        style.normal.textColor = new Color(0f, 0f, 0f, 0.9f);
        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
                if (x != 0 || y != 0)
                    GUI.Label(new Rect(area.x + x, area.y + y, area.width, area.height), text, style);
        style.normal.textColor = new Color(0.96f, 0.95f, 0.9f);
        GUI.Label(area, text, style);
    }
}


