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
            savedTime.text = data.saveTime.ToLongTimeString();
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
            DataManager.Instance.Save(slot);
        }
        else
        {
            DataManager.Instance.Load(slot);
        }
    }
    public int GetSlot()
    {
        return transform.GetSiblingIndex();
    }
}
