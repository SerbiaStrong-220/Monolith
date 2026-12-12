using Robust.Shared.Serialization;

namespace Content.Shared._SS220.Mining.AutoMining;

[Serializable, NetSerializable]
public readonly record struct BulkAutoMiningTargetState(NetEntity Grid, string? Name);
