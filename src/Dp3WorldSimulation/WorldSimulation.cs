namespace Dp3WorldSimulation;

public sealed class WorldSimulation
{
    private readonly IReadOnlyList<ILocation> _locations;
    private readonly ILocationPicker _picker;

    public WorldSimulation(LocationRegistry registry, ILocationPicker picker)
    {
        if (registry is null)
        {
            throw new ArgumentNullException(nameof(registry));
        }

        _locations = registry.Locations;
        _picker = picker ?? throw new ArgumentNullException(nameof(picker));
    }

    public Encounter Step()
    {
        if (_locations.Count == 0)
        {
            throw new InvalidOperationException("No locations registered.");
        }

        var index = _picker.PickIndex(_locations.Count);
        if (index < 0 || index >= _locations.Count)
        {
            throw new InvalidOperationException("Location picker returned an invalid index.");
        }

        var location = _locations[index];
        var enemy = location.CreateEnemy();
        return new Encounter(location, enemy);
    }
}
