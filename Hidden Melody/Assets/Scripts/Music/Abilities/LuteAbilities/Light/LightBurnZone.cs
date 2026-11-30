using UnityEngine;

public class LightBurnZone : MonoBehaviour
{
    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Burnable"))
            return;

        BurnableObject burnable = other.GetComponent<BurnableObject>();

        if (burnable != null)
            burnable.Ignite();
    }
}