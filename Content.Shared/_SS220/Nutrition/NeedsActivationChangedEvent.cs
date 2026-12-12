namespace Content.Shared._SS220.Nutrition;

/// <summary>Refreshes derived metabolic rates when a body's needs are suspended or activated.</summary>
[ByRefEvent]
public readonly record struct NeedsActivationChangedEvent;
