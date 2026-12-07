using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class AbilityUnlockUI : MonoBehaviour
{
    [SerializeField] private GameObject abilityPanel;
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private Ability[] abilities;
    [SerializeField] private float showTime = 3f;

    private void Start()
    {
        abilityPanel.SetActive(false);
    }

    public void ShowAbility(string abilityName)
    {
        foreach (Ability ability in abilities)
        {
            if (ability.Name == abilityName)
            {
                
                abilityPanel.SetActive(true);

                
                videoPlayer.clip = ability.abilityPreview;
                videoPlayer.Play();

                StartCoroutine(CloseAfterTime());

                return;
            }
        }
    }

    private IEnumerator CloseAfterTime()
    {
        yield return new WaitForSeconds(showTime);

        Close();
    }

    public void Close()
    {
        videoPlayer.Stop();
        abilityPanel.SetActive(false);
    }
}