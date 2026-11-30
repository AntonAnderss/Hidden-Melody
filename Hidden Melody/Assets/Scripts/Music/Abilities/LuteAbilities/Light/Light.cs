using UnityEngine;

[CreateAssetMenu(fileName = "Light",menuName = "Music Objects/Lute Abilities/Light")]
public class Light : Ability
{
    public override void Perform()
    {
        if (!Unlocked)
            return;

        GameObject player =GameObject.FindGameObjectWithTag("Player");

        if (player == null)
            return;

        LightAbilityController controller = player.GetComponentInChildren<LightAbilityController>(true);

        if (controller != null)
        {
            controller.ActivateLight();
        }
    }
}