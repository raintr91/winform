namespace Line.Common.Http;

public sealed class ApiEnvelope<T>
{
    public bool Success { get; init; }
    public int Code { get; init; }
    public string? Message { get; init; }
    public T? Data { get; init; }
    public object? Meta { get; init; }
}
