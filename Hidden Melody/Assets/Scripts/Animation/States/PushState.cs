using UnityEngine;

public class PushState : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger hit: " + other.gameObject.name);

        if (other.CompareTag("Pushable"))
        {
            Debug.Log("Pushable object detected");

            animator.SetBool("IsPushing", true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Pushable"))
        {
            animator.SetBool("IsPushing", false);
        }
    }
}