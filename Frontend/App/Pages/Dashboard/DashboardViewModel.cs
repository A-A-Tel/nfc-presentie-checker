using Frontend.App.Pages.AttendanceRecorder;
using Frontend.App.Pages.AttendanceRecordingList;
using Frontend.App.Pages.StudentList;
using Frontend.Services;

namespace Frontend.App.Pages.Dashboard;

public class DashboardViewModel : PageViewModelBase
{
    public UiCommand StudentListButton { get; }
    public UiCommand RecordAttendanceButton { get; }
    public UiCommand AttendanceListButton { get; }

    private readonly INavigationService _navigation;

    public DashboardViewModel(INavigationService navigation)
    {
        _navigation = navigation;
        StudentListButton = GetAsCommand(_navigation.NavigateToAsync<StudentListViewModel>);
        RecordAttendanceButton = GetAsCommand(StartNewRecording);
        AttendanceListButton = GetAsCommand(_navigation.NavigateToAsync<AttendanceRecordingListViewModel>);
    }

    private async Task StartNewRecording()
    {
        // TODO: Implement
        await _navigation.NavigateToAsync<AttendanceRecorderViewModel, AttendanceRecording>(new AttendanceRecording());
    }

    public override Task LoadAsync() => Task.CompletedTask;
}