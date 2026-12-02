using UnityEngine;

public interface IDataPersistence
{
    public void SaveData(ref SaveData data);
    public void LoadData(SaveData data);
}
