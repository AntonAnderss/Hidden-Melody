using System.Collections.Generic;
using UnityEngine;

public class GateButton : MonoBehaviour
{
    public Rigidbody box;
    public Rigidbody gate;

    public float openHeight = 20f;
    public float gateSpeed = 3f;

    private Vector3 closedPosition;
    private readonly HashSet<Collider> pressingColliders =
        new HashSet<Collider>();

    void Start()
    {
        closedPosition = gate.position;
    }

    void FixedUpdate()
    {
        Vector3 target = closedPosition;

        if (pressingColliders.Count > 0)
            target += Vector3.up * openHeight;

        gate.MovePosition(Vector3.MoveTowards(
            gate.position, target,
            gateSpeed * Time.fixedDeltaTime));
    }

    void OnTriggerEnter(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;

    if (body != null &&
        (body == box || body.CompareTag("Player") || body.CompareTag("Note")))
    {
            if (pressingColliders.Add(other) && pressingColliders.Count == 1)
                PuzzleButtonAudio.PlayPress();
        }
    }

    void OnTriggerExit(Collider other)
    {
        //pressingColliders.Remove(other);
    }
}

internal static class PuzzleButtonAudio
{
    internal static void PlayPress()
    {
        const string soundName = "ButtonPresssed";
        SoundBank bank = SoundBank.Instance;
        if (bank == null || bank.otherSounds == null || !bank.TryGetComponent(out AudioSource source))
            return;

        Sound entry = System.Array.Find(bank.otherSounds, sound => sound?.soundName == soundName);
        if (entry?.sound == null || entry.sound.Length == 0)
            return;

        AudioClip clip = bank.GetOtherSound(soundName);
        if (clip != null)
            source.PlayOneShot(clip);
    }
}