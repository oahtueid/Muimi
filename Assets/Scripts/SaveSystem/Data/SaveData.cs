using UnityEngine;

[System.Serializable]
public class SaveData
{
    public string currentStoryJson;
    public long saveTime;
    public DialogueStateData dialogueStateData;
    public SessionStateData sessionStateData;
}
