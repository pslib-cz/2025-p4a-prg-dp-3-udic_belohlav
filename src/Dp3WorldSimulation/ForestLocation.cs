namespace Dp3WorldSimulation;

public sealed class ForestLocation : ILocation
{
    public string Name => "Forest";

    public IEnemy CreateEnemy()
    {
        return new Wolf();
    }
}
