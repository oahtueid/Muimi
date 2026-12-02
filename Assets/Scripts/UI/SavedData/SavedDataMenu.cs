using System.Collections.Generic;
using UnityEngine;

public class SavedDataMenu : MenuUI
{
    SavedDataSlot[] saveSlots;
    public static DataAction currentAction = DataAction.Load;

    public enum DataAction
    {
        Save,
        Load,
    }

    protected override void OnAwake()
    {
        saveSlots = GetComponentsInChildren<SavedDataSlot>();
    }
    public override void OnOpen()
    {

        // load all of the profiles that exist
        Dictionary<int, SaveData> saveDatas = DataManager.Instance.GetAllSaveData();

        foreach (SavedDataSlot saveSlot in saveSlots) 
        {
            saveDatas.TryGetValue(saveSlot.GetSlot(), out SaveData saveData);
            saveSlot.SetData(saveData);
        }
    }
}
