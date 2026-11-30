using UnityEngine;

public class FinalBossSpawner : FinalBossTrigger
{
    protected override void OnTriggered() { boss.GetComponent<FinalBoss>().StartBattle(); }
}
