// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: Lokilife
using Robust.Shared.GameStates;
using Robust.Shared.Serialization;

namespace Content.Shared._SS220.Mining.Components;

[RegisterComponent, NetworkedComponent, Access(typeof(MiningScannerViewerSystem))]
public sealed partial class MiningScannerViewableComponent : Component;

[Serializable, NetSerializable]
public enum MiningScannerVisualLayers : byte
{
    Overlay
}
