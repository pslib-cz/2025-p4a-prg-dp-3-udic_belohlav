namespace Dp3WorldSimulation;

public sealed class RandomLocationPicker : ILocationPicker
{
    private readonly Random _random;

    public RandomLocationPicker() : this(new Random())
    {
    }

    public RandomLocationPicker(Random random)
    {
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public int PickIndex(int count)
    {
        return _random.Next(count);
    }
}
