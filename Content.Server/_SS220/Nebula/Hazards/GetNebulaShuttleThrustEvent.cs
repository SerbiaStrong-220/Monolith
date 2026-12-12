namespace Content.Server._SS220.Nebula.Hazards;

[ByRefEvent]
public record struct GetNebulaShuttleThrustEvent(
    EntityUid ShuttleUid,
    int HorizontalDirectionIndex,
    int VerticalDirectionIndex,
    float HorizontalThrust,
    float VerticalThrust);
