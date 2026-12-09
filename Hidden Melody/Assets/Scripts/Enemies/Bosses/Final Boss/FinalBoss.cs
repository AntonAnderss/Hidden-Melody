using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public enum FinalBossPhase
{
    None = 0,
    Chase = 1,
    Fight = 2
}

public class FinalBoss : Enemy
{
    [Header("Boss Properties")]
    [SerializeField] private FinalBossPhase phase;
    public FinalBossPhase CurrentPhase { get { return phase; } }

    Rigidbody Rigidbody { get { return GetComponent<Rigidbody>(); } } 
    Vector3 Postion { get { return transform.position; } }

    [Header("Chase phase")]
    [SerializeField] float chaseSpeed = 1.0f;

    [Header("Fight phase")]
    [SerializeField] bool reachedPosition = false;
    [SerializeField] Vector3[] positions;
    [SerializeField] int positionIndex = 0;
    public Vector3 CurrentPosition { get { return positions[positionIndex]; ; } }
    [SerializeField] float moveSpeed = 7.0f;
    [SerializeField] GameObject player = null;
    private Timer shootTimer;
    private float shootingInterval = 1.5f;
    public GameObject projectile;
    bool shooting = false;

    [Header("External")]
    [SerializeField] WallBuilder wallBuilder = null;

    public void Start()
    {
        wallBuilder = GetComponent<WallBuilder>();
        shootTimer = new Timer(shootingInterval);
    }

    // Boss logic
    public void Update()
    {
        // Hasn't started battle 
        if (phase == FinalBossPhase.None)
            return;

        // In phase one (Chase)
        if (phase == FinalBossPhase.Chase)
            ChasePhase();

        if (phase == FinalBossPhase.Fight)
            FightPhase();
    }

    public void FixedUpdate()
    {
        // Everything related to rigid body here
    }

    public void StartBattle()
    {
        gameObject.SetActive(true);
        phase = FinalBossPhase.Chase;
    }

    void ChasePhase()
    {
        // Handles WallBuilding  extrnally

        // Add boss chasing here
        Rigidbody.linearVelocity = new Vector3(chaseSpeed, 0, 0);
    }

    public void StartFight() 
    { 
        phase = FinalBossPhase.Fight;
        Rigidbody.linearVelocity = Vector3.zero;

        player = GameObject.FindGameObjectWithTag("Player");
    }

    void FightPhase()
    {
        // Checks if boss is in the correct position;
        if(reachedPosition)
        {
            // Boss is standing still
            Shoot(); // Shoots projectiles towards the player
            
        }
        else
        {
            // Boss is moving to correct position
            GoToPosition();
        }
    }

    void NextPosition()
    {
        if (reachedPosition == false)
            return;

        reachedPosition = false;

        if (positionIndex + 1 >= positions.Length)
            positionIndex = 0;
        else
            positionIndex++;
    }

    void GoToPosition()
    {
        // Checks if you have reache the start
       if(Mathf.Abs(CurrentPosition.x - Postion.x) < 0.1
          &&
          Mathf.Abs(CurrentPosition.y - Postion.y) < 0.1)
       {
            reachedPosition = true;
            Rigidbody.linearVelocity = Vector3.zero;
            return;
       }

        Vector3 direction = (CurrentPosition - transform.position).normalized;
        Vector3 linearVelocity = direction * moveSpeed;

        Rigidbody.linearVelocity = new Vector3(linearVelocity.x, linearVelocity.y, 0);
    }

    void Shoot()
    {
        if (shooting)
            return;

        if (!shootTimer.TargetTimeReached())
            return;

        StartCoroutine(ShootProjectiles(3));
    }

    private IEnumerator ShootProjectiles(int amountOfProjectiles)
    {
        shooting = true;

        for (int i = 0; i < amountOfProjectiles; i++)
        {
            GameObject newProjectile = projectile;
            newProjectile.GetComponent<FinalBossProjectile>().SetTarget(player.transform.position);
            newProjectile.transform.position = transform.position + newProjectile.GetComponent<FinalBossProjectile>().Direction;
            Instantiate(newProjectile);
            yield return new WaitForSeconds(0.4f);
        }

        shooting = false;
    } 


    private void OnTriggerEnter(Collider other)
    {
        // Custom trap handling, until it is handled in trap
        if (other.TryGetComponent<TrapObject>(out TrapObject trap) == true)
        {
            TakeDamage(trap.Damage);
            Destroy(other.gameObject);
        }


        // If object isn't player, nothing should happen
        if (other.tag != "Player")
            return;
        
        // If it is the player, act depending on what phase it is
        if(CurrentPhase == FinalBossPhase.Chase)
        {
            KillPlayer(other.GetComponent<HealthSystem>()); // Kills the player
        }
        else if(CurrentPhase == FinalBossPhase.Fight)
        {
            NextPosition(); // Start moving into its next position
        }
    }

    void KillPlayer(HealthSystem playerHealth) { playerHealth.LooseHealth(damage); }
    public override void TakeDamage(int hurt)
    {
        if(CurrentPhase == FinalBossPhase.Fight)
            base.TakeDamage(hurt);
    }
}
