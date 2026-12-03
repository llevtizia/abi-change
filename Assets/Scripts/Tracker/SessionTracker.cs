using System;
using System.Collections.Generic;
using MoreMountains.Tools;
using UnityEngine;

public class SessionTracker : MMPersistentSingleton<SessionTracker>, MMEventListener<SessionEvent>
{
    [SerializeField] List<SessionData> _datas;
    SessionData _currentSession;

    protected override void Awake()
    {
        base.Awake();

        if (_instance != this) return;

        this.MMEventStartListening();

        _datas = new List<SessionData>();
    }

    void OnDestroy()
    {
        this.MMEventStopListening();
    }

    void CreateNewSessionData()
    {
        _currentSession = new SessionData();
    }

    void SaveSessionData(SessionEvent e)
    {
        _currentSession.levelID = e.levelID;
        _currentSession.type = e.type;
        _currentSession.score = e.score;
        _currentSession.reason = e.reason;
        _datas.Add(_currentSession);
    }


    public void OnMMEvent(SessionEvent eventType)
    {
        switch (eventType.type)
        {
            case SessionEventType.Start:
                CreateNewSessionData();
                break;
            case SessionEventType.End:
                SaveSessionData(eventType);
                break;
        }
    }
}

[Serializable]
public class SessionData
{
    public string levelID;
    public SessionEventType type;
    public int score;
    public EndSessionReason reason;
}