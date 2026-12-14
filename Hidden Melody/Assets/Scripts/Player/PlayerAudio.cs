using UnityEngine;

public class PlayerAudio : MonoBehaviour
{

    //public AudioSource PlayerWalking;
    //Rigidbody playerBody;


    //PlayerMovement playermovement;
    //public AudioSource PlayerSprinting;

    private PlayerMovement playermovement;
    private Rigidbody playerBody;
    private AudioSource footsteps;
    private AudioClip walkClip, runClip;
    void Start()
    {
        playermovement = GetComponent<PlayerMovement>();
        playerBody = GetComponent<Rigidbody>();

        if (SoundBank.Instance == null)
        {
            enabled = false;
            return;
        }

        walkClip = SoundBank.Instance.GetPlayerSound("PlayerWalk");
        runClip = SoundBank.Instance.GetPlayerSound("PlayerRun");

        footsteps = gameObject.AddComponent<AudioSource>();
        footsteps.playOnAwake = false;
        footsteps.loop = true;
    }

    void Update()
    {

        bool isMoving = playermovement.IsWalking
            && playermovement.IsGrounded
            && Mathf.Abs(playerBody.linearVelocity.x) > 0.1f;

        bool isSprinting = playermovement.IsRunning && !playermovement.IsCrouching;

        AudioClip clip = isSprinting ? runClip : walkClip;

        if (footsteps.clip != clip)
        {
            footsteps.Stop();
            footsteps.clip = clip;
        }

        if (isMoving && clip != null && !footsteps.isPlaying)
            footsteps.Play();
        else if (!isMoving && footsteps.isPlaying)
            footsteps.Stop();


    }
}
