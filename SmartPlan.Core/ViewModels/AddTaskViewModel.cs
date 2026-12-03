using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartPlan.Core.Models;
using SmartPlan.Core.Services;

namespace SmartPlan.Core.ViewModels;

/// <summary>
/// Lab 2 & Lab 5: Handles task creation with persistent draft restoration
/// and MVVM command validation (CanExecute).
/// </summary>
public partial class AddTaskViewModel : ObservableObject
{
    private readonly ISmartPlanService _service;
    private readonly IDraftStore _draftStore;
    private CancellationTokenSource? _bannerCts;
    private bool _restoreAttempted;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSaveTask))]
    [NotifyCanExecuteChangedFor(nameof(SaveTaskCommand))]
    private string _title = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSaveTask))]
    [NotifyCanExecuteChangedFor(nameof(SaveTaskCommand))]
    private string _courseCode = "CS342";

    [ObservableProperty]
    private string _titleError = string.Empty;

    [ObservableProperty]
    private string _courseCodeError = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private DateTime _dueDate = DateTime.Today.AddDays(7);

    [ObservableProperty]
    private int _difficulty = 3;

    [ObservableProperty]
    private bool _hasRestoredDraft;

    [ObservableProperty]
    private bool _hasSavedSuccess;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    // Lab 6: validation messages live in the ViewModel.
    // An untouched form shows no errors; a field shows its message once it has been edited.
    partial void OnCourseCodeChanged(string value) =>
        CourseCodeError = string.IsNullOrWhiteSpace(value) ? "Course code is required" : string.Empty;

    partial void OnTitleChanged(string value)
    {
        TitleError = string.IsNullOrWhiteSpace(value) ? "Title is required" : string.Empty;
        if (!string.IsNullOrWhiteSpace(value))
        {
            HasSavedSuccess = false;
        }
    }

    public bool CanSaveTask =>
        !string.IsNullOrWhiteSpace(Title) && !string.IsNullOrWhiteSpace(CourseCode);

    public AddTaskViewModel(ISmartPlanService service, IDraftStore draftStore)
    {
        _service = service;
        _draftStore = draftStore;
    }

    // Lab 2: restore once per process. Later visits keep what is already in memory.
    public async Task RestoreDraftAsync()
    {
        if (_restoreAttempted) return;
        _restoreAttempted = true;

        var draft = await _draftStore.LoadDraftAsync();
        if (draft?.Version == DraftSnapshot.CurrentVersion)
        {
            Title = draft.Title ?? string.Empty;
            CourseCode = draft.CourseCode ?? string.Empty;
            Description = draft.Description ?? string.Empty;
            TitleError = string.Empty;
            CourseCodeError = string.Empty;
            DueDate = draft.DueDate;
            Difficulty = draft.Difficulty;
            HasRestoredDraft = true;
            HasSavedSuccess = false;
            StatusMessage = $"Draft restored from {draft.SavedAtUtc.ToLocalTime():HH:mm:ss}";
        }
    }

    public async Task SaveDraftNowAsync()
    {
        if (string.IsNullOrWhiteSpace(Title) && string.IsNullOrWhiteSpace(Description))
        {
            // Nothing worth keeping. Before the restore ran, the form is empty only because
            // the page was never opened, so a stored draft must not be touched.
            if (_restoreAttempted)
            {
                await _draftStore.ClearDraftAsync();
                HasRestoredDraft = false;
            }
            return;
        }

        var snapshot = new DraftSnapshot(
            DraftSnapshot.CurrentVersion,
            Title,
            CourseCode,
            Description,
            DueDate,
            Difficulty,
            DateTime.UtcNow);

        await _draftStore.SaveDraftAsync(snapshot);
    }

    [RelayCommand]
    public async Task DiscardDraftAsync()
    {
        await _draftStore.ClearDraftAsync();
        Title = string.Empty;
        Description = string.Empty;
        TitleError = string.Empty;
        HasRestoredDraft = false;
        HasSavedSuccess = false;
        StatusMessage = "Draft discarded.";
    }

    [RelayCommand(CanExecute = nameof(CanSaveTask))]
    private async Task SaveTaskAsync()
    {
        if (!CanSaveTask) return; // ExecuteAsync can be called even when CanExecute is false

        var savedTitle = Title.Trim();
        var newTask = new AcademicTaskItem
        {
            Title = savedTitle,
            CourseCode = CourseCode.Trim(),
            Description = Description.Trim(),
            DueDate = DueDate,
            Difficulty = Difficulty,
            Priority = Difficulty >= 4 ? "High" : "Medium",
            IsCompleted = false
        };

        await _service.AddTaskAsync(newTask);
        await _draftStore.ClearDraftAsync();

        HasRestoredDraft = false;
        HasSavedSuccess = true;
        StatusMessage = $"Task \"{savedTitle}\" saved successfully!";
        Title = string.Empty;
        Description = string.Empty;
        TitleError = string.Empty; // a form cleared by Save is not an error

        _ = AutoHideSuccessBannerAsync();
    }

    private async Task AutoHideSuccessBannerAsync()
    {
        _bannerCts?.Cancel();
        _bannerCts = new CancellationTokenSource();
        var ct = _bannerCts.Token;

        try
        {
            await Task.Delay(3000, ct);
            HasSavedSuccess = false;
        }
        catch (OperationCanceledException)
        {
            // Ignored when replaced by a newer save
        }
    }
}
