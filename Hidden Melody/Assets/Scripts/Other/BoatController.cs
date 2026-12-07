using UnityEngine;

public class BoatController : MonoBehaviour
{
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 3f;

    private int currentWaypoint = 0;
    private bool moving = false;

    private void Update()
    {
        if (!moving || currentWaypoint >= waypoints.Length)
            return;

        Transform target = waypoints[currentWaypoint];

        // Move towards next point
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            moveSpeed * Time.deltaTime
        );

        // Rotate towards next point
        Vector3 direction = target.position - transform.position;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime);
        }

        // Reached waypoint
        if (Vector3.Distance(transform.position, target.position) < 0.2f)
        {
            currentWaypoint++;
        }
    }

    public void StartMoving()
    {
        currentWaypoint = 0;
        moving = true;
    }
}