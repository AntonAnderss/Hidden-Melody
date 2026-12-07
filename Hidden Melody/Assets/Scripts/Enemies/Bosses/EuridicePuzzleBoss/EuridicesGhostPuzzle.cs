using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using Random = UnityEngine.Random;

/*Author: Clara Lönnkrans
*/
public class EuridicesGhostPuzzle : MonoBehaviour
{
    private float direction;
    private GameObject player;
    private HealthSystem healtSystem;
    [SerializeField] float damage = 3f;
    private float playerYPos;
    private Vector3 startPos;
    private bool isAttacking = false;

    public int Direction
    {
        set { direction = value; }
    }
    void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        healtSystem = player.GetComponent<HealthSystem>();
        startPos = transform.position;
    }

    void FixedUpdate()
    {
        if(isAttacking)
        {
            transform.position = new Vector3(player.transform.position.x - 2, player.transform.position.y + 0.5f, 0);
            CheckIsLooking();
        }
    }
    void CheckIsLooking()
    {
        if (player.transform.right.x != direction)
        {
            healtSystem.LooseHealth(damage * Time.deltaTime);
        }
    }

    public IEnumerator RiseFromBelow()
    {
        playerYPos = player.transform.position.y;
        Debug.Log("Player y" +  playerYPos);
        while (transform.position.y < playerYPos + 0.5f)
        {
            transform.position += new Vector3(0, 2f * Time.deltaTime, 0);
            yield return null;
        }
        isAttacking = true;
        //Scary scream
    }
    public void SetDirection()
    {
        if (direction > 0)
        {
            transform.rotation = Quaternion.Euler(transform.rotation.x, 0, transform.rotation.z);
        }
        else
        {
            transform.rotation = Quaternion.Euler(transform.rotation.x, 180, transform.rotation.z);
        }
    }
    public IEnumerator Sink()
    {
        isAttacking = false;
        float currentYPos = transform.position.y;
        while (transform.position.y > -4 + currentYPos)
        {
            transform.position += new Vector3(0, -4f * Time.deltaTime, 0);
            yield return null;
        }
        Destroy(gameObject);
    }
}
