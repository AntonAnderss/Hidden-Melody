using UnityEngine;

public class FightPhaseTriggger : FinalBossTrigger
{
    protected override void OnTriggered()
    {
        if(boss.GetComponent<FinalBoss>().CurrentPhase == FinalBossPhase.Chase)
            boss.GetComponent<FinalBoss>().StartFight();
    }
}
