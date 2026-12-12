// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Content.Shared._SS220.CCVars;
using Content.Shared._SS220.TTS;

namespace Content.Client._SS220.TTS;

// ReSharper disable once InconsistentNaming
public sealed partial class TTSSystem : EntitySystem
{
    private bool _playDifferentRadioTogether = true;
    private bool _playDifferentTalkingTogether = true;

    private void InitializeMetadata()
    {
        _cfg.OnValueChanged(CCVars220.PlayDifferentRadioTogether, x => _playDifferentRadioTogether = x, true);
        _cfg.OnValueChanged(CCVars220.PlayDifferentTalkingTogether, x => _playDifferentTalkingTogether = x, true);
    }

    private void ModifyMetadata(ref TtsMetadata ttsMetadata, EntityUid source)
    {
        switch (ttsMetadata.Kind)
        {
            case TtsKind.Default:
                if (_playDifferentTalkingTogether)
                    ttsMetadata.Subkind = source == EntityUid.FirstUid ? TtsMetadata.NullChannel : GetNetEntity(source).Id.ToString();
                else
                    ttsMetadata.Subkind = TtsMetadata.NullChannel;

                break;

            case TtsKind.Whisper:
                if (_playDifferentTalkingTogether)
                    ttsMetadata.Subkind = source == EntityUid.FirstUid ? TtsMetadata.NullChannel : GetNetEntity(source).Id.ToString();
                else
                    ttsMetadata.Subkind = TtsMetadata.NullChannel;

                break;

            case TtsKind.Radio:
                if (!_playDifferentRadioTogether)
                    ttsMetadata.Subkind = TtsMetadata.NullChannel;

                break;

            case TtsKind.Telepathy:
                if (!_playDifferentRadioTogether)
                    ttsMetadata.Subkind = TtsMetadata.NullChannel;

                break;
        }
    }
}
