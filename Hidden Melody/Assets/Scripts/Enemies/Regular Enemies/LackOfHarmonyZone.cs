using System.Collections.Generic;
using UnityEngine;

public class LackOfHarmonyZone : MonoBehaviour
{
    private GameObject player;
    private HealthSystem healtSystem;

    void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        healtSystem = player.GetComponent<HealthSystem>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            healtSystem.TickingDown = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            healtSystem.TickingDown = false;
        }
    }
}
