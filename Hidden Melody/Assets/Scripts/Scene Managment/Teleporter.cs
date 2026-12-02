using UnityEngine;

public class Teleporter : MonoBehaviour
{
    [SerializeField] SceneHandler sceneHandler;
    [SerializeField] Level teleportTo;

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            sceneHandler.ChangeScene(teleportTo);
        }
    }
}
