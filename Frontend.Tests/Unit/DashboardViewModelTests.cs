using Frontend.App.Pages.AttendanceRecorder;
using Frontend.App.Pages.AttendanceRecordingList;
using Frontend.App.Pages.Dashboard;
using Frontend.App.Pages.StudentList;
using Frontend.Services;
using Moq;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;

namespace Frontend.Tests.Unit;

public class DashboardViewModelTests
{
    private readonly CancellationToken _ct;
    private readonly Mock<INavigationService> _navMock;
    private readonly DashboardViewModel _sut;

    public DashboardViewModelTests()
    {
        _navMock = new Mock<INavigationService>();
        _sut = new DashboardViewModel(_navMock.Object);
        _ct = TestContext.Current.CancellationToken;
    }

    [Fact]
    public async Task StudentListButton_WhenExecuted_NavigatesToStudentList()
    {
        bool canExecute = await _sut.StudentListButton.CanExecute.FirstAsync(_ct);
        await _sut.StudentListButton.Execute();

        Assert.True(canExecute);
        _navMock.Verify(
            n => n.NavigateToAsync<StudentListViewModel>(),
            Times.Once
        );
    }

    [Fact]
    public async Task AttendanceListButton_WhenExecuted_NavigatesToAttendanceRecordingList()
    {
        bool canExecute = await _sut.AttendanceListButton.CanExecute.FirstAsync(_ct);
        await _sut.AttendanceListButton.Execute();

        Assert.True(canExecute);
        _navMock.Verify(
            n => n.NavigateToAsync<AttendanceRecordingListViewModel>(),
            Times.Once
        );
    }

    [Fact]
    public async Task RecordAttendanceButton_WhenExecuted_NavigatesToRecorderWithNewRecording()
    {
        bool canExecute = await _sut.RecordAttendanceButton.CanExecute.FirstAsync(_ct);
        await _sut.RecordAttendanceButton.Execute();

        Assert.True(canExecute);
        _navMock.Verify(
            n => n.NavigateToAsync<AttendanceRecorderViewModel, AttendanceRecording>(
                It.IsNotNull<AttendanceRecording>()
            ),
            Times.Once
        );
    }
}