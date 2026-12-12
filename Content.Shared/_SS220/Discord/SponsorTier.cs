// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Robust.Shared.Serialization;

namespace Content.Shared._SS220.Discord;

[Serializable, NetSerializable]
public enum SponsorTier
{
    None,

    Developer,
    Spriter,
    QA,
    Mapper,
    WikiEdit,
    LoreEdit,
    Moderator,
    Administrator,
    Mentor,
    SeniorDevTeam,
    HeadDeveloper,

    // Тиры подписок должны идти в конце, для упрощения вычисления лучшего уровня поддержки.
    Shlopa,
    BigShlopa,
    HugeShlopa,
    GoldenShlopa,
    CriticalMassShlopa,
}
