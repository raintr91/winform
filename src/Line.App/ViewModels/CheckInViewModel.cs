using Line.App.Devices;
using Line.App.Services;
using Line.Contracts.Workforce;

namespace Line.App.ViewModels;

public sealed class CheckInViewModel
{
    private readonly IWorkforceService _workforceService;
    private readonly IBadgeReader _badgeReader;
    private readonly string _stationId;

    public CheckInViewModel(IWorkforceService workforceService, IBadgeReader badgeReader, string stationId)
    {
        _workforceService = workforceService;
        _badgeReader = badgeReader;
        _stationId = stationId;
    }

    public string? StatusMessage { get; private set; }
    public string? EmployeeName { get; private set; }
    public bool IsBusy { get; private set; }

    public async Task<bool> SubmitCheckInAsync(CancellationToken cancellationToken = default)
    {
        IsBusy = true;
        StatusMessage = "Reading badge…";
        try
        {
            var badgeId = await _badgeReader.ReadBadgeAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(badgeId))
            {
                StatusMessage = "No badge detected";
                return false;
            }

            StatusMessage = "Checking in…";
            var result = await _workforceService.CheckInAsync(new WorkforceCheckInRequest
            {
                BadgeId = badgeId,
                StationId = _stationId,
            }, cancellationToken);

            EmployeeName = result.EmployeeName;
            StatusMessage = result.Message ?? "Check-in complete";
            return result.CheckedIn;
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
            return false;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
