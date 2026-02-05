namespace Dp3WorldSimulation;

public sealed class PlainsLocation : ILocation
{
    public string Name => "Plains";

    public IEnemy CreateEnemy()
    {
        return new Bandit();
    }
}
