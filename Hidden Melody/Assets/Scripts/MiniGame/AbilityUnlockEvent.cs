using UnityEngine;

/* Changes made by: Anton
 * Stopped minigame from being able to be played if the ability is unlocked or if it is already in progress
 */
public class AbilityUnlockEvent : MonoBehaviour
{
    [SerializeField] private MiniGame miniGame;
    private Ability currentAbility;

    private bool waitingForMiniGame = false;

    public void StartAbilityMiniGame(Ability ability)
    {
        currentAbility = ability;

        if (currentAbility.Unlocked || waitingForMiniGame)
            return;

        HitCombination combination = CreateCombinations.GetCombination(ability.Name);
        if(combination == null)
        {
            Debug.LogError("Combination could not be found for minigame");
            return;
        }

        miniGame.StartMiniGame(combination);

        waitingForMiniGame = true;
    }

    private void Update()
    {
        if(waitingForMiniGame && miniGame.minigameCompleted)
        {
            currentAbility.Unlock();
            waitingForMiniGame = false;
        }
    }
}
