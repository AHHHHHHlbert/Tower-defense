using TowerDefense.Models.Enemies;
namespace TowerDefense.Models.Targeting;
public interface ITargetStrategy
{
    Enemy? Select(List<Enemy> enemies, double x, double y, GameMap map);
}
public class ClosestStrategy : ITargetStrategy
{
    public Enemy? Select(List<Enemy> enemies, double x, double y, GameMap map)
    {
        Enemy? best = null; double distance = double.MaxValue;
        foreach (Enemy enemy in enemies)
        {
            double dx = enemy.X(map)-x; double dy = enemy.Y(map)-y;
            double d = dx*dx + dy*dy;
            if (d < distance) { distance = d; best = enemy; }
        }
        return best;
    }
}
public class WeakestStrategy : ITargetStrategy
{
    public Enemy? Select(List<Enemy> enemies, double x, double y, GameMap map)
    {
        Enemy? best = null;
        foreach (Enemy enemy in enemies)
            if (best == null || enemy.Health < best.Health) best = enemy;
        return best;
    }
}
public class AdvancedStrategy : ITargetStrategy
{
    public Enemy? Select(List<Enemy> enemies, double x, double y, GameMap map)
    {
        Enemy? best = null;
        foreach (Enemy enemy in enemies)
            if (best == null || enemy.Progress > best.Progress) best = enemy;
        return best;
    }
}
