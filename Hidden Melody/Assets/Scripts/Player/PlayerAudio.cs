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


    //jump and land 
    private AudioSource jumpLandSource;
    private AudioClip jumpClip, landClip;
    private bool wasGrounded;
    private bool waitingForLanding;


 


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


        jumpClip = SoundBank.Instance.GetPlayerSound("PlayerJump");
        landClip = SoundBank.Instance.GetPlayerSound("PlayerLand");

        jumpLandSource = gameObject.AddComponent<AudioSource>();
        jumpLandSource.playOnAwake = false;

        wasGrounded = playermovement.IsGrounded;



    }

    void Update()
    {


        //logic for walk adn run 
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


        // logic for jump and land
        bool grounded = playermovement.IsGrounded;

        // Jump
        if (wasGrounded && !grounded && playerBody.linearVelocity.y > 0.1f)
        {
            if (jumpClip != null)
                jumpLandSource.PlayOneShot(jumpClip);

            waitingForLanding = true;
        }

       



        // Landing
        if (waitingForLanding && grounded && !wasGrounded)
        {
            if (landClip != null)
                jumpLandSource.PlayOneShot(landClip);



            waitingForLanding = false;
        }

        wasGrounded = grounded;

    }
}
