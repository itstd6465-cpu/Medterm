namespace SmartPlan.Core.Models;

/// <summary>
/// Lab 2: small, versioned snapshot of the unfinished task form.
/// Survives process death. A snapshot from another version is ignored.
/// </summary>
public record DraftSnapshot(
    int Version,
    string Title,
    string CourseCode,
    string Description,
    DateTime DueDate,
    int Difficulty,
    DateTime SavedAtUtc)
{
    public const int CurrentVersion = 1;
}