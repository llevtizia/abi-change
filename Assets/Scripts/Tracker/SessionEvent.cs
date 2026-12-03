using MoreMountains.Tools;
using UnityEngine;

public enum SessionEventType
{
    Start,
    End
}

public enum EndSessionReason
{
    Win,
    Lose,
    Quit
}

public struct SessionEvent
{
    public string levelID;
    public SessionEventType type;
    public int score;
    public EndSessionReason reason;

    static SessionEvent e;

    public static void Trigger(string levelID, SessionEventType type, int score, EndSessionReason reason)
    {
        e.levelID = levelID;
        e.type = type;
        e.score = score;
        e.reason = reason;
        MMEventManager.TriggerEvent(e);
    }
}
