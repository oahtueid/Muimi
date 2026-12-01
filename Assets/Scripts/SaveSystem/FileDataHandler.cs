using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class FileDataHandler
{
    string dataDirPath = "saves";
    string dataFilenamePrefix = "data_";
    bool useEncryption = false;

    [SerializeField]
    string encryptionKey = "hoshino";

    public FileDataHandler(string dataDirPath, string dataFilenamePrefix, bool useEncryption)
    {
        this.dataDirPath = dataDirPath;
        this.dataFilenamePrefix = dataFilenamePrefix;
        this.useEncryption = useEncryption;
    }

    public void Save(SaveData data, int slot)
    {
        string fullPath = GetFullSaveDataPath(slot);

        try
        {
            // create the directory the file will be written to if it doesn't already exist
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            // serialize the C# game data object into Json
            string dataToStore = JsonUtility.ToJson(data, true);

            // optionally encrypt the data
            if (useEncryption)
            {
                dataToStore = EncryptDecrypt(dataToStore);
            }

            // write the serialized data to the file
            using (FileStream stream = new FileStream(fullPath, FileMode.Create))
            {
                using (StreamWriter writer = new StreamWriter(stream))
                {
                    writer.Write(dataToStore);
                }
            }

            // verify the newly saved file can be loaded successfully
            SaveData verifiedGameData = Load(slot);
            if (verifiedGameData == null)
            {
                throw new Exception(
                    "Save file could not be verified."
                );
            }
        }
        catch (Exception e)
        {
            Debug.LogError(
                "Error occured when trying to save data to file: " + fullPath + "\n" + e
            );
        }
    }

    public SaveData Load(int slot)
    {
        string fullPath = GetFullSaveDataPath(slot);
        SaveData loadedData = null;
        if (File.Exists(fullPath))
        {
            try
            {
                // load the serialized data from the file
                string dataToLoad = "";
                using (FileStream stream = new FileStream(fullPath, FileMode.Open))
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        dataToLoad = reader.ReadToEnd();
                    }
                }

                // optionally decrypt the data
                if (useEncryption)
                {
                    dataToLoad = EncryptDecrypt(dataToLoad);
                }

                // deserialize the data from Json back into the C# object
                loadedData = JsonUtility.FromJson<SaveData>(dataToLoad);
            }
            catch (Exception e)
            {
                Debug.LogError(
                    "Error occured when trying to load file at path: "
                        + fullPath
                        + "\n"
                        + e
                );
            }
        }
        return loadedData;
    }
    string GetFullSaveDataPath(int slot)
    {
        return Path.Combine(dataDirPath, $"{dataFilenamePrefix}{slot}");
    }

    string EncryptDecrypt(string data)
    {
        string modifiedData = "";
        for (int i = 0; i < data.Length; i++)
        {
            modifiedData += (char)(data[i] ^ encryptionKey[i % encryptionKey.Length]);
        }
        return modifiedData;
    }

    public Dictionary<int, SaveData> LoadAllDatas()
    {
        Dictionary<int, SaveData> dataDictionary = new();

        IEnumerable<FileInfo> fileInfos = new DirectoryInfo(dataDirPath).EnumerateFiles();
        foreach (FileInfo fileInfo in fileInfos)
        {
            string fullPath = fileInfo.Name;
            string numberPart = fullPath.Substring(dataFilenamePrefix.Length);

            // load the game data for this slot and put it in the dictionary
            if (int.TryParse(numberPart, out int slot))
            {
                SaveData saveData = Load(slot);
                // defensive programming - ensure the slot data isn't null,
                // because if it is then something went wrong and we should let ourselves know
                if (saveData != null)
                {
                    dataDictionary.Add(slot, saveData);
                }
                else
                {
                    Debug.LogError(
                        "Tried to load profile but something went wrong. Slot: " + slot
                    );
                }
            }
        }

        return dataDictionary;
    }
}
