using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : SceneManager<CameraManager>
{
    [SerializeField]
    CinemachineConfiner2D confiner;

    [SerializeField]
    CinemachineVirtualCameraBase cinemachineVirtualCamera;

    [SerializeField]
    private List<ZoneConfinerEntry> sceneZones = new();

    [SerializeField]
    private string defaultZoneId = "Zone_Main";
    private readonly Dictionary<string, Collider2D> zoneLookup = new();

    [Serializable]
    public struct ZoneConfinerEntry
    {
        public string zoneId;
        public Collider2D boundingShape;
    }

    protected override void OnAwake()
    {
        if (cinemachineVirtualCamera)
            confiner = cinemachineVirtualCamera.GetComponent<CinemachineConfiner2D>();
        zoneLookup.Clear();

        foreach (var entry in sceneZones)
        {
            if (!string.IsNullOrEmpty(entry.zoneId) && entry.boundingShape != null)
                zoneLookup[entry.zoneId] = entry.boundingShape;
        }
    }

    private void OnEnable()
    {
        if (GameSessionState.Instance != null)
            GameSessionState.Instance.OnZoneChanged += ApplyConfinerForZone;
    }

    private void OnDisable()
    {
        if (GameSessionState.Instance != null)
            GameSessionState.Instance.OnZoneChanged -= ApplyConfinerForZone;
    }

    private void Start()
    {
        string targetZone = !string.IsNullOrEmpty(
            GameSessionState.Instance?.SessionState.activeZoneId
        )
            ? GameSessionState.Instance.SessionState.activeZoneId
            : defaultZoneId;
            Debug.Log("cam zone: " +targetZone);

        if (!string.IsNullOrEmpty(targetZone))
            GameSessionState.Instance?.SetActiveZone(targetZone);

        ApplyConfinerForZone(targetZone);
    }

    public void ChangeScene(Collider2D dest)
    {
        if (confiner == null)
        {
            Debug.LogError("Cinemachine confiner 2d not found");
            return;
        }

        confiner.BoundingShape2D = dest;
        GameSessionState.Instance?.SetActiveZone(dest.name);

    }

    public void SetActiveCinemachineCamera(bool value)
    {
        if (cinemachineVirtualCamera != null)
        {
            cinemachineVirtualCamera.enabled = value;
        }
    }

    public void ApplyConfinerForZone(string zoneId)
    {
        if (confiner == null || string.IsNullOrEmpty(zoneId))
            return;

        if (zoneLookup.TryGetValue(zoneId, out Collider2D shape) && shape != null)
        {
            confiner.BoundingShape2D = shape;
        }
    }
}
