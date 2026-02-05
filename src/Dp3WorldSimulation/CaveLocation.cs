namespace Dp3WorldSimulation;

public sealed class CaveLocation : ILocation
{
    public string Name => "Cave";

    public IEnemy CreateEnemy()
    {
        return new Troll();
    }
}
