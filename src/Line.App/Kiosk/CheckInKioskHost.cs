using Line.App.Devices;
using Line.App.Services;
using Line.App.ViewModels;
using Line.Common.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Line.App.Kiosk;

/// <summary>
/// Console kiosk host — same VM/Service stack as WinForms target (AutomationId: workforce-check-in-*).
/// </summary>
public sealed class CheckInKioskHost
{
    private readonly CheckInViewModel _viewModel;

    public CheckInKioskHost(CheckInViewModel viewModel)
    {
        _viewModel = viewModel;
    }

    public async Task RunOnceAsync(CancellationToken cancellationToken = default)
    {
        Console.WriteLine("[workforce-check-in-page] Press Enter to scan badge and check in…");
        Console.ReadLine();
        var ok = await _viewModel.SubmitCheckInAsync(cancellationToken);
        Console.WriteLine($"[workforce-check-in-status] {(_viewModel.StatusMessage ?? (ok ? "OK" : "Failed"))}");
        if (!string.IsNullOrWhiteSpace(_viewModel.EmployeeName))
        {
            Console.WriteLine($"[workforce-check-in-employee] {_viewModel.EmployeeName}");
        }
    }

    public static IHost BuildHost(string[] args)
    {
        return Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((_, config) =>
            {
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                config.AddJsonFile("appsettings.Development.json", optional: true);
                config.AddEnvironmentVariables();
            })
            .ConfigureServices((context, services) =>
            {
                services.AddLineFastApi(context.Configuration);
                var options = context.Configuration.GetSection(FastApiOptions.SectionName).Get<FastApiOptions>()
                    ?? new FastApiOptions();
                if (options.UseMock)
                {
                    services.AddSingleton<IWorkforceService, MockWorkforceService>();
                }
                else
                {
                    services.AddSingleton<IWorkforceService, WorkforceService>();
                }

                services.AddSingleton<IBadgeReader>(_ => new MockBadgeReader());
                services.AddSingleton(sp =>
                {
                    var stationId = context.Configuration["Station:Id"] ?? "STATION-01";
                    return new CheckInViewModel(
                        sp.GetRequiredService<IWorkforceService>(),
                        sp.GetRequiredService<IBadgeReader>(),
                        stationId);
                });
                services.AddSingleton<CheckInKioskHost>();
            })
            .Build();
    }
}
