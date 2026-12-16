using UnityEngine;

public class SequenceButton : MonoBehaviour
{
    public GateSequence gate;
    [Range(1, 3)] public int buttonNumber = 1;

    private bool pressedThisLanding;

    void OnCollisionEnter(Collision collision)
    {
        CheckLanding(collision);
    }

    void CheckLanding(Collision collision)
    {
        if (pressedThisLanding || gate == null ||
            !collision.gameObject.CompareTag("Player"))
            return;

        pressedThisLanding = true;
        if (SoundBank.Instance != null)
        {
            AudioClip clip = SoundBank.Instance.GetOtherSound("ButtonPresssed");

            if (clip != null)
                SoundBank.Instance.GetComponent<AudioSource>().PlayOneShot(clip);
        }

        gate.PressButton(buttonNumber);
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            pressedThisLanding = false;
    }
}