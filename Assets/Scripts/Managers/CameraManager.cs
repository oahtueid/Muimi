using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : PersistentManager<CameraManager>, IDataPersistence
{
    [SerializeField]
    CinemachineConfiner2D confiner;
    [SerializeField]
    CinemachineVirtualCameraBase cinemachineVirtualCamera;
    void Awake()
    {
        if(cinemachineVirtualCamera)
        confiner = cinemachineVirtualCamera.GetComponent<CinemachineConfiner2D>();
    }

    public void ChangeScene(Vector2 pos, Collider2D dest)
    {
        if (confiner == null)
        {
            Debug.LogError("Cinemachine confiner 2d not found");
        }

        // cinemachineVirtualCamera.transform.position = pos;
        confiner.BoundingShape2D = dest;
    }

    public void SetActiveCinemachineCamera(bool value)
    {
        if (cinemachineVirtualCamera == null)
        {
            Debug.LogError("Cinemachine not found");
        }
        cinemachineVirtualCamera.enabled = value;
    }

    public void SaveData(ref SaveData data)
    {
        data.cameraConfiner = confiner.BoundingShape2D;
    }

    public void LoadData(SaveData data)
    {
        confiner.BoundingShape2D = data.cameraConfiner;
    }
}
