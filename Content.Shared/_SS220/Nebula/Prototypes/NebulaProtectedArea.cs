using System.Numerics;

namespace Content.Shared._SS220.Nebula.Prototypes;

/// <summary>
/// Circular area that SS220 nebula generation must not touch.
/// </summary>
public readonly record struct NebulaProtectedArea(Vector2 Position, float Radius);
