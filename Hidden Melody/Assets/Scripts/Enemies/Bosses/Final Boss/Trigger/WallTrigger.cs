using UnityEngine;

public class WallTrigger : FinalBossTrigger
{
    protected override void OnTriggered()
    {
        if (!boss.GetComponent<WallBuilder>().TryBuildNextWall())
            Debug.LogError("Couldn't build wall");
    }
}
