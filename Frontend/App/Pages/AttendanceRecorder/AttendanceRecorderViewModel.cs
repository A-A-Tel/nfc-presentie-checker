namespace Frontend.App.Pages.AttendanceRecorder;

public class AttendanceRecorderViewModel : PageViewModelBase<AttendanceRecording>
{
    public override Task LoadAsync(AttendanceRecording existing)
    {
        return Task.CompletedTask;
    }
}