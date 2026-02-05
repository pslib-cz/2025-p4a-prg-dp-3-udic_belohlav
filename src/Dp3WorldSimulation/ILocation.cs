namespace Dp3WorldSimulation;

public interface ILocation
{
    string Name { get; }
    IEnemy CreateEnemy();
}
