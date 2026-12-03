using System.Diagnostics;
using System.Text.Json;
using SmartPlan.Core.Models;
using SmartPlan.Core.Services;

namespace SmartPlan.Mobile.Services;

/// <summary>
/// Lab 2: Implements persistent draft storage using MAUI Preferences.
/// </summary>
public class MauiDraftStore : IDraftStore
{
    private const string DraftKey = "smartplan_task_draft_v1";

    public Task SaveDraftAsync(DraftSnapshot draft)
    {
        string json = JsonSerializer.Serialize(draft);
        Preferences.Default.Set(DraftKey, json);
        Log($"saved ({json.Length} chars)");
        return Task.CompletedTask;
    }

    public Task<DraftSnapshot?> LoadDraftAsync()
    {
        string? json = Preferences.Default.Get<string?>(DraftKey, null);
        if (string.IsNullOrWhiteSpace(json))
        {
            return Task.FromResult<DraftSnapshot?>(null);
        }

        try
        {
            var draft = JsonSerializer.Deserialize<DraftSnapshot>(json);
            if (draft?.Version == DraftSnapshot.CurrentVersion)
            {
                Log("loaded");
                return Task.FromResult<DraftSnapshot?>(draft);
            }
            Log($"ignored snapshot with version {draft?.Version}");
            return Task.FromResult<DraftSnapshot?>(null);
        }
        catch (JsonException ex)
        {
            Log($"corrupt draft ignored ({ex.Message})");
            return Task.FromResult<DraftSnapshot?>(null);
        }
    }

    public Task ClearDraftAsync()
    {
        Preferences.Default.Remove(DraftKey);
        Log("draft cleared");
        return Task.CompletedTask;
    }

    // Console goes to logcat (tag DOTNET), so it is visible after a kill without the debugger.
    private static void Log(string message)
    {
        var line = $"[Store] {DateTime.Now:HH:mm:ss.fff} {message}";
        Debug.WriteLine(line);
        Console.WriteLine(line);
    }
}
