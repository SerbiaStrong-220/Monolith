// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Content.Shared._SS220.CCVars;
using Content.Shared._SS220.TTS;
using Robust.Shared.Audio;

namespace Content.Client._SS220.TTS;

// ReSharper disable once InconsistentNaming
public sealed partial class TTSSystem : EntitySystem
{
    internal float VolumeAnnounce = 0f;
    internal EntityUid AnnouncementUid = EntityUid.FirstUid;

    private void InitializeAnnounces()
    {
        _cfg.OnValueChanged(CCVars220.TTSAnnounceVolume, OnTtsAnnounceVolumeChanged, true);
        _ttsManager.PlayAnnounceTtsReceived += OnAnnounceTtsPlay;
    }

    private void ShutdownAnnounces()
    {
        _cfg.UnsubValueChanged(CCVars220.TTSAnnounceVolume, OnTtsAnnounceVolumeChanged);
        _ttsManager.PlayAnnounceTtsReceived -= OnAnnounceTtsPlay;
    }

    private void OnAnnounceTtsPlay(MsgPlayAnnounceTts msg)
    {
        // Early creation of entities can lead to crashes, so we postpone it as much as possible
        if (AnnouncementUid == EntityUid.Invalid)
            AnnouncementUid = Spawn(null);

        var volume = AdjustVolume(TtsKind.Announce);

        var audioParams = AudioParams.Default.WithVolume(volume);

        if ((msg.PlayAudioMask & AudioWithTTSPlayOperation.PlayAudio) == AudioWithTTSPlayOperation.PlayAudio)
            PlaySoundQueued(AnnouncementUid, msg.AnnouncementSound, new(TtsKind.Announce, ""), true);

        if ((msg.PlayAudioMask & AudioWithTTSPlayOperation.PlayTTS) == AudioWithTTSPlayOperation.PlayTTS)
            QueuePlayTts(msg.Data, new(TtsKind.Announce, ""), AnnouncementUid, audioParams, true);
    }

    private void OnTtsAnnounceVolumeChanged(float volume)
    {
        VolumeAnnounce = volume;
    }
}
