using UnityEditor;
using UnityEngine;

/*
 * Author: Clara Lönnkrans & Anton Andersson
 * 
*/
public abstract class Enemy : MonoBehaviour
{
    [Header("Values")]
    [SerializeField] protected int hp = 1;
    [SerializeField] protected int damage = 1;

    public void DamagePlayer(Transform player) { player.GetComponent<HealthSystem>().LooseHealth(damage); }
    public virtual void TakeDamage(int hurt)
    {
        hp -= hurt;

        if (hp <= 0)
            KillEnemy();
    }
    protected virtual void KillEnemy()
    {
        //Play death animation
        Destroy(gameObject);
    }

}
