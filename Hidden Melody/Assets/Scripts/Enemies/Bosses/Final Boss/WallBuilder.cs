using UnityEngine;

public class WallBuilder : MonoBehaviour
{
    [Header("Wall")]
    [SerializeField] float top;
    [SerializeField] float bottom;
    float WallSize { get { return top - bottom; } }


    [Header("Array Related")]
    [SerializeField] int wallIndex = 0;
    [SerializeField] float[] xPositions;
    float CurrentX {  get { return xPositions[wallIndex]; }}
    [SerializeField] float[] holePositions; 
    float CurrentHolePosition { get { return holePositions[wallIndex]; } }
    [SerializeField] float[] holeProcentages; //Between 1 - 100, procentage of where the hole will be
    float CurrentHoleProcentage { get { return holeProcentages[wallIndex]; } }

    void Start() { wallIndex = 0; }

    // Move wall index to an argument
    public bool TryBuildNextWall()
    {
        if(GetComponent<FinalBoss>() == null || GetComponent<FinalBoss>().CurrentPhase != FinalBossPhase.Chase)
            return false;

        BuildNextWall();
        return true;
    }

    public void BuildNextWall()
    {
        RemoveWall();
        BuildWall();

        wallIndex++;
    }

    /* Wall handling */
    void BuildWall()
    {
        float holePlacementProcentage = CurrentHolePosition / 100.0f;

        // Define hole
        float holeY = Mathf.Lerp(bottom, this.top, holePlacementProcentage);
        float holeSize = WallSize * CurrentHoleProcentage;

        //Build top wall
        float topWallBottom = holeY + (holeSize / 2.0f);
        float topWallMiddle = (this.top + topWallBottom) / 2.0f;
        GameObject topWall = BuildWallPiece(CurrentX, topWallMiddle, this.top, topWallBottom);

        //Build bottom wall
        float bottomWalltop = holeY - (holeSize / 2.0f);
        float bottomWallMiddle = (bottomWalltop + bottom) / 2.0f;
        GameObject bottomWall = BuildWallPiece(CurrentX, bottomWallMiddle, bottomWalltop, bottom);
    }

    void RemoveWall()
    {
        GameObject[] walls = GameObject.FindGameObjectsWithTag("WallPiece");

        for (int i = 0; i < walls.Length; i++)
            if (walls[i] != null)
                Destroy(walls[i]);
    }

    GameObject BuildWallPiece(float x, float y, float top, float bottom)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.transform.position = new Vector3(CurrentX, y, 0);
        wall.transform.rotation = Quaternion.identity;
        wall.transform.localScale = new Vector3(1, top - bottom, 1);
        wall.tag = "WallPiece";
        wall.name = "Wall piece";

        return wall;
    }
}
