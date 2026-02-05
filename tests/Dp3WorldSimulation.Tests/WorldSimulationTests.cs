using Dp3WorldSimulation;
using Xunit;

namespace Dp3WorldSimulation.Tests;

public sealed class WorldSimulationTests
{
    [Fact]
    public void Step_Selects_Location_And_Creates_Enemy()
    {
        var registry = new LocationRegistry();
        registry.Register(new ForestLocation());
        registry.Register(new CaveLocation());
        var simulation = new WorldSimulation(registry, new FixedLocationPicker(1));

        var encounter = simulation.Step();

        Assert.IsType<CaveLocation>(encounter.Location);
        Assert.IsType<Troll>(encounter.Enemy);
    }

    [Fact]
    public void Step_Works_With_Single_Location()
    {
        var registry = new LocationRegistry();
        registry.Register(new PlainsLocation());
        var simulation = new WorldSimulation(registry, new FixedLocationPicker(0));

        var encounter = simulation.Step();

        Assert.IsType<PlainsLocation>(encounter.Location);
        Assert.IsType<Bandit>(encounter.Enemy);
    }

    [Fact]
    public void Step_Throws_When_No_Locations_Registered()
    {
        var registry = new LocationRegistry();
        var simulation = new WorldSimulation(registry, new FixedLocationPicker(0));

        Assert.Throws<InvalidOperationException>(() => simulation.Step());
    }

    private sealed class FixedLocationPicker : ILocationPicker
    {
        private readonly int _index;

        public FixedLocationPicker(int index)
        {
            _index = index;
        }

        public int PickIndex(int count)
        {
            return _index;
        }
    }
}
