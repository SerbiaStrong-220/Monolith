using Content.Shared._Mono.ShipGuns;
using Robust.Shared.GameStates;

namespace Content.Shared._SS220.Weapons.Hardpoints;

/// <summary>
/// A ship weapon mounting point. Compatibility is checked on its grid tile when a weapon fires.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
[ComponentProtoName("ExodusHardpoint")] // Compatibility with serialized ship maps.
public sealed partial class SS220HardpointComponent : Component
{
    /// <summary>
    /// Weapon class supported by this platform. Universal platforms accept every class.
    /// </summary>
    [DataField, AutoNetworkedField]
    public SS220HardpointClass Class = SS220HardpointClass.Ballistic;

    /// <summary>
    /// Largest weapon mount size supported without a firing rate penalty.
    /// </summary>
    [DataField, AutoNetworkedField]
    public ShipGunClass Size = ShipGunClass.Medium;
}
