namespace TowerDefense.Models.Enemies;
public class FastEnemyCreator : IEnemyCreator
{
    public string Name { get { return "fast"; } }
    public Enemy Create() { return new FastEnemy(); }
}
public class TankEnemyCreator : IEnemyCreator
{
    public string Name { get { return "tank"; } }
    public Enemy Create() { return new TankEnemy(); }
}
public class FlyingEnemyCreator : IEnemyCreator
{
    public string Name { get { return "flying"; } }
    public Enemy Create() { return new FlyingEnemy(); }
}
public class BossEnemyCreator : IEnemyCreator
{
    public string Name { get { return "boss"; } }
    public Enemy Create() { return new BossEnemy(); }
}
