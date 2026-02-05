using Dp3WorldSimulation;

var registry = new LocationRegistry();
registry.Register(new ForestLocation());
registry.Register(new CaveLocation());
registry.Register(new PlainsLocation());

var simulation = new WorldSimulation(registry, new RandomLocationPicker());

Console.WriteLine("Endless journey started. Press Ctrl+C to exit.");

while (true)
{
    var encounter = simulation.Step();
    Console.WriteLine($"Entering {encounter.Location.Name}...");
    Console.WriteLine($"Encountered {encounter.Enemy.Name}.");
    Console.WriteLine();
    Thread.Sleep(500);
}
