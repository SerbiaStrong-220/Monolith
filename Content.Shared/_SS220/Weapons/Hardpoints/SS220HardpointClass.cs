using Robust.Shared.Serialization;

namespace Content.Shared._SS220.Weapons.Hardpoints;

/// <summary>
/// Mechanical mount compatibility, independent of the gunnery console's weapon categories.
/// </summary>
[Serializable, NetSerializable]
public enum SS220HardpointClass : byte
{
    Ballistic,
    Energy,
    Missile,
    Universal,
}
