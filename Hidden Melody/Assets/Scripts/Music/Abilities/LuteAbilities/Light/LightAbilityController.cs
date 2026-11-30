using System.Collections;
using UnityEngine;

public class LightAbilityController : MonoBehaviour
{
    [SerializeField] private GameObject lightArea;
    [SerializeField] private float duration = 8f;
    [SerializeField] private float rotationSpeed = 40f;

    private Coroutine lightCoroutine;
    private bool lightActive = false;

    private void Start()
    {
        lightArea.SetActive(false);
    }

    private void Update()
    {
        if (!lightActive)
            return;

        lightArea.transform.Rotate(0f,0f,rotationSpeed * Time.deltaTime);
    }

    public void ActivateLight()
    {
        if (lightCoroutine != null)
            StopCoroutine(lightCoroutine);

        lightCoroutine = StartCoroutine(LightDuration());
    }

    private IEnumerator LightDuration()
    {
        lightActive = true;
        lightArea.SetActive(true);

        yield return new WaitForSeconds(duration);

        lightActive = false;
        lightArea.SetActive(false);

        lightCoroutine = null;
    }
}