using System.Collections.Generic;
using UnityEngine;

public class CameraRotationZone : MonoBehaviour
{
    private static readonly List<CameraRotationZone> zones = new List<CameraRotationZone>();

    public Vector2 size = new Vector2(30f, 16f);
    public float rotationAngle = 25f;
    public float lerpSpeed = 3f;

    public static CameraRotationZone Find(Vector2 point)
    {
        foreach (CameraRotationZone zone in zones)
        {
            Rect area = new Rect((Vector2)zone.transform.position - zone.size * 0.5f, zone.size);
            if (area.Contains(point))
                return zone;
        }
        return null;
    }

    private void OnEnable()
    {
        zones.Add(this);
    }

    private void OnDisable()
    {
        zones.Remove(this);
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(transform.position, size);
    }
}
