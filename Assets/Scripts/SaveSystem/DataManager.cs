using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DataManager : PersistentManager<DataManager>
{
    [Header("File Storage Config")]
    [SerializeField] string fileNamePrefix;
    [SerializeField] bool useEncryption;
    SaveData saveData = new();
    List<IDataPersistence> dataPersistenceObjects = new();
    FileDataHandler dataHandler;

    protected override void OnAwake()
    {
        dataHandler = new FileDataHandler(Application.persistentDataPath, fileNamePrefix, useEncryption);
        dataPersistenceObjects = FindAllDataPersistenceObjects();
    }

    List<IDataPersistence> FindAllDataPersistenceObjects()
    {
        IEnumerable<IDataPersistence> dataPersistenceObjects = FindObjectsByType<MonoBehaviour>(
                FindObjectsInactive.Include
            )
            .OfType<IDataPersistence>();

        return new List<IDataPersistence>(dataPersistenceObjects);
    }

    public SaveData Save(int slot)
    {
        if (saveData == null)
        {
            Debug.LogWarning(
                "No data was found. A New Game needs to be started before data can be saved."
            );
            return null;
        }
        // call all IPersistableData objects to update saveData
        foreach (IDataPersistence dataPersistenceObj in dataPersistenceObjects)
        {
            dataPersistenceObj.SaveData(ref saveData);
        }
        saveData.saveTime = DateTime.Now.ToBinary();
        dataHandler.Save(saveData, slot);
        return saveData;
    }

    public void Load(int slot)
    {
        // read file -> get savedData
        saveData = dataHandler.Load(slot);
        if (saveData == null) 
        {
            Debug.Log("No data was found. A New Game needs to be started before data can be loaded.");
            return;
        }

        // call all IPersistableData objects to get savedData
        foreach (IDataPersistence dataPersistenceObj in dataPersistenceObjects)
        {
            dataPersistenceObj.LoadData(saveData);
        }
    }

    public void NewGame()
    {
        TextAsset inkJson = Resources.Load<TextAsset>($"Dialogue/main");
        saveData.currentStoryJson = "";
        saveData.saveTime = DateTime.Now.ToBinary();
    }
    public Dictionary<int, SaveData> GetAllSaveData()
    {
        return dataHandler.LoadAllDatas();
    }
}
