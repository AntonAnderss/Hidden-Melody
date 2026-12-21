using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

/*Author: Clara Lönnkrans
*/
public class Siren : MonoBehaviour
{
    [Header("Projectiles")]
    [SerializeField] private GameObject projectile;
    [SerializeField] private float projectileTime = 2;
    private float projectileTimer = 1f;
    private List<GameObject> projectileList;

    private HealthSystem healthSystem;

    private bool playerSpotted;
    private GameObject player;
    private AudioSource audioSource;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        healthSystem = player.GetComponent<HealthSystem>();
        projectileList = new List<GameObject>();
        audioSource = GetComponent<AudioSource>();
    }
    private void FixedUpdate()
    {
        if(playerSpotted)
        {
            projectileTime += Time.deltaTime;
            if (projectileTime >= projectileTimer)
            {
                projectileTime = 0;
                SpawnProjectiles();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            playerSpotted = true;
            StartSongLoop();
            healthSystem.TickingDown = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerSpotted = false;
            healthSystem.TickingDown = false;
            StopSongLoop();
        }
    }
    private void SpawnProjectiles()
    {
        //Debug.Log("projectile");
        float xPos = Random.Range(-4, 4);
        Vector3 spawnPos = new Vector3(player.transform.position.x + xPos, player.transform.position.y + 4f, 0);
        GameObject spawnedProjectile = Instantiate(projectile, spawnPos, Quaternion.identity);
        LinearProjectile projectileScript = spawnedProjectile.GetComponent<LinearProjectile>();
        projectileScript.direction = -transform.up;
        projectileList.Add(spawnedProjectile);
    }
    public void StartSongLoop()
    {
        if (SoundBank.Instance == null)
            return;

        AudioClip sound = SoundBank.Instance.GetEnemySound("ChoireSong");
        if (sound == null)
        {
            Debug.Log("No Sound");
            return;
        }
        audioSource.clip = sound;
        audioSource.Play();
        audioSource.loop = true;
    }
    public void StopSongLoop()
    {
        if (SoundBank.Instance == null)
            return;

        audioSource.loop = false;
    }


}
