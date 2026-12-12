// (c) SS220 Team
namespace Content.Shared._SS220.ShipArmor;

/// <summary>
/// Marker for ship armor that is currently regenerating.
/// Update only enumerates this sparse set — full-charge blocks stay out of the loop.
/// </summary>
[RegisterComponent]
public sealed partial class ActiveShipArmorComponent : Component;
