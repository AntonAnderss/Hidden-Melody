using UnityEngine;

public class KrakenTrigger : MonoBehaviour
{
    [SerializeField] private GameObject kraken;

    private void Start()
    {
        if (kraken != null)
        {
            kraken.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && kraken != null)
        {
            kraken.SetActive(true);
            //if (TryGetComponent<Collider>(out var col))
            //{
            //    col.enabled = false;
            //}
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && kraken != null)
        {
             kraken.SetActive(false);
        }
    }
}