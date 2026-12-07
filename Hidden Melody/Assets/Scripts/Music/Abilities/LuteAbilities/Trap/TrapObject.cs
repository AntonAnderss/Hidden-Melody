using UnityEngine;

public class TrapObject : MonoBehaviour
{
    [SerializeField] private float launchForce = 5f;
    [SerializeField] private float trapTimer;
    TrapController controller;
    private Rigidbody rb;

    private void Awake()
    {

        rb = GetComponent<Rigidbody>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        Collider playerCollider = player.GetComponent<Collider>();
        Collider trapCollider = GetComponent<Collider>();

        Physics.IgnoreCollision(trapCollider, playerCollider);
        Destroy(gameObject, trapTimer);


    }

    public void Activate()
    {

        rb.linearVelocity = Vector3.zero;

        rb.AddForce(Vector3.up * launchForce, ForceMode.Impulse);

    }
    private void OnCollisionEnter(Collision collision)
    {
        WildBoar boar = null;
        if (collision.gameObject.TryGetComponent<WildBoar>(out boar))
        {
            boar.KillEnemy();
        }
    }
}