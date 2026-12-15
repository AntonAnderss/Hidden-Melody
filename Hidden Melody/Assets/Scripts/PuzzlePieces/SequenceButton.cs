using UnityEngine;

public class SequenceButton : MonoBehaviour
{
    public GateSequence gate;
    [Range(1, 3)] public int buttonNumber = 1;

    private bool pressedThisLanding;

    private int playerCollidersInside;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || other.isTrigger)
            return;

        playerCollidersInside++;

        if (playerCollidersInside == 1 && gate != null)
        {
            gate.PressButton(buttonNumber);

            if (SoundBank.Instance != null)
            {
                AudioClip clip = SoundBank.Instance.GetOtherSound("ButtonPresssed");

                if (clip != null)
                    GetComponent<AudioSource>().PlayOneShot(clip);
            }
        }



    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && !other.isTrigger
            && playerCollidersInside > 0)
        {
            playerCollidersInside--;
        }
    }
}