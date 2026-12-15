using UnityEngine;

public class PlayMusicState : MonoBehaviour
{
    [SerializeField] private Animator animator;
    private int lyreID = 2;
    [SerializeField] private float playDuration = 2f;
    [SerializeField] private GameObject lyre;
    [SerializeField] private GameObject flute;
    private int fluteID = 0;
    [SerializeField] private float flutePlayDuration = 4f;

    private float playTimer;

    private void Start()
    {
        lyre.SetActive(false);
        flute.SetActive(false);
    }

    public void PlayMusic(int instrumentID)
    {
        if (instrumentID == lyreID)
        {
            lyre.SetActive(true);

            animator.SetBool("IsPlayingLyre", true);
            playTimer = playDuration;
        }
        else if (instrumentID == fluteID)
        {
            flute.SetActive(true);
            animator.SetBool("IsPlayingFlute", true);
            playTimer = flutePlayDuration;
        }
    }

    private void Update()
    {
        if (playTimer <= 0f)
            return;

        playTimer -= Time.deltaTime;

        if (playTimer <= 0f)
            StopPlaying();
    }

    private void StopPlaying()
    {
        lyre.SetActive(false);
        flute.SetActive(false);

        animator.SetBool("IsPlayingLyre", false);
        animator.SetBool("IsPlayingFlute", false);
        playTimer = 0f;
    }
}