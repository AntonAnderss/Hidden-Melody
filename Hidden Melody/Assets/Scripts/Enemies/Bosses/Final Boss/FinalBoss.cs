using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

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

    [Header("Chase phase")]
    [SerializeField] float chaseSpeed = 1.0f;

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
            return;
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

    void FightPhase()
    {
        // Add fight here
    }

    void KillPlayer()
    {
        // Add player being able to kill the player here

    }
}
