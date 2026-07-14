using System.Text.Json.Serialization;

namespace Line.Contracts.Workforce;

public sealed class WorkforceCheckInRequest
{
    [JsonPropertyName("badge_id")]
    public string BadgeId { get; init; } = string.Empty;

    [JsonPropertyName("station_id")]
    public string? StationId { get; init; }

    [JsonPropertyName("plant_id")]
    public int? PlantId { get; init; }
}

public sealed class WorkforceCheckInResponse
{
    [JsonPropertyName("checked_in")]
    public bool CheckedIn { get; init; }

    [JsonPropertyName("employee_name")]
    public string EmployeeName { get; init; } = string.Empty;

    [JsonPropertyName("shift_id")]
    public string? ShiftId { get; init; }

    [JsonPropertyName("message")]
    public string? Message { get; init; }
}
