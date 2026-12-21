using System.Collections;
using UnityEngine;

public class BurnableObject : MonoBehaviour
{
    [SerializeField] private GameObject fireEffectPrefab;
    [SerializeField] private float destroyDelay = 1f;

    private bool burning = false;

    public void Ignite()
    {
        if (burning)
            return;

        burning = true;

        if (fireEffectPrefab != null)
        {
            GameObject fireEffect = Instantiate(fireEffectPrefab,transform.position,Quaternion.identity);

            ParticleSystem ps = fireEffect.GetComponentInChildren<ParticleSystem>();

            if (ps != null)
                ps.Play(); 

            
            Destroy(fireEffect, 3f);
        }

        //Debug.Log(gameObject.name + " started burning");

        StartCoroutine(Burn());
    }

    private IEnumerator Burn()
    {
        yield return new WaitForSeconds(destroyDelay);

        Destroy(gameObject);
    }
}