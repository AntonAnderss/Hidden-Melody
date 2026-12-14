using System.Collections;
using Unity.VisualScripting;
using UnityEngine;


/*
 * Author: Clara Lönnkrans
 * 
*/
public class WildBoar : Enemy
{
    private GameObject player;
    [SerializeField] GameObject dropObjectOnDeath;
    private Rigidbody playerRigidbody;
    private HealthSystem healthSystem;
    private int currentDirection;
    private float rushTimer;
    private float currentRushTime;
    private float cooldownTimer;
    private float currentCooldownTime;
    private Rigidbody rigidbody;
    private float speed = 7;
    private bool playerSpotted;
    private bool isRushing;
    private AudioSource audioSource;
    private AudioClip attackSound, runningSound;
    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerRigidbody = player.GetComponent<Rigidbody>();
        healthSystem = player.GetComponent<HealthSystem>();

        damage = 10;
        currentDirection = 1;
        rushTimer = 4;
        cooldownTimer = 2;
        currentRushTime = 5;
        currentCooldownTime = 2;
        rigidbody = GetComponent<Rigidbody>();

        playerSpotted = false;
        isRushing = false;
        audioSource = GetComponent<AudioSource>();
        attackSound = SoundBank.Instance.GetEnemySound("PigSqueel");
        runningSound = SoundBank.Instance.GetEnemySound("AnimalRunning");
    }
    void FixedUpdate()
    {
        if(playerSpotted)
        {
            currentCooldownTime += Time.deltaTime;
            //Debug.Log(cooldownTimer);
            if(currentCooldownTime > cooldownTimer && !isRushing)
            {
                ChooseRushDirection();
                ResetTimers();
            }
        }
    }
    void ChooseRushDirection()
    {
        int playerPos = (int)player.transform.position.x;
        int direction = playerPos - (int)transform.position.x;
        if (direction < 0)
        {
            currentDirection = -1;
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        else
        {
            currentDirection = 1;
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        StartCoroutine(RushPlayer());
        

    }
    public IEnumerator RushPlayer()
    {
        isRushing = true;
        StartRunningSound();
        while (currentRushTime < rushTimer)
        {
            currentRushTime += Time.deltaTime;
            rigidbody.linearVelocity = new Vector3(currentDirection * speed, rigidbody.linearVelocity.y, 0);
            yield return null;
        }
        EndRunningSound();
        isRushing = false;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerSpotted = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerSpotted = false;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            StopCoroutine(RushPlayer());
            isRushing = false;
            EndRunningSound();
            HitPlayer();
        }
        else if (!collision.gameObject.CompareTag("Ground") && isRushing)
        {
            StopCoroutine(RushPlayer());
            isRushing = false;
            EndRunningSound();
            HitSomething();
        }
    }
    void HitSomething()
    {
        //Play animation
        rigidbody.linearVelocity = new Vector3(-currentDirection * speed * 0.5f, rigidbody.linearVelocity.y + 2, 0);
        ResetTimers();
        AttackSound();
    }
    void HitPlayer()
    {
        rigidbody.linearVelocity = new Vector3(-currentDirection * speed * 0.5f, rigidbody.linearVelocity.y + 2, 0);
        playerRigidbody.linearVelocity = new Vector3(currentDirection * speed * 2, rigidbody.linearVelocity.y + 3, 0);
        healthSystem.LooseHealth(damage);
        ResetTimers();
        AttackSound();
    }
    void ResetTimers()
    {
        currentRushTime = 0;
        currentCooldownTime = 0;
    }
    protected override void KillEnemy()
    {
        //Play animation
        if (dropObjectOnDeath != null)
            dropObjectOnDeath.SetActive(true);
        Destroy(gameObject);
    }
    private void StartRunningSound()
    {
        if (SoundBank.Instance == null)
            return;
        if(!audioSource.isPlaying)
        {
            audioSource.clip = runningSound;
            audioSource.loop = true;
            audioSource.Play();
        }

    }
    private void EndRunningSound()
    {
        if (SoundBank.Instance == null)
            return;
        if(audioSource.clip == runningSound)
        {
            audioSource.Stop();
        }
    }
    private void AttackSound()
    {
        if (SoundBank.Instance == null)
            return;

        audioSource.PlayOneShot(attackSound);
    }
}
