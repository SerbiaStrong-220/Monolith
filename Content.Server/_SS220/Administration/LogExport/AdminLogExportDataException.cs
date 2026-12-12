// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
namespace Content.Server._SS220.Administration.LogExport;

/// <summary>
/// An export cannot continue without losing records or exceeding its memory bounds.
/// </summary>
public sealed class AdminLogExportDataException(string errorKey) : Exception(errorKey)
{
    public string ErrorKey { get; } = errorKey;
}
