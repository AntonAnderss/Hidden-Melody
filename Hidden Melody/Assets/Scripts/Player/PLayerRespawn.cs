using UnityEngine;
using UnityEngine.Audio;


/*Author
 * Sound added by Clara Lönnkrans
*/
public class PlayerRespawn : MonoBehaviour
{
    public float deathHeight = -10f;

    private Vector3 checkpoint;

    private Rigidbody rb;
    AudioSource audioSource;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        checkpoint = transform.position;
    }

    void Update()
    {
        if (transform.position.y < deathHeight)
            Respawn();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Checkpoint"))
        {
            if(other.TryGetComponent<AudioSource>(out AudioSource audio))
            {
                audioSource = other.GetComponent<AudioSource>();
                PlayCheckpointSound();
            }
            checkpoint = rb.position + Vector3.up * 0.2f;
        }
            
    }

    public void Respawn()
    {
        rb.linearVelocity = Vector3.zero;
        rb.position = checkpoint;
    }
    private void PlayCheckpointSound()
    {
        if (SoundBank.Instance == null)
            return;

        AudioClip sound = SoundBank.Instance.GetOtherSound("Checkpoint");
        if (sound == null)
        {
            Debug.Log("No Sound");
            return;
        }
        audioSource.PlayOneShot(sound);
    }
}