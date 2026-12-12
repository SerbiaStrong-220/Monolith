// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: Lokilife
using Robust.Shared.GameStates;

namespace Content.Shared._SS220.Gimmicks.Pheromones;

[RegisterComponent, NetworkedComponent]
public sealed partial class PheromonesComponent : Component
{
    [DataField]
    public Color Color = Color.Yellow;

    [DataField]
    public string Text;

    /// <summary>
    /// Whether or not this entity can be seen by those who cant read pheromones
    /// </summary>
    [DataField]
    public bool Hidden = false;

    [DataField]
    public Color? OldSpriteColor;
}
