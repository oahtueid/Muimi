using System;
using UnityEngine;

public class GameSessionState : PersistentManager<GameSessionState>, IDataPersistence
{
    public SessionStateData SessionState { get; private set; } = new();

    public event Action<string> OnZoneChanged;

    public void RecordPlayerPosition(Vector2 position, Vector2 facingDir)
    {
        SessionState.hasSavedPosition = true;
        SessionState.playerPosition = position;
        if (facingDir != Vector2.zero)
            SessionState.lastMoveDir = facingDir.normalized;
    }

    public void SetActiveZone(string zoneId)
    {
        if (string.IsNullOrEmpty(zoneId) || SessionState.activeZoneId == zoneId)
            return;

        SessionState.activeZoneId = zoneId;
        OnZoneChanged?.Invoke(SessionState.activeZoneId);
    }

    public void ClearSession()
    {
        SessionState.hasSavedPosition = false;
        SessionState.playerPosition = Vector2.zero;
        SessionState.lastMoveDir = Vector2.down;
        SessionState.activeZoneId = null;
    }

    public void LoadData(SaveData data)
    {
        if (data == null)
            return;
        SessionState = data.sessionStateData;
        Player.Instance?.RestoreFromSession();
        OnZoneChanged?.Invoke(SessionState.activeZoneId);
    }

    public void SaveData(ref SaveData data)
    {
        data.sessionStateData = SessionState;
        if (Player.Instance != null)
        {
            Vector2 currentPos = Player.Instance.transform.position;
            data.sessionStateData.hasSavedPosition = true;
            data.sessionStateData.playerPosition = currentPos;
            data.sessionStateData.lastMoveDir = SessionState.lastMoveDir;
            data.sessionStateData.activeZoneId = SessionState.activeZoneId;

            RecordPlayerPosition(currentPos, SessionState.lastMoveDir);
            return;
        }
        data.sessionStateData.playerPosition = SessionState.hasSavedPosition
            ? SessionState.playerPosition
            : (Vector2)Player.Instance?.transform.position;
    }
}
