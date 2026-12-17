using UnityEngine;

[System.Serializable]
public class SessionStateData
{
    public bool hasSavedPosition;
    public Vector2 playerPosition;
    public Vector2 lastMoveDir = Vector2.down;
    public string activeZoneId;
}