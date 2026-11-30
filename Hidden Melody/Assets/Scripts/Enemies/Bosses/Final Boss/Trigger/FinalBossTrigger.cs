using UnityEngine;

public abstract class FinalBossTrigger : MonoBehaviour
{
    [SerializeField] protected GameObject boss;

    protected void OnTriggerEnter(Collider other)
    {
        if (!ValidateBoss() || other.tag != "Player")
            return;

        OnTriggered();

        Destroy(gameObject);
    }

    protected abstract void OnTriggered();

    protected bool ValidateBoss()
    {
        if (boss != null && boss.TryGetComponent<FinalBoss>(out FinalBoss fb))
            return true;

        Debug.LogError("Final boss isn't defined");
        return false;
    }
}
