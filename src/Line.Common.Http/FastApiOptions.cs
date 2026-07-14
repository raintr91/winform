namespace Line.Common.Http;

public sealed class FastApiOptions
{
    public const string SectionName = "FastApi";

    public string BaseUrl { get; set; } = "http://127.0.0.1:4000/api";
    public string? DeviceToken { get; set; }
    public bool UseMock { get; set; }
}
