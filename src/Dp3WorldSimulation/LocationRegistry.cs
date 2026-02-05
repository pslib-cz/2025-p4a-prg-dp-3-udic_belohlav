namespace Dp3WorldSimulation;

public sealed class LocationRegistry
{
    private readonly List<ILocation> _locations = new();

    public IReadOnlyList<ILocation> Locations => _locations;

    public void Register(ILocation location)
    {
        if (location is null)
        {
            throw new ArgumentNullException(nameof(location));
        }

        _locations.Add(location);
    }
}
