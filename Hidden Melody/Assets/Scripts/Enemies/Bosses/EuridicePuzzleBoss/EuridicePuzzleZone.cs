using UnityEngine;

public class EuridicePuzzleZone : MonoBehaviour
{
    [SerializeField] GameObject euridicePrefab;
    private GameObject euridiceSpawned;
    EuridicesGhostPuzzle euridiceScript;
    private int direction;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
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
        }
    }
}
