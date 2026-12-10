using UnityEngine;
using UnityEngine.InputSystem;

// Scene-local supply wallet shared by the flashlight and the two placement mechanics.
[DisallowMultipleComponent]
public sealed class LightResources : MonoBehaviour
{
    [SerializeField, Min(0)] private int startingCharges;
    [SerializeField, Min(1)] private int maxCharges = 20;
    [SerializeField, Min(1f)] private float secondsPerFlashlightCharge = 45f;
    [SerializeField] private bool showCounter = true;
    [SerializeField, Min(0f)] private float flashlightIntensity = 5f;
    [SerializeField, Min(1f)] private float flashlightRange = 16f;

    public int Charges { get; private set; }
    public bool HasFlashlight { get; private set; }
    private Light beam;
    private bool flashlightOn;
    private float usedChargeTime;
    private string message;
    private float messageUntil;
    private GUIStyle hudStyle;

    public static LightResources FindOrCreate()
    {
        Camera camera = Camera.main;
        if (camera == null) return null;
        LightResources supplies = camera.GetComponent<LightResources>();
        if (supplies == null) supplies = camera.gameObject.AddComponent<LightResources>();
        return supplies;
    }

    private void Awake()
    {
        Charges = Mathf.Clamp(startingCharges, 0, Mathf.Max(1, maxCharges));
    }

    public void AddCharges(int amount)
    {
        Charges = Mathf.Clamp(Charges + Mathf.Max(0, amount), 0, Mathf.Max(1, maxCharges));
        ShowMessage("Battery charges: " + Charges);
    }

    public bool TrySpend(int amount)
    {
        if (amount <= 0) return true;
        if (Charges < amount)
        {
            ShowMessage("Not enough battery charges. Find more batteries.");
            return false;
        }
        Charges -= amount;
        if (Charges == 0) SetFlashlight(false);
        return true;
    }

    public void CollectFlashlight()
    {
        HasFlashlight = true;
        if (beam == null)
        {
            GameObject lightObject = new GameObject("PlayerFlashlightBeam");
            lightObject.transform.SetParent(transform, false);
            lightObject.transform.localPosition = new Vector3(0.1f, -0.08f, 0.15f);
            beam = lightObject.AddComponent<Light>();
            beam.type = LightType.Spot;
            beam.spotAngle = 65f;
            beam.innerSpotAngle = 30f;
            beam.color = new Color(1f, 0.94f, 0.82f);
            beam.shadows = LightShadows.Soft;
            beam.shadowNearPlane = 0.05f;
            beam.enabled = false;
        }
        ShowMessage("Flashlight collected. F to toggle. Batteries power the light.");
    }

    private void Update()
    {
        if (HasFlashlight && !SubtitleDialogue.InteractionBlocked &&
            Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (!flashlightOn && Charges == 0) ShowMessage("The flashlight needs batteries.");
            else SetFlashlight(!flashlightOn);
        }
        if (!flashlightOn || beam == null) return;
        beam.intensity = flashlightIntensity;
        beam.range = flashlightRange;
        usedChargeTime += Time.deltaTime;
        if (usedChargeTime >= Mathf.Max(1f, secondsPerFlashlightCharge))
        {
            usedChargeTime -= Mathf.Max(1f, secondsPerFlashlightCharge);
            TrySpend(1);
        }
    }

    private void SetFlashlight(bool enabled)
    {
        flashlightOn = enabled && HasFlashlight && Charges > 0;
        if (beam != null) beam.enabled = flashlightOn;
    }

    public void ShowMessage(string text)
    {
        message = text;
        messageUntil = Time.time + 3f;
    }

    private void OnDisable()
    {
        SetFlashlight(false);
    }

    private void OnGUI()
    {
        if (hudStyle == null)
            hudStyle = new GUIStyle(GUI.skin.label) { fontSize = 19, wordWrap = true };
        if (showCounter)
        {
            string label = "Battery charges: " + Charges;
            if (HasFlashlight) label += flashlightOn ? "   |   F: light off" : "   |   F: light on";
            GUI.Label(new Rect(20f, 20f, Screen.width - 40f, 32f), label, hudStyle);
        }
        if (Time.time < messageUntil && !string.IsNullOrEmpty(message))
            GUI.Box(new Rect((Screen.width - 520f) / 2f, Screen.height - 95f,
                520f, 50f), message);
    }
}
