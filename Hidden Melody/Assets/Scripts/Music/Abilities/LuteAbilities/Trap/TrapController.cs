using UnityEngine;

public class TrapController : MonoBehaviour
{
    [SerializeField] private GameObject trapPrefab;
    [SerializeField] private Transform trapSpawnPoint;

    private GameObject currentTrap;

    public void UseTrap()
    {

            PlaceTrap();
        

    }

    private void PlaceTrap()
    {
        if(currentTrap == null)
        currentTrap = Instantiate(trapPrefab,trapSpawnPoint.position,Quaternion.identity);

        Debug.Log("Trap placed");
    }

    private void ActivateTrap()
    {
        TrapObject trap = currentTrap.GetComponent<TrapObject>();

        if (trap != null)
        {
            trap.Activate();
        }

        currentTrap = null;


    }
}