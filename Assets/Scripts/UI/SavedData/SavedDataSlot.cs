using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SavedDataSlot : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI savedTime;

    [SerializeField]
    TextMeshProUGUI savedStory;

    void Start()
    {
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    public void SetData(SaveData data)
    {
        if (data != null)
        {
            savedTime.text = DateTime.FromBinary(data.saveTime).ToLongTimeString();
        }
        else
        {
            savedTime.text = "No data saved";
        }
    }

    void OnClick()
    {
        int slot = GetSlot();
        if (SavedDataMenu.currentAction == SavedDataMenu.DataAction.Save)
        {
            SaveData data = DataManager.Instance.Save(slot);
            SetData(data);
        }
        else
        {
            MenuManager.Instance.Continue();
            DataManager.Instance.Load(slot);
        }
    }
    public int GetSlot()
    {
        return transform.GetSiblingIndex();
    }
}
