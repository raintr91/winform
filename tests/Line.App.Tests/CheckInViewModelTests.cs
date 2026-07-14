using Line.App.Devices;
using Line.App.Services;
using Line.App.ViewModels;
using Line.Contracts.Workforce;

namespace Line.App.Tests;

public class CheckInViewModelTests
{
    [Fact]
    public async Task SubmitCheckInAsync_uses_mock_service()
    {
        var vm = new CheckInViewModel(new MockWorkforceService(), new MockBadgeReader("B-42"), "ST-1");
        var ok = await vm.SubmitCheckInAsync();
        Assert.True(ok);
        Assert.Equal("Mock-B-42", vm.EmployeeName);
    }
}

public class MockWorkforceServiceTests
{
    [Fact]
    public async Task CheckIn_returns_checked_in_true()
    {
        var service = new MockWorkforceService();
        var result = await service.CheckInAsync(new WorkforceCheckInRequest { BadgeId = "X" });
        Assert.True(result.CheckedIn);
    }
}
