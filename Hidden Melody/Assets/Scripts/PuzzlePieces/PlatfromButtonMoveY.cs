using UnityEngine;
/*
 * Author
 * Aditional functions added by: Clara Lönnkrans (Objects tagged note being able to collide)
 */
public class PlatfromButtonMoveY : MonoBehaviour
{
    public Rigidbody PlatfromX;
    public float moveDistance = 5f;
    public float moveSpeed = 2f;

    private bool isPressed;
    private Vector3 startPosition;
    private float timer;

    void Start()
    {
        PlatfromX.isKinematic = true;

        Vector3 position = PlatfromX.position;
        position.z = 0f;
        PlatfromX.position = position;

        startPosition = position;
    }

    void OnTriggerEnter(Collider other)
    {
        if (isPressed)
            return;

        if (other.CompareTag("Player") || other.CompareTag("Note"))
        {
            isPressed = true;

            // Pressbutotn sound 
            if (SoundBank.Instance != null)
            {
                AudioClip clip = SoundBank.Instance.GetOtherSound("ButtonPresssed");

                if (clip != null)
                    GetComponent<AudioSource>().PlayOneShot(clip);
            }
        }
    }
    void FixedUpdate()
    {
        if (!isPressed || moveDistance <= 0f)
            return;


        timer += Time.fixedDeltaTime * moveSpeed;

        //float y = Mathf.PingPong(timer, moveDistance);
        float t = Mathf.PingPong(timer / moveDistance, 1f);
        float y = Mathf.SmoothStep(0f, moveDistance, t);

        PlatfromX.MovePosition(startPosition + Vector3.up * y);
    }
}