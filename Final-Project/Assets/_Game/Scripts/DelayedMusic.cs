using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public sealed class DelayedMusic : MonoBehaviour
{
    [SerializeField, Min(0f)] private float delay = 5f;

    private AudioSource musicSource;

    private void Reset()
    {
        GetComponent<AudioSource>().playOnAwake = false;
    }

    private void Awake()
    {
        musicSource = GetComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.Stop();
    }

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(delay);
        musicSource.Play();
    }
}