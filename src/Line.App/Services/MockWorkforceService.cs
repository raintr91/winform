using Line.Contracts.Workforce;

namespace Line.App.Services;

public sealed class MockWorkforceService : IWorkforceService
{
    public Task<WorkforceCheckInResponse> CheckInAsync(
        WorkforceCheckInRequest request,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new WorkforceCheckInResponse
        {
            CheckedIn = true,
            EmployeeName = $"Mock-{request.BadgeId}",
            ShiftId = "MOCK-SHIFT",
            Message = "Prototype mock check-in",
        });
    }
}
