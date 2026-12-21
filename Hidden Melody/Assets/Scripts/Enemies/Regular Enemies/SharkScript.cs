using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

/*Author: Clara Lönnkrans
*/
public class SharkScript : MonoBehaviour
{
    [SerializeField] float speed = 4f;
    private GameObject player;
    private HealthSystem healthSystem;
    private PlayerMovement playerMovement;
    private float damage = 10;
    private Vector3 startPos;
    [SerializeField] float jumpHeight = 4;
    private bool isJumping = false;
    private AudioSource audioSource;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        healthSystem = player.GetComponent<HealthSystem>();
        playerMovement = player.GetComponent<PlayerMovement>();
        startPos = transform.position;
        audioSource = GetComponent<AudioSource>();
    }
    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            //Debug.Log("Player in shark");
            if (playerMovement.IsGrounded == false && isJumping == false)
            {
                isJumping = true;
                StartCoroutine(JumpUp());
            }
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            PlayBiteSound();
            healthSystem.LooseHealth(damage);
        }
    }
    private IEnumerator JumpDown()
    {
        transform.rotation = Quaternion.Euler(90, 0, 0);
        while (transform.position.y > startPos.y - 2)
        {
            transform.position += new Vector3(0, -speed * Time.deltaTime, 0);
            yield return null;
        }
        StartCoroutine(SwimUp());
    }
    private IEnumerator JumpUp()
    {
        transform.rotation = Quaternion.Euler(-90, 0, 0);
        while (transform.position.y < startPos.y + jumpHeight)
        {
            transform.position += new Vector3(0, speed * Time.deltaTime, 0);
            yield return null;
        }
        StartCoroutine(JumpDown());
    }
    private IEnumerator SwimUp()
    {
        transform.rotation = Quaternion.Euler(-90, 0, 0);
        while (transform.position.y < startPos.y)
        {
            transform.position += new Vector3(0, speed * Time.deltaTime, 0);
            yield return null;
        }
        isJumping = false;
    }
    private void PlayBiteSound()
    {
        if (SoundBank.Instance == null)
            return;

        AudioClip sound = SoundBank.Instance.GetEnemySound("Bite");
        if (sound == null)
        {
            Debug.Log("No Sound");
            return;
        }
        audioSource.PlayOneShot(sound);
    }
}
