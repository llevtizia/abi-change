using MoreMountains.Tools;
using UnityEngine;

public class SongPlayer : MMSingleton<SongPlayer>
{
    [SerializeField] AudioClip song;

    static int _counter = 0;

    int _id;

    MMSoundManagerPlayOptions _options;

    protected override void Awake()
    {
        _options = MMSoundManagerPlayOptions.Default;
        _options.MmSoundManagerTrack = MMSoundManager.MMSoundManagerTracks.Music;
        _options.ID = _counter++;
        _options.Loop = true;
        _options.Persistent = true;
        base.Awake();
    }

    void Start()
    {
        MMSoundManagerSoundPlayEvent.Trigger(song, _options);
    }

    void OnDestroy()
    {
        MMSoundManagerSoundFadeEvent.Trigger(MMSoundManagerSoundFadeEvent.Modes.PlayFade, _options.ID, 0.2f, 0f, MMTweenType.DefaultEaseInCubic);
    }

}
