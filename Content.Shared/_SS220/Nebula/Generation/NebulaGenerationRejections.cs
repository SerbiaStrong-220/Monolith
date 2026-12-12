namespace Content.Shared._SS220.Nebula.Generation;

/// <summary>
/// Rejection counters for debugging SS220 nebula generation.
/// </summary>
public record struct NebulaGenerationRejections
{
    public int InvalidSettings;
    public int InvalidShape;
    public int OutOfBounds;
    public int ProtectedArea;
    public int Overlap;
    public int AreaLimit;
}
