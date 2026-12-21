using UnityEngine;

public class PlayMusicState : MonoBehaviour
{
    [SerializeField] private Animator animator;
    private GameObject lyre;
    private GameObject flute;
    private GameObject lute;
    private int fluteID = 0;
    private int lyreID = 2;
    private int luteID = 1;
    private float flutePlayDuration = 4f;
    private float lutePlayDuration = 4f;
    private float playDuration = 2f;

    private float playTimer;
    private void Awake()
    {
        foreach (Transform child in animator.GetComponentsInChildren<Transform>(true))
        {
            if (child.CompareTag("Instrument"))
            {
                if (child.name == "lyre")
                    lyre = child.gameObject;

                else if (child.name == "flute")
                    flute = child.gameObject;

                else if (child.name == "lute")
                    lute = child.gameObject;
            }
        }
    }

    private void Start()
    {
        lyre.SetActive(false);
        flute.SetActive(false);
        lute.SetActive(false);
    }

    public void PlayMusic(int instrumentID)
    {
        StopPlaying();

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
        else if (instrumentID == luteID)
        {
            lute.SetActive(true);
            animator.SetBool("IsPlayingLute", true);
            playTimer = lutePlayDuration;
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
        lute.SetActive(false);

        animator.SetBool("IsPlayingLyre", false);
        animator.SetBool("IsPlayingFlute", false);
        animator.SetBool("IsPlayingLute", false);
        playTimer = 0f;
    }
}