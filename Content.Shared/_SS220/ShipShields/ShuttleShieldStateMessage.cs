using Robust.Shared.Serialization;

namespace Content.Shared._SS220.ShipShields;

[Serializable, NetSerializable]
public sealed class ShuttleShieldStateMessage(ShipShieldState? state) : BoundUserInterfaceMessage
{
    public ShipShieldState? State { get; } = state;
}
