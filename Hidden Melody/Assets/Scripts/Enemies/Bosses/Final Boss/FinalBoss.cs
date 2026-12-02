using System;
using System.Collections.Generic;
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
    [SerializeField] bool reachedStart = false;
    [SerializeField] Transform start;
    public Vector3 StartingPosition { get { return start.position; } }

    [Header("External")]
    [SerializeField] WallBuilder wallBuilder = null;

    public void Start()
    {
        wallBuilder = GetComponent<WallBuilder>();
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
    }

    void FightPhase()
    {
        // Start with going to the starting position
        if (!reachedStart)
            GoToFightStart();

        // Add fight here

    }

    void GoToFightStart()
    {
        // Checks if you have reache the start
       if(Mathf.Abs(StartingPosition.x - Postion.x) < 0.1
          &&
          Mathf.Abs(StartingPosition.y - Postion.y) < 0.1)
        {
            reachedStart = true;
            return;
        }

    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
            KillPlayer(other.GetComponent<HealthSystem>());
    }

    void KillPlayer(HealthSystem playerHealth) { playerHealth.LooseHealth(damage); }
}
