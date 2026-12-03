using SmartPlan.Core.Models;

namespace SmartPlan.Core.Services;

/// <summary>
/// Lab 2: Persistent draft store contract.
/// </summary>
public interface IDraftStore
{
    Task SaveDraftAsync(DraftSnapshot draft);
    Task<DraftSnapshot?> LoadDraftAsync();
    Task ClearDraftAsync();
}
