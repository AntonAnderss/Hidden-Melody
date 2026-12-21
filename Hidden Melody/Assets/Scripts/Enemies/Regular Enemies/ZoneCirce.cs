using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using Random = UnityEngine.Random;
public class ZoneEuridicesGhost : MonoBehaviour
{
    [SerializeField] GameObject euridicePrefab;
    private GameObject euridiceSpawned;
    EuridicesGhost euridiceScript;
    private int direction;
    private AudioSource audioSource;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            audioSource = GetComponent<AudioSource>();
            PlaySummonSound();
            //Debug.Log("Player hath crossed the threshold into the aura");
            direction = (int)GameObject.FindGameObjectWithTag("Player").transform.right.x;
            if (euridiceSpawned == null)
            {
                Vector3 spawnPos = new Vector3(GameObject.FindGameObjectWithTag("Player").transform.position.x - (2 * direction), transform.position.y - 2, 0);
                euridiceSpawned = Instantiate(euridicePrefab, spawnPos, Quaternion.identity);
                euridiceScript = euridiceSpawned.GetComponent<EuridicesGhost>();
                euridiceScript.Direction = direction;
                euridiceScript.SetDirection();
                euridiceScript.StartCoroutine(euridiceScript.RiseFromBelow());
                //Debug.Log("Direction of player " + direction);
            }
            else
            {
                euridiceScript.StopCoroutine(euridiceScript.Sink());
                euridiceScript.StartCoroutine(euridiceScript.RiseFromBelow());
            }
            euridiceScript.IsAttacking = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            //Debug.Log("Player hath crossed the threshold out of the aura");
            if (euridiceSpawned != null)
            {
                euridiceScript.IsAttacking = false;
                euridiceScript.StopCoroutine(euridiceScript.RiseFromBelow());
                euridiceScript.StartCoroutine(euridiceScript.Sink());
            }
        }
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
