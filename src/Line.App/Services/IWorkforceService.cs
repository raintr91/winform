using Line.Contracts.Workforce;

namespace Line.App.Services;

public interface IWorkforceService
{
    Task<WorkforceCheckInResponse> CheckInAsync(WorkforceCheckInRequest request, CancellationToken cancellationToken = default);
}
