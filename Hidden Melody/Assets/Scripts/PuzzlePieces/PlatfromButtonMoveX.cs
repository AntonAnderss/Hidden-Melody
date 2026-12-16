using UnityEngine;
/*
 * Author 
 * Aditional functions added by: Clara Lönnkrans (Objects tagged note being able to collide), fixed its the objects right and not world right inmoveposition
 */
public class PlatfromButtonMoveX : MonoBehaviour
{
    public Rigidbody PlatfromX;
    public float moveDistance = 5f;
    public float moveSpeed = 2f;

    private bool isPressed;
    private Vector3 startPosition;
    private float timer;

    void Start()
    {
        startPosition = PlatfromX.position;
    }

    void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player") || other.CompareTag("Note"))
            isPressed = true;


        if (isPressed || !other.CompareTag("Player"))
            return;

        isPressed = true;

        if (SoundBank.Instance != null)
        {
            AudioClip clip = SoundBank.Instance.GetOtherSound("ButtonPresssed");
            if (clip != null)
                GetComponent<AudioSource>().PlayOneShot(clip);
        }

    }

    void FixedUpdate()
    {
        if (!isPressed)
            return;

        timer += Time.fixedDeltaTime * moveSpeed;

        float x = Mathf.PingPong(timer, moveDistance);
        PlatfromX.MovePosition(startPosition + PlatfromX.transform.right * x);
    }
}