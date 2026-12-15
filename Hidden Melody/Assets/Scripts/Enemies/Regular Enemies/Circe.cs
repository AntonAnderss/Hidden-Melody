using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Audio;
using Random = UnityEngine.Random;

/*Author: Clara Lönnkrans
*/
public class EuridicesGhost : MonoBehaviour
{
    private float spawningTimer = 0;
    private float spawningTime = 2;
    private float speed = 3f;

    public EuridicesSpawns[] spawnableObjects;

    private float direction;
    private bool isAttacking = false;
    private GameObject player;
    private HealthSystem healtSystem;
    private float damage = 0.3f;
    private List<GameObject> spawnedObjectsList;
    private Vector3 startPos;
    private AudioSource audioSource;
    public bool IsAttacking
    {
        set { isAttacking = value; }
    }
    public int Direction
    {
        set { direction = value; }
    }
    void Awake()
    {
        spawnedObjectsList = new List<GameObject>();
        player = GameObject.FindGameObjectWithTag("Player");
        healtSystem = player.GetComponent<HealthSystem>();
        startPos = transform.position;
        audioSource = GetComponent<AudioSource>();

        //Debug.Log("pos :" + startPos.y);
        //Debug.Log("playerpos :" + player.transform.position.y);
    }

    void FixedUpdate()
    {
        if (isAttacking)
        {

            transform.position += new Vector3(direction * speed * Time.deltaTime, 0, 0);
            //CheckIsLooking();

            spawningTimer += Time.deltaTime;
            if (spawningTimer > spawningTime)
            {
                spawningTimer = 0;
                SpawnObject();
            }
        }
    }
    void CheckIsLooking()
    {
        //Debug.Log("Direction of euridice " + direction);
        //Debug.Log("Direction of player " + player.transform.right.x);
        if (player.transform.right.x != direction)
        {
            healtSystem.LooseHealth(damage);
        }
    }
    void SpawnObject()
    {
        PlaySummonSound();
        int i = Random.Range(0, spawnableObjects.Length);
        GameObject spawnObject = spawnableObjects[i].prefabObject;
        spawnedObjectsList.Add(Instantiate(spawnObject, new Vector3(player.transform.position.x + (direction * 3.5f), transform.position.y + spawnableObjects[i].yPosition, 0), Quaternion.identity));
    }

    public IEnumerator RiseFromBelow()
    {
        //Debug.Log("Goalpos :" + (1.6f + startPos.y));
        while (transform.position.y < 3.3f + startPos.y)
        {
            transform.position += new Vector3(0, 4f * Time.deltaTime, 0);
            yield return null;
        }
        //Debug.Log("newpos :" + transform.position.y);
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
        //Scary scream
        foreach(GameObject spawn in spawnedObjectsList)
        {
            Destroy(spawn);
        }
        while (transform.position.y > -4 + startPos.y)
        {
            transform.position += new Vector3(0, -4f * Time.deltaTime, 0);
            yield return null;
        }
        Destroy(gameObject);
    }
    private void PlaySummonSound()
    {
        if (SoundBank.Instance == null)
            return;

        AudioClip sound = SoundBank.Instance.GetEnemySound("CirceSummon");
        if (sound == null)
        {
            Debug.Log("No Sound");
            return;
        }
        audioSource.PlayOneShot(sound);
    }
}
