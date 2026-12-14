using UnityEngine;

[System.Serializable]
public class SaveData
{
    public string currentStoryJson;
    public long saveTime;
    public DialogueStateData dialogueStateData;
    public Vector2 playerPosition;
    public Collider2D cameraConfiner;
}
