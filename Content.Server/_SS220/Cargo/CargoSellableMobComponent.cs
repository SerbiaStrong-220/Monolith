// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
namespace Content.Server._SS220.Cargo;

/// <summary>
/// Allows cargo to sell an operational NPC as equipment, provided it has no player or mind.
/// Does not bypass cargo blacklists or the checks on its contents.
/// </summary>
[RegisterComponent]
public sealed partial class CargoSellableMobComponent : Component;
