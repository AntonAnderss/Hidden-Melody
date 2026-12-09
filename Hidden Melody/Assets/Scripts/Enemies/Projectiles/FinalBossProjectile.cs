using UnityEngine;
using UnityEngine.UIElements;

public class FinalBossProjectile : MonoBehaviour
{
    private Rigidbody Rigidbody { get {  return GetComponent<Rigidbody>(); }  }
    private Vector3 Position {  get { return transform.position; }}

    [Header("Damage")]
    [SerializeField] private int damage = 10;
    public int Damage {  get { return damage; } }

    [Header("Moving")]
    [SerializeField]float speed = 5.0f;
    [SerializeField] Vector3 target;
    [SerializeField] Vector3 direction;
    public Vector3 Direction { get { return direction; } }

    public void SetTarget(Vector3 target)
    {
        this.target = target;
        direction = (target - transform.position).normalized;
    }


    private void FixedUpdate()
    {
        // Removes projectile if there is no target doesn't exist
        if(target == null)
        {
            Destroy(gameObject);
            return;
        } 

        // Checks if the projectile has gone past target position
        if(Mathf.Abs(target.x - Position.x) < 0.1
          &&
          Mathf.Abs(target.y - Position.y) < 0.1)
        {
            Destroy(gameObject);
            return;
        }

        // Moves projectile towards target
        Rigidbody.linearVelocity = direction * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Sheild")
            Destroy(gameObject);

        if(other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<HealthSystem>().LooseHealth(Damage);
            Destroy(gameObject);
        }
    }
}
