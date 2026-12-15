using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class EuridicePuzzleZone : MonoBehaviour
{
    [SerializeField] GameObject euridicePrefab;
    private GameObject euridiceSpawned;
    EuridicesGhostPuzzle euridiceScript;
    private int direction;
    private AudioSource audioSource;


    private void OnTriggerEnter(Collider other)
    {
        audioSource = GetComponent<AudioSource>();
        if (other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(PlaySoundLoop());
            direction = (int)GameObject.FindGameObjectWithTag("Player").transform.right.x;
            Debug.Log(" player Direction " + direction);
            if (euridiceSpawned == null)
            {
                Vector3 spawnPos = new Vector3(GameObject.FindGameObjectWithTag("Player").transform.position.x - (2 * direction), transform.position.y - 2, 0);
                euridiceSpawned = Instantiate(euridicePrefab, spawnPos, Quaternion.identity);
                euridiceScript = euridiceSpawned.GetComponent<EuridicesGhostPuzzle>();
                euridiceScript.Direction = direction;
                euridiceScript.SetDirection();
                euridiceScript.StartCoroutine(euridiceScript.RiseFromBelow());
            }
            else
            {
                euridiceScript.StopCoroutine(euridiceScript.Sink());
                euridiceScript.StartCoroutine(euridiceScript.RiseFromBelow());
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (euridiceSpawned != null)
            {
                euridiceScript.StopCoroutine(euridiceScript.RiseFromBelow());
                euridiceScript.StartCoroutine(euridiceScript.Sink());
                
            }
            StopCoroutine(PlaySoundLoop());
        }
    }
    public IEnumerator PlaySoundLoop()
    {
        Debug.Log("EuridiceSound");
        while (true)
        {
            PlaySpawnSound("EuridiceSong");
            yield return new WaitForSeconds(7);
        }
    }
    private void PlaySpawnSound(string playSound)
    {
        if (SoundBank.Instance == null)
            return;

        AudioClip sound = SoundBank.Instance.GetEnemySound(playSound);
        if (sound == null)
        {
            Debug.Log("No Sound");
            return;
        }
        audioSource.PlayOneShot(sound);
    }
}
