namespace Line.App.Devices;

public interface IBadgeReader
{
    Task<string?> ReadBadgeAsync(CancellationToken cancellationToken = default);
}
