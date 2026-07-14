using Line.App.Kiosk;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = CheckInKioskHost.BuildHost(args);
using var scope = host.Services.CreateScope();
var kiosk = scope.ServiceProvider.GetRequiredService<CheckInKioskHost>();
await kiosk.RunOnceAsync();
