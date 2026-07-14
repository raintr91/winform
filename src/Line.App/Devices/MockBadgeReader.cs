namespace Line.App.Devices;

public sealed class MockBadgeReader : IBadgeReader
{
    private readonly string _defaultBadge;

    public MockBadgeReader(string defaultBadge = "BADGE-001")
    {
        _defaultBadge = defaultBadge;
    }

    public Task<string?> ReadBadgeAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult<string?>(_defaultBadge);
    }
}
