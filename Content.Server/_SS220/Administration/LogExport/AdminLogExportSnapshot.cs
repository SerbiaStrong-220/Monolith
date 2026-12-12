// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
namespace Content.Server._SS220.Administration.LogExport;

/// <summary>
/// A fixed boundary for one round's export without copying its complete log collection.
/// </summary>
public sealed record AdminLogExportSnapshot(int RoundId, int Count, int LastLogId, DateTime CreatedAtUtc)
{
    /// <summary>
    /// Identity of the live cache list. Cached exports use Count and an insertion-order offset:
    /// their LastLogId is the final captured entry, not a database upper bound or ordering guarantee.
    /// </summary>
    internal object? CacheIdentity { get; init; }
}
