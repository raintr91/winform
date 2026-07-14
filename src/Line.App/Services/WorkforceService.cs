using System.Net.Http.Json;
using Line.Common.Http;
using Line.Contracts.Workforce;
using Microsoft.Extensions.Options;

namespace Line.App.Services;

public sealed class WorkforceService : ApiClientBase, IWorkforceService
{
    public WorkforceService(IHttpClientFactory httpClientFactory, IOptions<FastApiOptions> options)
        : base(httpClientFactory.CreateClient("fast-api"))
    {
        _ = options.Value;
    }

    public Task<WorkforceCheckInResponse> CheckInAsync(
        WorkforceCheckInRequest request,
        CancellationToken cancellationToken = default)
    {
        return PostEnvelopeAsync<WorkforceCheckInResponse>("workforce/check-in", request, cancellationToken);
    }
}
