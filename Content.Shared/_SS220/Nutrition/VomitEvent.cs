using Content.Shared.Chemistry.Components;

namespace Content.Shared._SS220.Nutrition;

/// <summary>Allows effects to contribute to the vomit solution before it spills.</summary>
[ByRefEvent]
public readonly record struct VomitEvent(Solution Solution);
