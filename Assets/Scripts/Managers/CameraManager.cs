using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : PersistentManager<CameraManager>
{
    [SerializeField]
    CinemachineConfiner2D confiner;
    [SerializeField]
    CinemachineVirtualCameraBase cinemachineVirtualCamera;
    void Awake()
    {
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
}
