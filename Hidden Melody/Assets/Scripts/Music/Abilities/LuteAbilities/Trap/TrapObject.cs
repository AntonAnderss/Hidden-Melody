using UnityEngine;

public class TrapObject : MonoBehaviour
{
    [SerializeField] int damage = 1;
    public int Damage { get { return damage; } }

    private void Awake()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        Collider playerCollider = player.GetComponent<Collider>();
        Collider trapCollider = GetComponent<Collider>();

        Physics.IgnoreCollision(trapCollider, playerCollider);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag != "KillableEnemy")
            return;

        Debug.Log("Found Enemy");

        if(collision.gameObject.TryGetComponent<Enemy>(out Enemy e))
        {
            e.TakeDamage(damage);
            Destroy(gameObject);
        }
        else
        {
            Debug.LogError("Doesnt find Enemy script");
        }
    }
}