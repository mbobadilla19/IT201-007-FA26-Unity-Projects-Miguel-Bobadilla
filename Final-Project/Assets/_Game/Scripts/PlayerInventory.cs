using System.Collections.Generic;
using UnityEngine;

// Lives on the active camera for this scene. A new scene starts with a fresh inventory.
public sealed class PlayerInventory : MonoBehaviour
{
    private readonly HashSet<string> keys = new HashSet<string>();
    private string message;
    private float messageUntil;

    public bool HasKey(string keyId) => keys.Contains(keyId);

    public void AddKey(string keyId)
    {
        if (!string.IsNullOrWhiteSpace(keyId)) keys.Add(keyId);
    }

    public void ShowMessage(string text, float seconds = 3f)
    {
        message = text;
        messageUntil = Time.time + seconds;
    }

    private void OnGUI()
    {
        if (Time.time >= messageUntil || string.IsNullOrEmpty(message)) return;
        GUI.Box(new Rect((Screen.width - 360f) / 2f, Screen.height - 145f, 360f, 36f), message);
    }
}
