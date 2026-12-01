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

    protected override void Awake()
    {
        base.Awake();
        saveSlots = GetComponentsInChildren<SavedDataSlot>();
        Debug.Log("Data slots: " + saveSlots.Length);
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

    void Start()
    {

        // BinarySaveSystem.Load();
        // Debug.Log("Datas: " + BinarySaveSystem.saveDatas.Length);

        // if (BinarySaveSystem.saveDatas != null)
        // {
        //     for (int i = 0; i < saveSlots.Length && i < BinarySaveSystem.saveDatas.Length; i++)
        //     {
        //         saveSlots[i].SetData(BinarySaveSystem.saveDatas[i]);
        //         saveSlots[i].gameObject.SetActive(true);
        //     }
        // }
    }
}
